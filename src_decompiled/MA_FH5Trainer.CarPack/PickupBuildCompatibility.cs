using System.Linq;

namespace MA_FH5Trainer.CarPack;

internal static class PickupBuildCompatibility
{
	public static bool NumericAlias(string value)
	{
		int length = value.Length;
		if (length >= 10 && length <= 20)
		{
			return value.All((char c) => c >= '0' && c <= '9');
		}
		return false;
	}

	public static bool Accept(string alias, uint typeRva, uint imageSize, bool ownMainImage, uint expectedTypeRva)
	{
		checked
		{
			if (ownMainImage && NumericAlias(alias) && typeRva == expectedTypeRva && imageSize <= 536870912)
			{
				return imageSize > unchecked((ulong)typeRva) + 160uL;
			}
			return false;
		}
	}
}
