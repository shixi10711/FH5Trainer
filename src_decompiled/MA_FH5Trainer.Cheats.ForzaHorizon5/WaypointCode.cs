using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace MA_FH5Trainer.Cheats.ForzaHorizon5;

internal static class WaypointCode
{
	private sealed class Code
	{
		[CompilerGenerated]
		private int _003Corigin_003EP;

		private readonly List<byte> _bytes;

		private readonly Dictionary<string, int> _labels;

		private readonly List<(int At, string Label)> _branches;

		public int Length => checked(_003Corigin_003EP + _bytes.Count);

		public Code(int origin)
		{
			_003Corigin_003EP = origin;
			_bytes = new List<byte>();
			_labels = new Dictionary<string, int>();
			_branches = new List<(int, string)>();
		}

		public void Emit(params byte[] bytes)
		{
			_bytes.AddRange(bytes);
		}

		public void Bytes(byte[] bytes)
		{
			_bytes.AddRange(bytes);
		}

		public void Int(int value)
		{
			Bytes(BitConverter.GetBytes(value));
		}

		public void Rip(int target, byte[] prefix, byte[] suffix)
		{
			Emit(prefix);
			Int(checked(target - (_003Corigin_003EP + _bytes.Count + 4 + suffix.Length)));
			Emit(suffix);
		}

		public void Jump(byte condition, string label)
		{
			Emit(15, condition);
			_branches.Add((_bytes.Count, label));
			Int(0);
		}

		public void JumpAlways(string label)
		{
			Emit(233);
			_branches.Add((_bytes.Count, label));
			Int(0);
		}

		public void JumpTo(int offset)
		{
			Emit(233);
			Int(checked(offset - Length - 4));
		}

		public void PadTo(int offset)
		{
			if (Length > offset)
			{
				throw new InvalidOperationException("Code overlaps control data");
			}
			while (Length < offset)
			{
				Emit(default(byte));
			}
		}

		public void Mark(string label)
		{
			_labels.Add(label, _bytes.Count);
		}

		public byte[] Finish()
		{
			byte[] array = _bytes.ToArray();
			foreach (var (num, key) in _branches)
			{
				BitConverter.GetBytes(checked(_labels[key] - num - 4)).CopyTo(array, num);
			}
			return array;
		}
	}

	public const int EnabledOffset = 256;

	public const int PendingOffset = 257;

	public const int PositionOffset = 272;

	public const int ValidOffset = 258;

	public const int SequenceOffset = 260;

	public const int TargetOffset = 288;

	public const int RequestPositionOffset = 304;

	public const int ObservedTargetOffset = 320;

	public const int CommitPhaseOffset = 328;

	public const int CommitSourceOffset = 329;

	public const int ControlPointerOffset = 544;

	private const int PhysicsOffset = 768;

	private const int NavigationCommitOffset = 512;

	public const int HudPointerOffset = 64;

	public const int HudControlPointerOffset = 72;

	public const int HudSequenceOffset = 80;

	public const int SpeedConsumedOffset = 592;

	public const int BrakeConsumedOffset = 596;

	public const int SpeedConsumerOffset = 608;

	public const int BrakeConsumerOffset = 616;

	public const byte HeldPulseTicks = 16;

	public const string CaptureSignature = "0F 10 97 30 02 00 00 0F 28 ? 0F C2 ? 00 0F 50";

	private const int CarControlEnd = 491;

	public static bool IsCaptureSite(byte[] bytes)
	{
		if (bytes.Length >= 16 && bytes.AsSpan(0, 7).SequenceEqual(new byte[7] { 15, 16, 151, 48, 2, 0, 0 }) && bytes[7] == 15 && bytes[8] == 40 && bytes[10] == 15 && bytes[11] == 194 && bytes[13] == 0 && bytes[14] == 15)
		{
			return bytes[15] == 80;
		}
		return false;
	}

