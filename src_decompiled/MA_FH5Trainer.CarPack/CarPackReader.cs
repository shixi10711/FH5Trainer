using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.Json;
using MA_FH5Trainer.Diagnostics;

namespace MA_FH5Trainer.CarPack;

internal sealed class CarPackReader
{
	internal sealed record CatalogEntry(int level, string car);

	private readonly ReadOnlyGameMemory _memory;

	private readonly Func<ulong, bool> _ownsImage;

	private readonly Dictionary<ulong, CatalogEntry> _catalog;

	private readonly Dictionary<ulong, string> _types = new Dictionary<ulong, string>();

	private readonly MapProjectionReader _maps = new MapProjectionReader();

	private int _positionDelta;

	private JsonElement _profile;

	private readonly JsonElement[] _profiles;

	private static readonly string[] Names = new string[3] { "pickup_position_ref_component", "flare_group", "pickup_model" };

	public object DiagnosticProfile => new
	{
		version = _profile.GetProperty("version").GetString(),
		timestamp = _profile.GetProperty("timestamp").GetUInt32(),
		imageSize = _profile.GetProperty("image_size").GetUInt32(),
		typeRva = _profile.GetProperty("position_type_rva").GetUInt32(),
		alias = _profile.GetProperty("position_type_alias").GetString(),
		positionPointerOffset = _positionDelta,
		positionXyzOffset = _profile.GetProperty("position_xyz_offset").GetInt32()
	};

	public CarPackReader(ReadOnlyGameMemory memory, Func<ulong, bool>? ownsImage = null)
	{
		_memory = memory;
		_ownsImage = ownsImage ?? new Func<ulong, bool>(memory.IsMainImage);
		Assembly assembly = typeof(CarPackReader).Assembly;
		using Stream utf8Json = assembly.GetManifestResourceStream("MA_FH5Trainer.CarPack.catalog.json") ?? throw new InvalidOperationException("车包车型数据缺失");
		Dictionary<string, CatalogEntry> source = JsonSerializer.Deserialize<Dictionary<string, CatalogEntry>>(utf8Json) ?? new Dictionary<string, CatalogEntry>();
		_catalog = source.ToDictionary(delegate(KeyValuePair<string, CatalogEntry> k)
		{
			string key = k.Key;
			return Convert.ToUInt64(key.Substring(2, key.Length - 2), 16);
		}, (KeyValuePair<string, CatalogEntry> k) => k.Value);
		using JsonDocument jsonDocument = JsonDocument.Parse(assembly.GetManifestResourceStream("MA_FH5Trainer.CarPack.reference-profile.json"));
		_profile = jsonDocument.RootElement.Clone();
		_positionDelta = _profile.GetProperty("position_pointer_offset").GetInt32();
		_profiles = new JsonElement[1] { _profile }.Concat(_profile.TryGetProperty("additional_builds", out var value) ? (from p in value.EnumerateArray()
			select p.Clone()) : Enumerable.Empty<JsonElement>()).ToArray();
	}

	private void Trace(string reason, object? example = null)
	{
		GameDiagnostics.Count(_memory.Pid, "pickup", reason, example);
	}

	private bool Sample(string reason)
	{
		return GameDiagnostics.NeedsSample(_memory.Pid, "pickup", reason);
	}

	private string? CppString(ulong address)
	{
		byte[] array = _memory.Read(address, 32);
		if (array.Length < 32)
		{
			return null;
		}
		ulong num = BitConverter.ToUInt64(array, 16);
		ulong num2 = BitConverter.ToUInt64(array, 24);
		if (num > 4096 || num2 < Math.Max(15uL, num) || num2 > 4096)
		{
			return null;
		}
		checked
		{
			if (num2 == 15)
			{
				if (num > 15)
				{
					return null;
				}
				return Encoding.ASCII.GetString(array, 0, (int)num);
			}
			byte[] array2 = _memory.Read(BitConverter.ToUInt64(array), (int)num);
			if (array2.Length != (int)num)
			{
				return null;
			}
			return Encoding.ASCII.GetString(array2);
		}
	}

