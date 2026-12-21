using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;
using MA_FH5Trainer.CarPack;

namespace MA_FH5Trainer.Cheats.ForzaHorizon5;

internal static class NavigationRouteReader
{
	private enum HudContext
	{
		Rejected,
		Verified,
		ReadFailed
	}

	private sealed class HudScanState
	{
		[CompilerGenerated]
		private ulong _003Cimage_003EP;

		public string Phase;

		public string Reason;

		public string Platform;

		public string? ExceptionType;

		public int ReadCalls;

		public int Failures;

		public int HeaderFailures;

		public int FallbackChunks;

		public int UnrecoveredPages;

		public int Sections;

		public int Candidates;

		public long RequestedBytes;

		public long SectionBytes;

		public long BytesExamined;

		public string Profile;

		public string SearchScope;

		public string? FunctionRva;

		public string? EntryPrefix;

		public int FunctionSize;

		private readonly List<string> _rejections;

		private readonly List<HudAccessorCheck> _accessors;

		public int ContextVerifiedCount;

		public int ContextRejected;

		public int ContextReadFailures;

		private readonly List<string> _contextVerified;

		public uint? Timestamp;

		public uint? ImageSize;

		public bool Completed;

		public bool Ambiguous;

		private readonly List<string> _candidates;

		private readonly List<HudReadFailure> _failures;

		public bool Incomplete
		{
			get
			{
				if (HeaderFailures <= 0)
				{
					return UnrecoveredPages > 0;
				}
				return true;
			}
		}

		public HudScanState(ulong image)
		{
			_003Cimage_003EP = image;
			Phase = "image_header";
			Reason = "not_completed";
			Platform = "unknown";
			Profile = "legacy";
			SearchScope = "legacy_entry";
			_rejections = new List<string>();
			_accessors = new List<HudAccessorCheck>();
			_contextVerified = new List<string>();
			_candidates = new List<string>();
			_failures = new List<HudReadFailure>();
		}

		public void Reject(string check)
		{
			if (_rejections.Count < 8)
			{
				_rejections.Add(check);
			}
			checked
			{
				ContextRejected++;
			}
		}

		public void Accessor(string check, ulong address, int requested, byte[] actual, string pattern, int[] mismatchOffsets, string status)
		{
			if (_accessors.Count < 3)
			{
				_accessors.Add(new HudAccessorCheck(check, Rva(address), requested, actual.Length, Convert.ToHexString(actual.AsSpan(0, Math.Min(32, actual.Length))), pattern, mismatchOffsets, status));
			}
		}

		public void Candidate(ulong address)
		{
			checked
			{
				Candidates++;
				if (_candidates.Count < 8)
				{
					_candidates.Add(Rva(address));
				}
			}
		}

		public void ContextVerified(ulong address)
		{
			checked
			{
				ContextVerifiedCount++;
				if (_contextVerified.Count < 8)
				{
					_contextVerified.Add(Rva(address));
				}
			}
		}

		private string Rva(ulong address)
		{
			if (address < _003Cimage_003EP)
			{
				return "outside_image";
			}
			return $"0x{checked(address - _003Cimage_003EP):X}";
		}

		private void Failure(ulong at, int requested, int returned, int? error, string? exception)
		{
			checked
			{
				Failures++;
				string phase = Phase;
				if ((phase == "image_header" || phase == "section_header") ? true : false)
				{
					HeaderFailures++;
				}
				if (_failures.Count < 8)
				{
					_failures.Add(new HudReadFailure(Phase, $"0x{at:X}", Rva(at), requested, returned, error, exception));
				}
			}
		}

		public byte[] Read(Func<ulong, int, byte[]> read, ulong at, int size, Func<int>? nativeError)
		{
			checked
			{
				ReadCalls++;
				RequestedBytes += size;
				byte[] array;
				try
				{
					array = read(at, size);
				}
				catch (Exception ex)
				{
					Reason = "read_exception";
					ExceptionType = ex.GetType().Name;
					Failure(at, size, 0, null, ExceptionType);
					throw;
				}
				if (array.Length != size)
				{
					int? error = null;
					try
					{
						if (nativeError != null)
						{
							error = nativeError();
						}
					}
					catch
					{
					}
					Failure(at, size, array.Length, error, null);
				}
				if (at == _003Cimage_003EP && array.Length >= 84 && !Timestamp.HasValue)
				{
					int num = BitConverter.ToInt32(array, 60);
					if (num >= 64 && num <= array.Length - 84 && BitConverter.ToUInt32(array, num) == 17744)
					{
						Timestamp = BitConverter.ToUInt32(array, num + 8);
						ImageSize = BitConverter.ToUInt32(array, num + 80);
					}
				}
				return array;
			}
		}