	public static byte[] BuildHudCapture()
	{
		Code code = new Code(0);
		code.Emit(156, 80, 81, 72, 131, 236, 16, 243, 15, 127, 4, 36);
		code.Rip(64, new byte[3] { 72, 137, 13 }, Array.Empty<byte>());
		code.Rip(80, new byte[2] { 255, 5 }, Array.Empty<byte>());
		code.JumpAlways("commit");
		code.PadTo(128);
		code.Mark("commit");
		code.Rip(72, new byte[3] { 72, 139, 5 }, Array.Empty<byte>());
		code.Emit(72, 133, 192);
		code.Jump(132, "return");
		(int, int)[] array = new(int, int)[3]
		{
			(328, 2),
			(256, 1),
			(257, 1)
		};
		for (int i = 0; i < array.Length; i++)
		{
			var (value, num) = array[i];
			code.Emit(128, 184);
			code.Int(value);
			code.Emit(checked((byte)num));
			code.Jump(133, "return");
		}
		code.Emit(72, 139, 136);
		code.Int(288);
		code.Emit(72, 133, 201);
		code.Jump(132, "return");
		code.Emit(72, 59, 136);
		code.Int(320);
		code.Jump(133, "return");
		code.Emit(81, 49, 201, 134, 136);
		code.Int(257);
		code.Emit(128, 249, 1, 89);
		code.Jump(133, "return");
		code.Emit(15, 16, 128);
		code.Int(304);
		code.Emit(15, 17, 65, 80, 15, 87, 192, 15, 17, 65, 32);
		code.Emit(198, 128);
		code.Int(329);
		code.Emit(2);
		code.Emit(198, 128);
		code.Int(256);
		code.Emit(default(byte));
		code.Mark("return");
		code.Emit(243, 15, 111, 4, 36, 72, 131, 196, 16, 89, 88, 157);
		code.Emit(72, 139, 249, 15, 87, 192);
		return code.Finish();
	}

	public static byte[] BuildCapture()
	{
		Code code = new Code(0);
		code.Emit(15, 16, 151, 48, 2, 0, 0, 156, 80, 81, 72, 131, 236, 16, 243, 15, 127, 4, 36);
		code.Rip(260, new byte[2] { 255, 5 }, Array.Empty<byte>());
		code.Rip(258, new byte[2] { 198, 5 }, new byte[1]);
		code.Rip(272, new byte[3] { 15, 17, 21 }, Array.Empty<byte>());
		code.Emit(139, 135);
		code.Int(560);
		code.Emit(11, 135);
		code.Int(564);
		code.Emit(11, 135);
		code.Int(568);
		code.Emit(37);
		code.Int(int.MaxValue);
		code.Emit(133, 192);
		code.Jump(133, "validate");
		code.Rip(272, new byte[3] { 15, 17, 37 }, Array.Empty<byte>());
		code.Mark("validate");
		int[] array = new int[3] { 0, 4, 8 };
		foreach (int num in array)
		{
			code.Rip(checked(272 + num), new byte[2] { 139, 5 }, Array.Empty<byte>());
			code.Emit(37);
			code.Int(int.MaxValue);
			code.Emit(61);
			code.Int(2139095040);
			code.Jump(131, "end");
		}
		code.Rip(272, new byte[2] { 139, 5 }, Array.Empty<byte>());
		code.Rip(280, new byte[2] { 11, 5 }, Array.Empty<byte>());
		code.Emit(37);
		code.Int(int.MaxValue);
		code.Emit(133, 192);
		code.Jump(132, "end");
		code.Rip(258, new byte[2] { 198, 5 }, new byte[1] { 1 });
		code.Mark("end");
		code.Rip(260, new byte[2] { 255, 5 }, Array.Empty<byte>());
		code.JumpAlways("commit");
		if (code.Length > 256)
		{
			throw new InvalidOperationException("Waypoint code overlaps its control data");
		}
		code.PadTo(512);
		code.Mark("commit");
		code.Rip(328, new byte[2] { 128, 61 }, new byte[1] { 1 });
		code.Jump(133, "return");
		code.Rip(256, new byte[2] { 128, 61 }, new byte[1] { 1 });
		code.Jump(133, "return");
		code.Rip(257, new byte[2] { 128, 61 }, new byte[1] { 1 });
		code.Jump(133, "return");
		code.Rip(288, new byte[3] { 72, 139, 5 }, Array.Empty<byte>());
		code.Emit(72, 133, 192);
		code.Jump(132, "return");
		code.Rip(320, new byte[3] { 72, 59, 5 }, Array.Empty<byte>());
		code.Jump(133, "return");
		code.Emit(49, 201);
		code.Rip(257, new byte[2] { 134, 13 }, Array.Empty<byte>());
		code.Emit(128, 249, 1);
		code.Jump(133, "return");
		code.Rip(304, new byte[3] { 15, 16, 5 }, Array.Empty<byte>());
		code.Emit(15, 17, 64, 80);
		code.Emit(15, 87, 192, 15, 17, 64, 32);
		code.Rip(329, new byte[2] { 198, 5 }, new byte[1] { 1 });
		code.Rip(257, new byte[2] { 198, 5 }, new byte[1]);
		code.Rip(256, new byte[2] { 198, 5 }, new byte[1]);
		code.Mark("return");
		code.Emit(243, 15, 111, 4, 36, 72, 131, 196, 16, 89, 88, 157);
		return code.Finish();
	}