	private string TypeName(ulong pointer)
	{
		ulong num = _memory.U64(pointer);
		if (_types.TryGetValue(num, out string value))
		{
			return value;
		}
		checked
		{
			ulong num2 = ((num >= 65536) ? _memory.U64(num - 8) : 0);
			byte[] array = _memory.Read(num2, 24);
			value = "";
			if (array.Length == 24 && BitConverter.ToUInt32(array) == 1)
			{
				uint num3 = BitConverter.ToUInt32(array, 20);
				uint num4 = BitConverter.ToUInt32(array, 12);
				if (num3 != 0 && num3 < num2)
				{
					byte[] bytes = _memory.Read(num2 - num3 + num4 + 16, 160);
					value = Encoding.ASCII.GetString(bytes).Split('\0')[0].Trim();
				}
			}
			if (num != 0L && _types.Count < 20000)
			{
				if (GameDiagnostics.Enabled && _types.Count < 32)
				{
					GameDiagnostics.Publish("pickup.type_descriptor", new
					{
						pid = _memory.Pid,
						table = $"0x{num:X}",
						locator = $"0x{num2:X}",
						locatorBytes = array.Length,
						signature = ((array.Length == 24) ? BitConverter.ToUInt32(array) : 0u),
						typeRva = ((array.Length == 24) ? BitConverter.ToUInt32(array, 12) : 0u),
						selfRva = ((array.Length == 24) ? BitConverter.ToUInt32(array, 20) : 0u),
						typeName = value
					});
				}
				_types[num] = value;
			}
			return value;
		}
	}