		public HudDiscoveryReport Report(ulong address, double elapsed)
		{
			return new HudDiscoveryReport
			{
				reason = Reason,
				platform = Platform,
				profile = Profile,
				searchScope = SearchScope,
				functionRva = FunctionRva,
				functionSize = FunctionSize,
				entryPrefix = EntryPrefix,
				contextRejections = _rejections.ToArray(),
				accessorChecks = _accessors.ToArray(),
				selectedAddress = $"0x{address:X}",
				peTimestamp = Timestamp,
				peImageSize = ImageSize,
				executableSections = Sections,
				sectionBytesVisited = SectionBytes,
				bytesExamined = BytesExamined,
				candidateCount = Candidates,
				candidateRvas = _candidates.ToArray(),
				contextVerifiedCount = ContextVerifiedCount,
				contextRejectedCount = ContextRejected,
				contextReadFailureCount = ContextReadFailures,
				contextVerifiedRvas = _contextVerified.ToArray(),
				searchComplete = (Completed && !Incomplete),
				stoppedAfterAmbiguity = Ambiguous,
				readCalls = ReadCalls,
				requestedBytes = RequestedBytes,
				readFailureCount = Failures,
				headerReadFailures = HeaderFailures,
				fallbackChunks = FallbackChunks,
				unrecoveredPageReads = UnrecoveredPages,
				readFailures = _failures.ToArray(),
				exceptionType = ExceptionType,
				elapsedMs = elapsed
			};
		}
	}

	private static readonly byte[] HudEntry = Convert.FromHexString("488BF90F57C0F30F7F442440488B9190010000");

	private const uint NewSteamTimestamp = 1793966419u;

	private const uint SteamImageSize = 180391936u;

	private const uint NewHudStart = 44810416u;

	private const uint NewHudEnd = 44811628u;

	public static NavigationDestination? ReadCapturedWaypoint(Func<ulong, int, byte[]> read, ulong control, uint previousSequence)
	{
		checked
		{
			byte[] array = read(control + 260, 4);
			byte[] array2 = read(control + 258, 32);
			byte[] array3 = read(control + 260, 4);
			if (array.Length != 4 || array3.Length != 4 || array2.Length != 32 || array2[0] != 1 || !array.SequenceEqual(array3))
			{
				return null;
			}
			uint num = BitConverter.ToUInt32(array);
			if (num == previousSequence || (num & (true ? 1u : 0u)) != 0)
			{
				return null;
			}
			int num2 = 14;
			float num3 = BitConverter.ToSingle(array2, num2);
			float num4 = BitConverter.ToSingle(array2, num2 + 4);
			float num5 = BitConverter.ToSingle(array2, num2 + 8);
			if (!Geometry.FinitePosition(num3, num4, num5) || (num3 == 0f && num5 == 0f))
			{
				return null;
			}
			return new NavigationDestination(num3, num4, num5);
		}
	}

	public static ulong FindHudHook(Func<ulong, int, byte[]> read, ulong image)
	{
		return FindHudHookCore(read, image, null);
	}

	public static ulong FindHudHookWithDiagnostics(Func<ulong, int, byte[]> read, ulong image, Action<HudDiscoveryReport> publish, Func<int>? nativeError = null)
	{
		Func<ulong, int, byte[]> read2 = read;
		Func<int> nativeError2 = nativeError;
		HudScanState state = new HudScanState(image);
		long timestamp = Stopwatch.GetTimestamp();
		ulong address = 0uL;
		try
		{
			return address = FindHudHookCore((ulong at, int size) => state.Read(read2, at, size, nativeError2), image, state);
		}
		catch (Exception ex)
		{
			if (state.Reason != "read_exception")
			{
				state.Reason = "discovery_exception";
			}
			state.ExceptionType = ex.GetType().Name;
			throw;
		}
		finally
		{
			try
			{
				publish(state.Report(address, Stopwatch.GetElapsedTime(timestamp).TotalMilliseconds));
			}
			catch
			{
			}
		}
	}

