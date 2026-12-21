using System;

namespace MA_FH5Trainer.Cheats;

public static class WeatherPresets
{
	public static readonly string[] Names = new string[6] { "晴天", "下雨", "雷雨", "下雪", "沙尘暴", "多云" };

	private static readonly int[] Flags = new int[15]
	{
		236, 244, 252, 260, 270, 276, 292, 300, 308, 324,
		325, 326, 327, 328, 329
	};

	private static readonly int[] Values = new int[8] { 256, 264, 272, 280, 284, 296, 304, 312 };

	public static bool Valid(int kind, float strength)
	{
		if (Enum.IsDefined(typeof(WeatherKind), kind) && float.IsFinite(strength) && strength >= 0f)
		{
			return strength <= 1f;
		}
		return false;
	}

	public static int PrecipitationType(int kind)
	{
		switch (kind)
		{
		case 1:
		case 2:
			return 1;
		case 3:
			return 2;
		case 4:
			return 3;
		default:
			return 0;
		}
	}

	public static byte[] Build(byte[] current, int kind, float strength)
	{
		if (current.Length != 100 || !Valid(kind, strength))
		{
			throw new ArgumentException("无效的天气类型或强度");
		}
		byte[] result = (byte[])current.Clone();
		int[] flags = Flags;
		foreach (int num in flags)
		{
			result[checked(num - 236)] = 0;
		}
		float value2 = kind switch
		{
			0 => 0f, 
			1 => 0.9f, 
			3 => 0.9f, 
			_ => 1f, 
		};
		float value3 = kind switch
		{
			0 => 0.1f, 
			1 => 0.35f, 
			2 => 0.9f, 
			3 => 0.6f, 
			4 => 0.95f, 
			_ => 0.3f, 
		};
		bool flag2 = ((kind == 2 || kind == 4) ? true : false);
		float value4 = (flag2 ? 1f : 0f);
		Set(252, 256, value2);
		Set(260, 264, (kind == 2) ? 1 : 0);
		flag2 = (uint)(kind - 1) <= 1u;
		Set(270, 272, flag2 ? 0.65f : 0f);
		flag2 = (uint)(kind - 1) <= 3u;
		Set(276, 280, flag2 ? 1 : 0);
		BitConverter.GetBytes(PrecipitationType(kind)).CopyTo(result, 48);
		Set(292, 296, value3);
		Set(300, 304, value4);
		Set(308, 312, value4);
		return result;
		void Set(int flag, int offset, float value)
		{
			checked
			{
				result[flag - 236] = 1;
				BitConverter.GetBytes(value * strength).CopyTo(result, offset - 236);
			}
		}
	}

	public static byte[] Restore(byte[] current, byte[] original)
	{
		if (current.Length != 100 || original.Length != 100)
		{
			throw new ArgumentException("天气快照不完整");
		}
		byte[] array = (byte[])current.Clone();
		int[] flags = Flags;
		checked
		{
			foreach (int num in flags)
			{
				array[num - 236] = original[num - 236];
			}
			flags = Values;
			foreach (int num2 in flags)
			{
				Array.Copy(original, num2 - 236, array, num2 - 236, 4);
			}
			return array;
		}
	}
}