	private bool PositionType(ulong pointer)
	{
		string name = TypeName(pointer);
		if (name.Contains("PositionRefComponent", StringComparison.Ordinal))
		{
			return true;
		}
		JsonElement[] array = _profiles.Where((JsonElement p) => name == p.GetProperty("position_type_alias").GetString()).ToArray();
		if (array.Length == 0 && !PickupBuildCompatibility.NumericAlias(name))
		{
			Trace("position.type_name", Sample("position.type_name") ? new
			{
				pointer = $"0x{pointer:X}",
				typeName = name,
				expected = _profiles.Select((JsonElement p) => p.GetProperty("position_type_alias").GetString()).ToArray()
			} : null);
			return false;
		}
		ulong num = _memory.U64(pointer);
		checked
		{
			ulong num2 = ((num >= 65536) ? _memory.U64(num - 8) : 0);
			byte[] array2 = _memory.Read(num2, 24);
			if (array2.Length != 24 || BitConverter.ToUInt32(array2) != 1)
			{
				Trace("position.rtti_locator");
				return false;
			}
			uint num3 = BitConverter.ToUInt32(array2, 20);
			if (num3 == 0 || num3 >= num2)
			{
				Trace("position.rtti_self");
				return false;
			}
			ulong num4 = num2 - num3;
			byte[] array3 = _memory.Read(num4, 4096);
			if (array3.Length < 256 || array3[0] != 77 || array3[1] != 90)
			{
				Trace("position.image_header");
				return false;
			}
			int num5 = BitConverter.ToInt32(array3, 60);
			if (num5 < 0 || num5 + 84 > array3.Length || BitConverter.ToUInt32(array3, num5) != 17744)
			{
				Trace("position.pe_header");
				return false;
			}
			JsonElement[] array4 = array;
			for (int i = 0; i < array4.Length; i = unchecked(i + 1))
			{
				JsonElement profile = array4[i];
				if (BitConverter.ToUInt32(array3, num5 + 8) == profile.GetProperty("timestamp").GetUInt32() && BitConverter.ToUInt32(array3, num5 + 80) == profile.GetProperty("image_size").GetUInt32() && BitConverter.ToUInt32(array2, 12) == profile.GetProperty("position_type_rva").GetUInt32())
				{
					if (_profile.GetProperty("timestamp").GetUInt32() != profile.GetProperty("timestamp").GetUInt32())
					{
						_profile = profile;
						GameDiagnostics.Publish("pickup.profile_selected", new
						{
							pid = _memory.Pid,
							profile = DiagnosticProfile
						});
					}
					return true;
				}
			}
			uint num6 = BitConverter.ToUInt32(array3, num5 + 80);
			uint typeRva = BitConverter.ToUInt32(array2, 12);
			bool ownMainImage = _ownsImage(num4);
			bool flag = BitConverter.ToUInt16(array3, num5 + 4) == 34404 && BitConverter.ToUInt16(array3, num5 + 24) == 523;
			bool flag2 = num >= num4 && num - num4 < num6 && num2 >= num4 && num2 - num4 + 24 <= num6;
			array4 = _profiles;
			for (int i = 0; i < array4.Length; i = unchecked(i + 1))
			{
				JsonElement jsonElement = array4[i];
				if (!flag || !flag2 || !PickupBuildCompatibility.Accept(name, typeRva, num6, ownMainImage, jsonElement.GetProperty("position_type_rva").GetUInt32()))
				{
					continue;
				}
				if (_profile.GetProperty("timestamp").GetUInt32() != BitConverter.ToUInt32(array3, num5 + 8) || _profile.GetProperty("position_type_alias").GetString() != name)
				{
					Dictionary<string, object> dictionary = (from p in jsonElement.EnumerateObject()
						where p.Name != "additional_builds"
						select p).ToDictionary((Func<JsonProperty, string>)((JsonProperty p) => p.Name), (Func<JsonProperty, object>)((JsonProperty p) => p.Value.Clone()));
					dictionary["timestamp"] = BitConverter.ToUInt32(array3, num5 + 8);
					dictionary["image_size"] = num6;
					dictionary["position_type_alias"] = name;
					dictionary["version"] = "compatible main-image component";
					_profile = JsonSerializer.SerializeToElement(dictionary);
				}
				Trace("position.compatible_main_image", Sample("position.compatible_main_image") ? new
				{
					image = $"0x{num4:X}",
					timestamp = BitConverter.ToUInt32(array3, num5 + 8),
					imageSize = num6,
					typeRva = typeRva,
					typeName = name,
					ownMainImage = ownMainImage,
					profile = DiagnosticProfile
				} : null);
				return true;
			}
			Trace("position.compatibility_rejected", Sample("position.compatibility_rejected") ? new
			{
				image = $"0x{num4:X}",
				ownMainImage = ownMainImage,
				x64 = flag,
				ranges = flag2,
				typeName = name,
				typeRva = typeRva,
				imageSize = num6,
				knownTypeRvas = _profiles.Select((JsonElement p) => p.GetProperty("position_type_rva").GetUInt32()).Distinct().ToArray()
			} : null);
			Trace("position.pe_mismatch", Sample("position.pe_mismatch") ? new
			{
				image = $"0x{num4:X}",
				timestamp = BitConverter.ToUInt32(array3, num5 + 8),
				imageSize = BitConverter.ToUInt32(array3, num5 + 80),
				typeRva = BitConverter.ToUInt32(array2, 12),
				expected = DiagnosticProfile
			} : null);
			return false;
		}
	}

	public bool NamedPickup(ulong anchor)
	{
		return Names.Select((string name, int i) => CppString(checked(anchor + (ulong)(i * 32))) == name).All((bool v) => v);
	}