	private static ulong FindHudHookCore(Func<ulong, int, byte[]> read, ulong image, HudScanState? diagnostic)
	{
		HudScanState diagnostic2 = diagnostic;
		if (!SupportedImage(read, image))
		{
			if (diagnostic2 != null)
			{
				diagnostic2.Reason = ((diagnostic2.HeaderFailures > 0) ? "header_read_failed" : "unsupported_image");
			}
			return 0uL;
		}
		bool flag = XboxImage(read, image);
		if (diagnostic2 != null)
		{
			diagnostic2.Platform = (flag ? "xbox" : "steam");
		}
		if (NewSteamImage(read, image))
		{
			return FindNewSteamHud(read, image, diagnostic2);
		}
		HashSet<ulong> found;
		bool limitExceeded;
		checked
		{
			if (flag)
			{
				found = new HashSet<ulong>();
				bool flag2 = false;
				limitExceeded = false;
				if (diagnostic2 != null)
				{
					diagnostic2.Phase = "section_header";
				}
				(ulong, ulong)[] array = ExecutableSections(read, image).ToArray();
				(ulong, ulong)[] array2 = array;
				for (int i = 0; i < array2.Length; i = unchecked(i + 1))
				{
					var (num, num2) = array2[i];
					if (diagnostic2 != null)
					{
						diagnostic2.Sections++;
						diagnostic2.SectionBytes += (long)num2;
					}
					int num4;
					for (ulong num3 = num; num3 < num + num2; num3 += (ulong)num4)
					{
						num4 = (int)Math.Min(1048576uL, num + num2 - num3);
						int num5 = (int)Math.Min((ulong)num4 + (ulong)HudEntry.Length - 1, num + num2 - num3);
						if (diagnostic2 != null)
						{
							diagnostic2.Phase = "code_chunk";
						}
						byte[] array3 = read(num3, num5);
						if (array3.Length == num5)
						{
							Scan(array3, num3);
						}
						else
						{
							if (diagnostic2 != null)
							{
								diagnostic2.FallbackChunks++;
							}
							for (int j = 0; j < num4; j += 4096)
							{
								int num6 = (int)Math.Min(4096 + (ulong)HudEntry.Length - 1, num + num2 - num3 - (ulong)j);
								if (diagnostic2 != null)
								{
									diagnostic2.Phase = "code_page";
								}
								byte[] array4 = read(num3 + (ulong)j, num6);
								if (array4.Length != num6)
								{
									flag2 = true;
									if (diagnostic2 != null)
									{
										diagnostic2.UnrecoveredPages++;
									}
								}
								Scan(array4, num3 + (ulong)j);
							}
						}
						if (limitExceeded)
						{
							if (diagnostic2 != null)
							{
								diagnostic2.Reason = "candidate_limit";
								diagnostic2.Ambiguous = true;
							}
							return 0uL;
						}
					}
				}
				if (diagnostic2 != null)
				{
					diagnostic2.Completed = true;
					diagnostic2.Reason = ((diagnostic2.Sections != 0) ? ((found.Count != 1) ? (diagnostic2.Incomplete ? "memory_read_failed" : "no_match") : (diagnostic2.Incomplete ? "unique_match_partial_reads" : "unique_match")) : ((diagnostic2.HeaderFailures > 0) ? "header_read_failed" : "no_executable_sections"));
				}
				if (found.Count > 1)
				{
					if (!flag2)
					{
						HudScanState hudScanState = diagnostic2;
						if (hudScanState == null || !hudScanState.Incomplete)
						{
							List<ulong> list = new List<ulong>();
							bool flag3 = false;
							foreach (ulong item in found)
							{
								if (diagnostic2 != null)
								{
									diagnostic2.Phase = "xbox_navigation_context";
								}
								switch (VerifyXboxNavigationContext(read, item, array))
								{
								case HudContext.Verified:
									list.Add(item);
									diagnostic2?.ContextVerified(item);
									break;
								case HudContext.ReadFailed:
									flag3 = true;
									if (diagnostic2 != null)
									{
										diagnostic2.ContextReadFailures++;
									}
									break;
								default:
									if (diagnostic2 != null)
									{
										diagnostic2.ContextRejected++;
									}
									break;
								}
							}
							if (diagnostic2 != null)
							{
								diagnostic2.Reason = (flag3 ? "context_read_failed" : ((list.Count == 1) ? "unique_context_match" : ((list.Count > 1) ? "multiple_context_matches" : "multiple_matches")));
							}
							if (flag3 || list.Count != 1)
							{
								return 0uL;
							}
							return list[0];
						}
					}
					if (diagnostic2 != null)
					{
						diagnostic2.Reason = "memory_read_failed";
					}
					return 0uL;
				}
				if (found.Count != 1)
				{
					return 0uL;
				}
				return found.Single();
			}
			ulong num7 = image + 44810427;
			if (diagnostic2 != null)
			{
				diagnostic2.Phase = "steam_fixed_entry";
			}
			byte[] array5 = read(num7, HudEntry.Length);
			bool flag4 = array5.SequenceEqual(HudEntry);
			if (diagnostic2 != null)
			{
				diagnostic2.BytesExamined += array5.Length;
				diagnostic2.Completed = true;
				if (array5.Length != HudEntry.Length)
				{
					diagnostic2.UnrecoveredPages++;
				}
				if (flag4)
				{
					diagnostic2.Candidate(num7);
				}
				diagnostic2.Reason = ((!flag4) ? (diagnostic2.Incomplete ? "memory_read_failed" : "no_match") : (diagnostic2.Incomplete ? "unique_match_partial_reads" : "unique_match"));
			}
			if (!flag4)
			{
				return 0uL;
			}
			return num7;
		}
		void Scan(byte[] bytes, ulong at)
		{
			checked
			{
				if (diagnostic2 != null)
				{
					diagnostic2.BytesExamined += bytes.Length;
				}
				for (int k = 0; k <= bytes.Length - HudEntry.Length; k++)
				{
					if (bytes[k] == HudEntry[0] && bytes.AsSpan(k, 11).SequenceEqual(HudEntry.AsSpan(0, 11)) && bytes.AsSpan(k + 12, HudEntry.Length - 12).SequenceEqual(HudEntry.AsSpan(12)) && found.Add(at + (ulong)k))
					{
						diagnostic2?.Candidate(at + (ulong)k);
						if (found.Count > 128)
						{
							limitExceeded = true;
							break;
						}
					}
				}
			}
		}
	}