	public static byte[] BuildLocalPlayerHook(byte[] original, bool diagnostics = false)
	{
		byte[] original2 = original;
		checked
		{
			if (original2.Length + 5 > 491)
			{
				throw new ArgumentException("Local player code overlaps existing controls", "original");
			}
			Code code = new Code(768);
			code.Emit(156, 80, 81, 72, 131, 236, 16, 243, 15, 127, 4, 36);
			code.Rip(544, new byte[3] { 72, 139, 5 }, Array.Empty<byte>());
			code.Emit(72, 133, 192);
			code.Jump(132, "end");
			code.Emit(128, 184);
			code.Int(256);
			code.Emit(1);
			code.Jump(133, "end");
			code.Emit(128, 184);
			code.Int(257);
			code.Emit(1);
			code.Jump(133, "end");
			code.Emit(72, 139, 136);
			code.Int(288);
			code.Emit(72, 57, 207);
			code.Jump(133, "end");
			code.Emit(128, 184);
			code.Int(328);
			code.Emit(default(byte));
			code.Jump(132, "physicsCommit");
			code.Emit(72, 137, 184);
			code.Int(320);
			code.JumpAlways("end");
			code.Mark("physicsCommit");
			code.Emit(128, 184);
			code.Int(328);
			code.Emit(default(byte));
			code.Jump(133, "end");
			code.Emit(15, 16, 128);
			code.Int(304);
			code.Emit(15, 17, 71, 80, 15, 87, 192, 15, 17, 71, 32);
			code.Emit(198, 128);
			code.Int(329);
			code.Emit(default(byte));
			code.Emit(198, 128);
			code.Int(257);
			code.Emit(default(byte));
			code.Emit(198, 128);
			code.Int(256);
			code.Emit(default(byte));
			code.Mark("end");
			code.Emit(243, 15, 111, 4, 36, 72, 131, 196, 16, 89, 88, 157, 243, 15, 16, 79, 36);
			byte[] array = code.Finish();
			byte[] array2 = new byte[768 + array.Length];
			original2.CopyTo(array2, 0);
			Array.Fill(array2, (byte)144, 22, 24);
			array2[original2.Length] = 233;
			BitConverter.GetBytes(768 - original2.Length - 5).CopyTo(array2, original2.Length + 1);
			array.CopyTo(array2, 768);
			Code code2 = new Code(array2.Length);
			code2.JumpAlways("normalExit");
			(int, int, int)[] array3 = new(int, int, int)[2]
			{
				(491, 592, 608),
				(500, 596, 616)
			};
			for (int j = 0; j < array3.Length; j = unchecked(j + 1))
			{
				(int, int, int) tuple = array3[j];
				int enabled = tuple.Item1;
				int item = tuple.Item2;
				int item2 = tuple.Item3;
				int[] array4 = (from i in Enumerable.Range(0, original2.Length - 6)
					where original2[i] == 198 && original2[i + 1] == 5 && original2[i + 6] == 0 && i + 7 + BitConverter.ToInt32(original2, i + 2) == enabled
					select i).ToArray();
				if (array4.Length != 1)
				{
					throw new InvalidOperationException("Speed/brake diagnostic instruction boundary is unavailable");
				}
				int[] array5 = (from i in Enumerable.Range(0, original2.Length - 8)
					where original2[i] == 128 && original2[i + 1] == 61 && original2[i + 6] == 1 && original2[i + 7] == 117 && i + 7 + BitConverter.ToInt32(original2, i + 2) == enabled
					select i).ToArray();
				if (array5.Length != 1)
				{
					throw new InvalidOperationException("Speed/brake control boundary is unavailable");
				}
				array2[array5[0] + 6] = 0;
				array2[array5[0] + 7] = 116;
				int num = array4[0];
				int length = code2.Length;
				code2.Emit(156);
				if (diagnostics)
				{
					code2.Rip(item, new byte[3] { 240, 255, 5 }, Array.Empty<byte>());
					code2.Rip(item2, new byte[3] { 72, 137, 61 }, Array.Empty<byte>());
				}
				code2.Rip(enabled, new byte[2] { 254, 13 }, Array.Empty<byte>());
				code2.Emit(157);
				code2.JumpTo(num + 7);
				array2[num] = 233;
				BitConverter.GetBytes(length - num - 5).CopyTo(array2, num + 1);
				int num2 = num + 5;
				byte b;
				array2[num + 6] = (b = 144);
				array2[num2] = b;
			}
			code2.Mark("normalExit");
			return array2.Concat(code2.Finish()).ToArray();
		}
	}
}