	public static IEnumerable<ulong> PickupCandidates(byte[] bytes, ulong address)
	{
		checked
		{
			int num = (int)unchecked(checked(8 - unchecked(address % 8)) % 8);
			for (int i = num; i <= bytes.Length - 96; i += 8)
			{
				if (BitConverter.ToUInt64(bytes, i + 16) != (ulong)Names[0].Length)
				{
					continue;
				}
				bool flag = true;
				for (int j = 0; j < 3; j++)
				{
					int num2 = i + j * 32;
					ulong num3 = BitConverter.ToUInt64(bytes, num2 + 16);
					ulong num4 = BitConverter.ToUInt64(bytes, num2 + 24);
					if (num3 != (ulong)Names[j].Length || num4 < Math.Max(15uL, num3) || num4 > 4096)
					{
						flag = false;
						break;
					}
				}
				if (flag)
				{
					yield return address + (ulong)i;
				}
			}
		}
	}

	public Crate? ReadCrate(ulong anchor)
	{
		if (!NamedPickup(anchor) || anchor < 8)
		{
			Trace("names.invalid");
			return null;
		}
		checked
		{
			byte[] array = _memory.Read(anchor - 8, 4);
			if (array.Length != 4)
			{
				Trace("row.read");
				return null;
			}
			if (!_catalog.TryGetValue(BitConverter.ToUInt32(array), out CatalogEntry value))
			{
				Trace("row.unknown", Sample("row.unknown") ? new
				{
					anchor = $"0x{anchor:X}",
					rowId = BitConverter.ToUInt32(array)
				} : null);
				return null;
			}
			int level = value.level;
			if ((level < 1 || level > 10) ? true : false)
			{
				Trace("row.level");
				return null;
			}
			(float, float, float)? tuple = ReadPosition(_memory.U64(anchor + (ulong)_positionDelta));
			if (tuple.HasValue)
			{
				(float, float, float) valueOrDefault = tuple.GetValueOrDefault();
				return Decoded(anchor, value, valueOrDefault, _positionDelta);
			}
			List<(float, float, float)> list = new List<(float, float, float)>();
			int positionDelta = 0;
			foreach (int item in _profiles.Select((JsonElement p) => p.GetProperty("position_pointer_offset").GetInt32()).Concat(from n in Enumerable.Range(12, 40)
				select n * 8).Distinct())
			{
				(float, float, float)? tuple2 = ReadPosition(_memory.U64(anchor + (ulong)item));
				if (tuple2.HasValue)
				{
					(float, float, float) valueOrDefault2 = tuple2.GetValueOrDefault();
					list.Add(valueOrDefault2);
					positionDelta = item;
				}
			}
			(float, float, float)[] array2 = list.Distinct().ToArray();
			if (array2.Length != 1)
			{
				Trace((array2.Length == 0) ? "position.none" : "position.ambiguous");
				return null;
			}
			_positionDelta = positionDelta;
			return Decoded(anchor, value, array2[0], _positionDelta);
		}
	}

	private Crate Decoded(ulong anchor, CatalogEntry row, (float X, float Y, float Z) xyz, int delta)
	{
		Crate crate = new Crate(anchor, xyz.X, xyz.Y, xyz.Z, row.level, row.car);
		Trace("decoded", Sample("decoded") ? new
		{
			anchor = $"0x{anchor:X}",
			X = crate.X,
			Y = crate.Y,
			Z = crate.Z,
			Level = crate.Level,
			Car = crate.Car,
			positionPointerOffset = delta,
			profile = DiagnosticProfile
		} : null);
		return crate;
	}

	private (float X, float Y, float Z)? ReadPosition(ulong pointer)
	{
		if (pointer < 65536 || pointer >= 140737488351232L)
		{
			Trace("position.pointer");
			return null;
		}
		if (!PositionType(pointer))
		{
			return null;
		}
		byte[] array = _memory.Read(checked(pointer + (ulong)_profile.GetProperty("position_xyz_offset").GetInt32()), 12);
		if (array.Length != 12)
		{
			Trace("position.xyz_read");
			return null;
		}
		float num = BitConverter.ToSingle(array);
		float num2 = BitConverter.ToSingle(array, 4);
		float num3 = BitConverter.ToSingle(array, 8);
		if (Geometry.FinitePosition(num, num2, num3) && (num != 0f || num3 != 0f))
		{
			return (num, num2, num3);
		}
		Trace("position.xyz_invalid");
		return null;
	}