	public static bool IsSupportedSteamIdentity(uint timestamp, uint size)
	{
		if (size == 180391936)
		{
			if (timestamp != 1770649234)
			{
				return timestamp == 1793966419;
			}
			return true;
		}
		return false;
	}

	private static bool NewSteamImage(Func<ulong, int, byte[]> read, ulong image)
	{
		byte[] array = read(image, 4096);
		if (array.Length != 4096)
		{
			return false;
		}
		int num = BitConverter.ToInt32(array, 60);
		checked
		{
			if (num >= 64 && num <= array.Length - 84 && BitConverter.ToUInt32(array, num + 8) == 1793966419)
			{
				return BitConverter.ToUInt32(array, num + 80) == 180391936;
			}
			return false;
		}
	}

	private static bool EntryMatches(ReadOnlySpan<byte> bytes)
	{
		if (bytes.Length >= HudEntry.Length && bytes.Slice(0, 11).SequenceEqual(HudEntry.AsSpan(0, 11)))
		{
			return bytes.Slice(12, checked(HudEntry.Length - 12)).SequenceEqual(HudEntry.AsSpan(12));
		}
		return false;
	}

	private static ulong FindNewSteamHud(Func<ulong, int, byte[]> read, ulong image, HudScanState? diagnostic)
	{
		HudScanState diagnostic2 = diagnostic;
		if (diagnostic2 != null)
		{
			diagnostic2.Profile = "steam-1.688.317.0-semantic";
			diagnostic2.SearchScope = "build_function";
			diagnostic2.Phase = "steam_profile_header";
		}
		byte[] array = read(image, 4096);
		if (array.Length != 4096)
		{
			return Reject("header_read_failed", "profile_header_short_read");
		}
		int num = BitConverter.ToInt32(array, 60);
		(ulong Start, ulong Size)[] sections;
		byte[] body;
		checked
		{
			int num2 = num + 24;
			if (num < 64 || num2 > array.Length - 144 || BitConverter.ToUInt16(array, num + 4) != 34404 || BitConverter.ToUInt16(array, num2) != 523 || BitConverter.ToUInt16(array, num + 20) < 144)
			{
				return Reject("invalid_profile_header", "expected_amd64_pe32plus");
			}
			sections = ExecutableSections(read, image).ToArray();
			if (diagnostic2 != null)
			{
				diagnostic2.Sections = sections.Length;
			}
			if (!Executable(image + 44810416, 1212))
			{
				return Reject("invalid_function_bounds", "hud_function_not_executable");
			}
			uint num3 = BitConverter.ToUInt32(array, num2 + 136);
			uint num4 = BitConverter.ToUInt32(array, num2 + 140);
			if (num3 >= 180391936 || num4 < 12 || unchecked(num4 % 12) != 0 || num4 > 180391936 - num3 || unchecked(num4 / 12) > 1000000)
			{
				return Reject("invalid_function_bounds", "exception_directory_invalid");
			}
			if (diagnostic2 != null)
			{
				diagnostic2.Phase = "steam_function_boundary";
			}
			int num5 = 0;
			int num6 = (int)unchecked(num4 / 12) - 1;
			bool flag = false;
			while (num5 <= num6)
			{
				int num7 = num5 + unchecked(checked(num6 - num5) / 2);
				byte[] array2 = read(image + num3 + (ulong)num7 * 12, 12);
				if (array2.Length != 12)
				{
					return Reject("memory_read_failed", "exception_entry_short_read");
				}
				uint num8 = BitConverter.ToUInt32(array2);
				uint num9 = BitConverter.ToUInt32(array2, 4);
				if (44810416 < num8)
				{
					num6 = num7 - 1;
					continue;
				}
				if (44810416 >= num9)
				{
					num5 = num7 + 1;
					continue;
				}
				flag = num8 == 44810416 && num9 == 44811628 && BitConverter.ToUInt32(array2, 8) < 180391936;
				break;
			}
			if (!flag)
			{
				return Reject("invalid_function_bounds", "hud_function_boundary_changed");
			}
			if (diagnostic2 != null)
			{
				diagnostic2.Phase = "steam_navigation_context";
				diagnostic2.FunctionRva = $"0x{44810416:X}";
				diagnostic2.FunctionSize = 1212;
			}
			body = read(image + 44810416, 1212);
			if (body.Length != 1212)
			{
				return Reject("memory_read_failed", "hud_function_short_read");
			}
			if (diagnostic2 != null)
			{
				diagnostic2.BytesExamined += body.Length;
				diagnostic2.SectionBytes = body.Length;
				diagnostic2.Completed = true;
			}
			List<int> list = new List<int>();
			for (int j = 0; j <= body.Length - HudEntry.Length; j++)
			{
				if (EntryMatches(body.AsSpan(j)))
				{
					list.Add(j);
					diagnostic2?.Candidate(image + 44810416 + (ulong)j);
				}
			}
			if (list.Count != 1)
			{
				return Reject((list.Count == 0) ? "no_match" : "multiple_matches", (list.Count == 0) ? "replayable_hud_entry_absent" : "ambiguous_hud_entry");
			}
			ulong num10 = image + 44810416 + (ulong)list[0];
			if (diagnostic2 != null)
			{
				diagnostic2.EntryPrefix = Convert.ToHexString(body.AsSpan(list[0], Math.Min(32, body.Length - list[0])));
			}
			if (!At(80, "488B8788010000") || !At(92, "488B8790010000"))
			{
				return Reject("context_rejected", "hud_module_lifetime_fields");
			}
			if (!At(932, "F30F10531CF20F106314"))
			{
				return Reject("context_rejected", "terminal_xyz_offsets");
			}
			(int, string, string, bool)[] array3 = new(int, string, string, bool)[3]
			{
				(121, "module_manager_accessor", "40534883EC20488B8978010000488BDAE800000000488BC34883C4205BC3", true),
				(304, "route_active_accessor", "488B81280100000FB64058C3", false),
				(899, "terminal_node_accessor", "488B4150482B414848A9F8FFFFFF7409488B4150488B40F8C333C0C3", false)
			};
			for (int k = 0; k < array3.Length; k = unchecked(k + 1))
			{
				(int, string, string, bool) tuple = array3[k];
				int item = tuple.Item1;
				string item2 = tuple.Item2;
				string item3 = tuple.Item3;
				bool manager = tuple.Item4;
				if (body[item] != 232)
				{
					return Reject("context_rejected", item2 + ":call_opcode");
				}
				long num11 = (long)(image + 44810416) + item + 5 + BitConverter.ToInt32(body, item + 1);
				byte[] expected = Convert.FromHexString(item3);
				if (num11 < 0 || !Executable((ulong)num11, expected.Length))
				{
					return Reject("context_rejected", item2 + ":outside_executable_image");
				}
				string pattern = string.Concat(expected.Select((byte value, int index) => (!manager || index < 17 || index >= 21) ? value.ToString("X2") : "??"));
				byte[] code = read((ulong)num11, expected.Length);
				if (code.Length != expected.Length)
				{
					if (diagnostic2 != null)
					{
						diagnostic2.ContextReadFailures++;
						diagnostic2.Accessor(item2, (ulong)num11, expected.Length, code, pattern, Array.Empty<int>(), "short_read");
					}
					return Reject("context_read_failed", item2 + ":short_read");
				}
				int[] array4 = (from i in Enumerable.Range(0, expected.Length)
					where (!manager || i < 17 || i >= 21) && code[i] != expected[i]
					select i).ToArray();
				if (array4.Length != 0)
				{
					diagnostic2?.Accessor(item2, (ulong)num11, expected.Length, code, pattern, array4, "code_mismatch");
					return Reject("context_rejected", item2 + ":code_mismatch");
				}
				if (manager)
				{
					long num12 = num11 + 21 + BitConverter.ToInt32(code, 17);
					if (num12 < 0 || !Executable((ulong)num12, 1))
					{
						diagnostic2?.Accessor(item2, (ulong)num11, expected.Length, code, pattern, Array.Empty<int>(), "nested_target_outside_image");
						return Reject("context_rejected", item2 + ":nested_target_outside_image");
					}
				}
				diagnostic2?.Accessor(item2, (ulong)num11, expected.Length, code, pattern, Array.Empty<int>(), "verified");
			}
			diagnostic2?.ContextVerified(num10);
			if (diagnostic2 != null)
			{
				diagnostic2.Reason = "unique_context_match";
			}
			return num10;
		}
		bool At(int offset, string hex)
		{
			byte[] array5 = Convert.FromHexString(hex);
			if (offset >= 0 && offset <= checked(body.Length - array5.Length))
			{
				return body.AsSpan(offset, array5.Length).SequenceEqual(array5);
			}
			return false;
		}
		bool Executable(ulong address, int count)
		{
			return sections.Any(((ulong Start, ulong Size) s) => checked(address >= s.Start && address - s.Start <= s.Size && (ulong)count <= s.Size - (address - s.Start)));
		}
		ulong Reject(string reason, string check)
		{
			if (diagnostic2 != null)
			{
				diagnostic2.Reason = reason;
				diagnostic2.Reject(check);
			}
			return 0uL;
		}
	}

