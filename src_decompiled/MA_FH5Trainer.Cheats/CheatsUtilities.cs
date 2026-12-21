using System;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows;
using MA_FH5Trainer.Models;
using MA_FH5Trainer.Resources;
using Memory;
using SocksAuth;

namespace MA_FH5Trainer.Cheats;

public class CheatsUtilities
{
	protected static async Task<nuint> SmartAobScan(string search, nuint? start = null, nuint? end = null)
	{
		long num = MA_FH5Trainer.Resources.Memory.GetInstance().MProc.Process.MainModule.BaseAddress;
		checked
		{
			long end2 = num + MA_FH5Trainer.Resources.Memory.GetInstance().MProc.Process.MainModule.ModuleMemorySize;
			if (start.HasValue)
			{
				num = (long)start.Value;
			}
			if (end.HasValue)
			{
				end2 = (long)end.Value;
			}
			return (await MA_FH5Trainer.Resources.Memory.GetInstance().AoBScan(num, end2, search, writable: false, executable: true, mapped: false, 1)).FirstOrDefault();
		}
	}

	protected static void ShowError(string feature, string sig)
	{
		MessageBox.Show($"Address for this feature wasn't found!\nPlease try to activate the cheat again or try to restart the game and the tool.\n\nIf this error still occurs, please (Press Ctrl+C) to copy, and make an issue on the GitHub repository or post the copied text in the in our discord server (discord.gg/rHzev9brJ3).\n\nFeature: {feature}\nSignature: {sig}\n\nTool Version: {Assembly.GetExecutingAssembly().GetName().Version}\nGame: {GameVerPlat.GetInstance().Name}\nGame Version: {GameVerPlat.GetInstance().Update}\nPlatform: {GameVerPlat.GetInstance().Platform}", "MA_FH5Trainer - Error", MessageBoxButton.OK, MessageBoxImage.Hand);
	}

	protected static void Free(nuint address)
	{
		if (address != 0)
		{
			Imps.VirtualFreeEx(MA_FH5Trainer.Resources.Memory.GetInstance().MProc.Handle, address, 0u, 32768u);
		}
	}

	protected static byte[] CalculateDetour(nuint address, nuint target, int replaceCount)
	{
		byte[] array = new byte[replaceCount];
		array[0] = 233;
		checked
		{
			BitConverter.GetBytes((int)((long)target - (long)address - 5)).CopyTo(array, 1);
			for (int i = 5; i < array.Length; i++)
			{
				array[i] = 144;
			}
			return array;
		}
	}
}