	public static IEnumerable<ulong> CameraCandidates(byte[] bytes, ulong address, double viewportAspect = 0.0, Action<string, object?>? diagnose = null)
	{
		checked
		{
			int num = (int)unchecked(checked(4 - unchecked(address % 4)) % 4);
			int diagnosed = 0;
			int search = num + 15;
			while (search <= bytes.Length - 81)
			{
				int num2 = bytes.AsSpan(search, bytes.Length - 80 - search).IndexOf<byte>(63);
				if (num2 < 0)
				{
					break;
				}
				int num3 = search + num2 - 15;
				search = num3 + 19;
				if (((address + (ulong)num3) & 3) != 0L)
				{
					search = num3 + 16;
				}
				else
				{
					if ((double)Math.Abs(BitConverter.ToSingle(bytes, num3 + 12) - 1f) > 0.01 || (double)Math.Abs(BitConverter.ToSingle(bytes, num3 + 28) - 1f) > 0.01)
					{
						continue;
					}
					byte[] array = bytes.AsSpan(num3, 96).ToArray();
					string text = Geometry.CameraRejection(array);
					if (text != null)
					{
						if (diagnose != null && diagnosed++ < 32)
						{
							diagnose(text, new
							{
								address = $"0x{address + (ulong)num3:X}",
								width = Finite(BitConverter.ToSingle(array, 32)),
								height = Finite(BitConverter.ToSingle(array, 36)),
								internalAspect = Finite(BitConverter.ToSingle(array, 40)),
								windowAspect = viewportAspect
							});
						}
						continue;
					}
					MapCamera mapCamera = Geometry.Camera(array, address + (ulong)num3);
					if (Math.Abs(mapCamera.Width / mapCamera.Height - mapCamera.ProjectionAspect) > 0.02 && diagnose != null && diagnosed++ < 32)
					{
						diagnose("viewport.projection_difference", new
						{
							address = $"0x{mapCamera.Address:X}",
							Width = mapCamera.Width,
							Height = mapCamera.Height,
							ProjectionAspect = mapCamera.ProjectionAspect,
							EffectiveAspect = mapCamera.EffectiveAspect,
							aspectSource = "render_target_dimensions",
							targetAspect = mapCamera.Width / mapCamera.Height,
							windowAspect = viewportAspect,
							accepted = true,
							matrixValidationRequired = true
						});
					}
					if (viewportAspect > 0.0 && Math.Abs(mapCamera.EffectiveAspect - viewportAspect) > 0.03 && diagnose != null && diagnosed++ < 32)
					{
						diagnose("viewport.window_difference", new
						{
							address = $"0x{mapCamera.Address:X}",
							Width = mapCamera.Width,
							Height = mapCamera.Height,
							ProjectionAspect = mapCamera.ProjectionAspect,
							windowAspect = viewportAspect,
							accepted = true
						});
					}
					yield return mapCamera.Address;
				}
			}
		}
		static float? Finite(float value)
		{
			if (!float.IsFinite(value))
			{
				return null;
			}
			return value;
		}
	}

	public MapFrame? ReadMap(ulong address, double now)
	{
		return _maps.Read(_memory.Read, address, now, GameDiagnostics.Enabled ? ((Action<string, object>)delegate(string reason, object? example)
		{
			if (reason == "matrix.candidates" && example is MapMatrixDiagnostics.Snapshot sample)
			{
				{
					foreach (MapMatrixDiagnostics.Snapshot item in MapMatrixDiagnostics.ForJournal(sample))
					{
						GameDiagnostics.Publish("map.projection.candidates", new
						{
							pid = _memory.Pid,
							sample = item
						});
					}
					return;
				}
			}
			GameDiagnostics.Count(_memory.Pid, "map.projection", reason, GameDiagnostics.NeedsSample(_memory.Pid, "map.projection", reason) ? example : null);
		}) : null);
	}
}