	private static bool NewSteamOwnedType(Func<ulong, int, byte[]> read, ulong image, ulong obj, ulong expectedTable, IReadOnlyList<(ulong Start, ulong Size)> executable)
	{
		if (obj < 65536)
		{
			return false;
		}
		byte[] array = read(obj, 8);
		checked
		{
			if (array.Length != 8 || BitConverter.ToUInt64(array) != image + expectedTable)
			{
				return false;
			}
			byte[] array2 = read(image + expectedTable - 8, 16);
			if (array2.Length != 16)
			{
				return false;
			}
			ulong num = BitConverter.ToUInt64(array2);
			ulong method = BitConverter.ToUInt64(array2, 8);
			if (!InImage(num, 24uL) || !executable.Any(((ulong Start, ulong Size) s) => method >= s.Start && method - s.Start < s.Size))
			{
				return false;
			}
			byte[] array3 = read(num, 24);
			if (array3.Length != 24 || BitConverter.ToUInt32(array3) != 1 || image + BitConverter.ToUInt32(array3, 20) != num)
			{
				return false;
			}
			var (num2, text) = expectedTable switch
			{
				112762536uL => (160962104u, "98732708212762"), 
				112496856uL => (160409448u, "44212393350717"), 
				117512088uL => (166382664u, "58437325032156"), 
				_ => (0u, ""), 
			};
			if (num2 == 0 || BitConverter.ToUInt32(array3, 12) != num2 || !InImage(image + num2 + 16, 128uL))
			{
				return false;
			}
			byte[] array4 = read(image + num2 + 16, 128);
			if (array4.Length != 128)
			{
				return false;
			}
			int num3 = Array.IndexOf(array4, (byte)0);
			if (num3 > 0 && num3 < 128)
			{
				return Encoding.ASCII.GetString(array4, 0, num3).TrimEnd(' ') == text;
			}
			return false;
		}
		bool InImage(ulong at, ulong count)
		{
			checked
			{
				if (at >= image && at - image < 180391936)
				{
					return count <= 180391936 - (at - image);
				}
				return false;
			}
		}
	}

