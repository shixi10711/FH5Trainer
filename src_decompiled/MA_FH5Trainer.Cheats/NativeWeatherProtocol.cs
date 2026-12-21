using System;
using System.Linq;

namespace MA_FH5Trainer.Cheats;

public sealed class NativeWeatherProtocol
{
	private readonly Func<ulong, int, byte[]> _read;

	private readonly Func<ulong, byte[], bool> _write;

	private readonly ulong _image;

	private readonly ulong _address;

	public bool Supported { get; }

	public ulong Address => _address;

	public NativeWeatherProtocol(Func<ulong, int, byte[]> read, Func<ulong, byte[], bool> write, ulong image)
	{
		_read = read;
		_write = write;
		_image = image;
		byte[] array = read(image, 4096);
		if (array.Length >= 512 && array[0] == 77 && array[1] == 90)
		{
			int num = BitConverter.ToInt32(array, 60);
			if (checked(num >= 64 && num <= array.Length - 84 && BitConverter.ToUInt32(array, num) == 17744 && BitConverter.ToUInt32(array, num + 8) == 1770649234 && BitConverter.ToUInt32(array, num + 80) == 180391936 && read(image + 32768976, 6).SequenceEqual(Convert.FromHexString("F30F104110C3"))))
			{
				Supported = true;
				_address = Resolve();
			}
		}
	}

	private ulong U64(ulong address)
	{
		if (address < 65536 || address > 140737488289792L)
		{
			return 0uL;
		}
		byte[] array = _read(address, 8);
		if (array.Length != 8)
		{
			return 0uL;
		}
		return BitConverter.ToUInt64(array);
	}

	private ulong Resolve()
	{
		checked
		{
			ulong num = U64(_image + 171313768);
			uint[] array = new uint[3] { 352u, 296u, 88u };
			foreach (uint num2 in array)
			{
				if (num < 65536 || num > 140737488289792L)
				{
					return 0uL;
				}
				num = U64(num + num2);
			}
			if (num < 65536 || num >= 140737488289792L || U64(num) != _image + 111270176)
			{
				return 0uL;
			}
			return num;
		}
	}

	public WeatherReading? Read()
	{
		if (!Supported || _address == 0L || Resolve() != _address)
		{
			return null;
		}
		byte[] data = _read(_address, 632);
		if (data.Length != 632)
		{
			return null;
		}
		int num = BitConverter.ToInt32(data, 628);
		float[] array = new int[5] { 72, 16, 44, 204, 220 }.Select((int offset) => BitConverter.ToSingle(data, offset)).ToArray();
		if (num < 0 || num > 4 || array.Any((float v) => !float.IsFinite(v) || v < 0f || v > 1f))
		{
			return null;
		}
		return new WeatherReading(_address, num, array[0], array[1], array[2], array[3], array[4]);
	}

	public byte[]? Capture()
	{
		if (!(Read() == null))
		{
			return ReadInput();
		}
		return null;
	}

	private byte[]? ReadInput()
	{
		byte[] array = _read(checked(_address + 236), 100);
		if (array.Length != 100)
		{
			return null;
		}
		return array;
	}

	public bool ApplyPreset(int kind, float strength)
	{
		if (WeatherPresets.Valid(kind, strength) && !(Read() == null))
		{
			byte[] array = ReadInput();
			if (array != null)
			{
				return _write(checked(_address + 236), WeatherPresets.Build(array, kind, strength));
			}
		}
		return false;
	}

	public bool Restore(byte[] original)
	{
		if (original.Length == 100 && Read() != null)
		{
			byte[] array = ReadInput();
			if (array != null)
			{
				return _write(checked(_address + 236), WeatherPresets.Restore(array, original));
			}
		}
		return false;
	}
}