	private static HudContext VerifyXboxNavigationContext(Func<ulong, int, byte[]> read, ulong candidate, IReadOnlyList<(ulong Start, ulong Size)> sections)
	{
		IReadOnlyList<(ulong Start, ulong Size)> sections2 = sections;
		if (candidate < 27)
		{
			return HudContext.Rejected;
		}
		checked
		{
			ulong num = candidate - 27;
			if (!Executable(num, 1212))
			{
				return HudContext.Rejected;
			}
			byte[] array = read(num, 1212);
			if (array.Length != 1212)
			{
				return HudContext.ReadFailed;
			}
			if (!SHA256.HashData(array).AsSpan().SequenceEqual(Convert.FromHexString("5C1A612E50DBCC0C465B0DD3D272535F1954EB2DBC56E2497A6C88E9CE4053EE")))
			{
				return HudContext.Rejected;
			}
			(int, string)[] array2 = new(int, string)[3]
			{
				(121, "40534883EC20488B8978010000488BDAE88BFA1702488BC34883C4205BC3"),
				(304, "488B81280100000FB64058C3"),
				(899, "488B4150482B414848A9F8FFFFFF7409488B4150488B40F8C333C0C3")
			};
			for (int i = 0; i < array2.Length; i = unchecked(i + 1))
			{
				var (num2, s2) = array2[i];
				if (array[num2] != 232)
				{
					return HudContext.Rejected;
				}
				long num3 = (long)num + num2 + 5 + BitConverter.ToInt32(array, num2 + 1);
				byte[] array3 = Convert.FromHexString(s2);
				if (num3 < 0 || !Executable((ulong)num3, array3.Length))
				{
					return HudContext.Rejected;
				}
				byte[] array4 = read((ulong)num3, array3.Length);
				if (array4.Length != array3.Length)
				{
					return HudContext.ReadFailed;
				}
				if (!array4.SequenceEqual(array3))
				{
					return HudContext.Rejected;
				}
			}
			return HudContext.Verified;
		}
		bool Executable(ulong at, int size)
		{
			return sections2.Any(((ulong Start, ulong Size) s) => checked(at >= s.Start && at - s.Start <= s.Size && (ulong)size <= s.Size - (at - s.Start)));
		}
	}

	private static bool SupportedImage(Func<ulong, int, byte[]> read, ulong image)
	{
		byte[] array = read(image, 4096);
		if (array.Length != 4096 || array[0] != 77 || array[1] != 90)
		{
			return false;
		}
		int num = BitConverter.ToInt32(array, 60);
		checked
		{
			if (num < 64 || num > array.Length - 84 || BitConverter.ToUInt32(array, num) != 17744)
			{
				return false;
			}
			uint num2 = BitConverter.ToUInt32(array, num + 8);
			uint num3 = BitConverter.ToUInt32(array, num + 80);
			if (num2 == 1793966419 && num3 == 180391936)
			{
				int num4 = num + 24;
				if (num4 <= array.Length - 144 && BitConverter.ToUInt16(array, num + 4) == 34404 && BitConverter.ToUInt16(array, num4) == 523)
				{
					return BitConverter.ToUInt16(array, num + 20) >= 144;
				}
				return false;
			}
			if (num2 != 1770649234 || num3 != 180391936)
			{
				if (num2 == 1770648920)
				{
					return num3 == 176009216;
				}
				return false;
			}
			return true;
		}
	}

	private static bool XboxImage(Func<ulong, int, byte[]> read, ulong image)
	{
		byte[] array = read(image, 4096);
		if (array.Length != 4096)
		{
			return false;
		}
		int num = BitConverter.ToInt32(array, 60);
		checked
		{
			if (num >= 64 && num <= array.Length - 84 && BitConverter.ToUInt32(array, num + 8) == 1770648920)
			{
				return BitConverter.ToUInt32(array, num + 80) == 176009216;
			}
			return false;
		}
	}

	private static IEnumerable<(ulong Start, ulong Size)> ExecutableSections(Func<ulong, int, byte[]> read, ulong image)
	{
		byte[] pe = read(image, 4096);
		if (pe.Length != 4096)
		{
			yield break;
		}
		int num = BitConverter.ToInt32(pe, 60);
		checked
		{
			if (num < 64 || num > pe.Length - 84)
			{
				yield break;
			}
			ushort count = BitConverter.ToUInt16(pe, num + 6);
			ushort num2 = BitConverter.ToUInt16(pe, num + 20);
			int table = num + 24 + num2;
			uint imageSize = BitConverter.ToUInt32(pe, num + 80);
			bool flag = ((count > 96 || count == 0) ? true : false);
			if (flag || table < num + 24 || table > pe.Length - count * 40)
			{
				yield break;
			}
			for (int i = 0; i < count; i++)
			{
				int num3 = table + i * 40;
				uint num4 = BitConverter.ToUInt32(pe, num3 + 8);
				uint num5 = BitConverter.ToUInt32(pe, num3 + 12);
				if ((BitConverter.ToUInt32(pe, num3 + 36) & 0x20000000u) != 0 && num5 < imageSize && num4 != 0 && num4 <= imageSize - num5)
				{
					yield return (Start: image + num5, Size: num4);
				}
			}
		}
	}

	private static bool OwnedType(Func<ulong, int, byte[]> read, ulong image, ulong obj, IReadOnlyList<(ulong Start, ulong Size)> executable)
	{
		byte[] array = read(obj, 8);
		if (array.Length != 8)
		{
			return false;
		}
		ulong num = BitConverter.ToUInt64(array);
		checked
		{
			if (num < 8 || !InImage(num - 8, 16uL))
			{
				return false;
			}
			byte[] array2 = read(num - 8, 16);
			if (array2.Length != 16)
			{
				return false;
			}
			ulong num2 = BitConverter.ToUInt64(array2);
			ulong function = BitConverter.ToUInt64(array2, 8);
			if (!InImage(num2, 24uL) || !executable.Any(((ulong Start, ulong Size) s) => function >= s.Start && function - s.Start < s.Size))
			{
				return false;
			}
			byte[] array3 = read(num2, 24);
			if (array3.Length != 24 || BitConverter.ToUInt32(array3) != 1 || image + BitConverter.ToUInt32(array3, 20) != num2)
			{
				return false;
			}
			ulong num3 = image + BitConverter.ToUInt32(array3, 12);
			if (!InImage(num3, 17uL))
			{
				return false;
			}
			byte[] array4 = read(num3 + 16, 128);
			int num4 = Array.IndexOf(array4, (byte)0);
			if (num4 > 0 && num4 < 128)
			{
				return array4.Take(num4).All((byte c) => c >= 32 && c < 127);
			}
			return false;
		}
		bool InImage(ulong at, ulong count)
		{
			checked
			{
				if (at >= image && at - image < 176009216)
				{
					return count <= 176009216 - (at - image);
				}
				return false;
			}
		}
	}

	public static NavigationDestination? Read(Func<ulong, int, byte[]> read, ulong image, ulong hud)
	{
		return ReadCore(read, image, hud, null);
	}

	public static NavigationDestination? ReadWithDiagnostics(Func<ulong, int, byte[]> read, ulong image, ulong hud, Action<NavigationRouteReport> publish)
	{
		return ReadCore(read, image, hud, publish);
	}

	private static NavigationDestination? ReadCore(Func<ulong, int, byte[]> read, ulong image, ulong hud, Action<NavigationRouteReport>? publish)
	{
		Action<NavigationRouteReport> publish2 = publish;
		Func<ulong, int, byte[]> read2 = read;
		ulong module = 0uL;
		ulong route = 0uL;
		string profile = "legacy";
		if (!SupportedImage(read2, image))
		{
			return Reject("unsupported_image");
		}
		bool xbox = XboxImage(read2, image);
		bool newer = NewSteamImage(read2, image);
		profile = (newer ? "steam-1.688.317.0" : (xbox ? "xbox-3.688.109.0" : "steam-1.688.109.0"));
		(ulong Start, ulong Size)[] executable = ((xbox || newer) ? ExecutableSections(read2, image).ToArray() : Array.Empty<(ulong, ulong)>());
		ulong num = U64(hud);
		if (!Type(hud, 112762536uL))
		{
			return Reject("hud_type_mismatch");
		}
		checked
		{
			module = U64(hud + 392);
			ulong num2 = U64(hud + 400);
			ulong num3 = U64(module);
			if (!Alive(num2))
			{
				return Reject("module_not_alive");
			}
			if (!Type(module, 112496856uL))
			{
				return Reject("module_type_mismatch");
			}
			ulong num4 = U64(module + 376);
			route = U64(num4);
			ulong num5 = U64(num4 + 8);
			ulong num6 = U64(route);
			if (!Alive(num5))
			{
				return Reject("route_not_alive");
			}
			if (!Type(route, 117512088uL) || num == num3 || num6 == num3 || num6 == num)
			{
				return Reject("route_type_mismatch");
			}
			ulong num7 = U64(route + 296);
			if (!Flag(num7 + 88))
			{
				return Reject("route_inactive");
			}
			ulong num8 = U64(route + 72);
			ulong num9 = U64(route + 80);
			ulong num10 = U64(route + 88);
			if (num8 < 65536 || num9 < num8 || num9 - num8 < 8 || num9 - num8 > 65536 || ((num9 - num8) & 7) != 0L || num10 < num9 || num10 - num8 > 1048576)
			{
				return Reject("route_vector_invalid");
			}
			ulong num11 = U64(num9 - 8);
			if (num11 < 65536)
			{
				return Reject("terminal_node_invalid");
			}
			byte[] array = read2(num11 + 20, 12);
			if (array.Length != 12)
			{
				return Reject("endpoint_read_failed");
			}
			float num12 = BitConverter.ToSingle(array);
			float num13 = BitConverter.ToSingle(array, 4);
			float num14 = BitConverter.ToSingle(array, 8);
			if (!Geometry.FinitePosition(num12, num13, num14) || (num12 == 0f && num14 == 0f))
			{
				return Reject("endpoint_invalid");
			}
			if (U64(hud) != num || U64(module) != num3 || U64(route) != num6 || U64(hud + 392) != module || U64(hud + 400) != num2 || !Alive(num2) || U64(module + 376) != num4 || U64(num4) != route || U64(num4 + 8) != num5 || !Alive(num5) || U64(route + 296) != num7 || !Flag(num7 + 88) || U64(route + 72) != num8 || U64(route + 80) != num9 || U64(route + 88) != num10 || U64(num9 - 8) != num11 || !array.SequenceEqual(read2(num11 + 20, 12)))
			{
				return Reject("route_changed_during_read");
			}
			Report("accepted");
			return new NavigationDestination(num12, num13, num14);
		}
		bool Alive(ulong at)
		{
			if (at < 65536)
			{
				return false;
			}
			byte[] array3 = read2(checked(at + 8), 4);
			if (array3.Length == 4)
			{
				return BitConverter.ToInt32(array3) > 0;
			}
			return false;
		}
		bool Flag(ulong at)
		{
			byte[] array2 = read2(at, 1);
			if (array2 != null && array2.Length == 1)
			{
				return array2[0] == 1;
			}
			return false;
		}
		NavigationDestination? Reject(string reason)
		{
			Report(reason);
			return null;
		}
		void Report(string reason)
		{
			try
			{
				publish2?.Invoke(new NavigationRouteReport(reason, profile, $"0x{hud:X}", $"0x{module:X}", $"0x{route:X}"));
			}
			catch
			{
			}
		}
		bool Type(ulong obj, ulong steamTable)
		{
			if (!newer)
			{
				if (!xbox)
				{
					return U64(obj) == checked(image + steamTable);
				}
				return OwnedType(read2, image, obj, executable);
			}
			return NewSteamOwnedType(read2, image, obj, steamTable, executable);
		}
		ulong U64(ulong at)
		{
			byte[] array4 = read2(at, 8);
			if (array4.Length != 8)
			{
				return 0uL;
			}
			return BitConverter.ToUInt64(array4);
		}
	}

	public static object Describe(Func<ulong, int, byte[]> read, ulong hud)
	{
		Func<ulong, int, byte[]> read2 = read;
		checked
		{
			ulong num = U64(hud + 392);
			ulong num2 = U64(num + 376);
			ulong num3 = U64(num2);
			ulong num4 = U64(num3 + 296);
			return new
			{
				hud = $"0x{hud:X}",
				hudTable = $"0x{U64(hud):X}",
				module = $"0x{num:X}",
				moduleTable = $"0x{U64(num):X}",
				manager = $"0x{num2:X}",
				route = $"0x{num3:X}",
				routeTable = $"0x{U64(num3):X}",
				state = $"0x{num4:X}",
				active = read2(num4 + 88, 1),
				begin = $"0x{U64(num3 + 72):X}",
				end = $"0x{U64(num3 + 80):X}"
			};
		}
		ulong U64(ulong at)
		{
			byte[] array = read2(at, 8);
			if (array.Length != 8)
			{
				return 0uL;
			}
			return BitConverter.ToUInt64(array);
		}
	}
}
