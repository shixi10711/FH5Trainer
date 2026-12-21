using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using MA_FH5Trainer.Resources;
using Memory;

namespace MA_FH5Trainer.Cheats.ForzaHorizon5;

public class CameraCheats : CheatsUtilities, ICheatsBase, IRevertBase
{
	private nuint _cameraAddress;

	public nuint CameraDetourAddress;

	public nuint ChaseAddress;

	public nuint ChaseFarAddress;

	public nuint DriverAddress;

	public nuint HoodAddress;

	public nuint BumperAddress;

	public bool WereLimitersScanned;

	public async Task CheatLimiters()
	{
		WereLimitersScanned = false;
		ChaseAddress = 0u;
		ChaseFarAddress = 0u;
		DriverAddress = 0u;
		HoodAddress = 0u;
		BumperAddress = 0u;
		ProcessModule mainModule = MA_FH5Trainer.Resources.Memory.GetInstance().MProc.Process.MainModule;
		if (mainModule == null)
		{
			return;
		}
		int successCount = 0;
		nint baseAddress = mainModule.BaseAddress;
		checked
		{
			nint num = baseAddress + mainModule.ModuleMemorySize;
			IEnumerable<nuint> enumerable = await MA_FH5Trainer.Resources.Memory.GetInstance().AoBScan(baseAddress, num, "90 40 CD CC 8C 40 1F 85 2B 3F 00 00 00 40", writable: true);
			nuint[] array = (enumerable as nuint[]) ?? enumerable.ToArray();
			if (array.Length != 2)
			{
				CheatsUtilities.ShowError("Chase Camera Limiters", "90 40 CD CC 8C 40 1F 85 2B 3F 00 00 00 40");
			}
			else
			{
				ChaseAddress = array.FirstOrDefault() - 10;
				ChaseFarAddress = array.LastOrDefault() - 10;
				int num2 = successCount + 1;
				successCount = num2;
				long newScanStart = (long)(ChaseAddress - 4096);
				long newScanEnd = (long)(ChaseAddress + 4096);
				IEnumerable<nuint> enumerable2 = await MA_FH5Trainer.Resources.Memory.GetInstance().AoBScan(newScanStart, newScanEnd, "CD CC 4C 3E 00 50 43 47 00 00 34 42 00 00 20", writable: true);
				nuint[] array2 = (enumerable2 as nuint[]) ?? enumerable2.ToArray();
				if (array2.Length != 2)
				{
					CheatsUtilities.ShowError("Bumper/Hood Camera Limiters", "CD CC 4C 3E 00 50 43 47 00 00 34 42 00 00 20");
				}
				else
				{
					HoodAddress = array2.FirstOrDefault() - 36;
					DriverAddress = array2.LastOrDefault() - 36;
					num2 = successCount + 1;
					successCount = num2;
					IEnumerable<nuint> enumerable3 = await MA_FH5Trainer.Resources.Memory.GetInstance().AoBScan(newScanStart, newScanEnd, "00 CD CC 4C 3E ? ? ? 47 00 ? 54", writable: true);
					nuint[] array3 = (enumerable3 as nuint[]) ?? enumerable3.ToArray();
					if (array3.Length == 0)
					{
						CheatsUtilities.ShowError("Bumper Camera Limiter", "00 CD CC 4C 3E ? ? ? 47 00 ? 54");
					}
					else
					{
						BumperAddress = array3.FirstOrDefault() - 35;
						num2 = successCount + 1;
						successCount = num2;
					}
				}
			}
			WereLimitersScanned = successCount == 3;
		}
	}

	public async Task CheatCamera()
	{
		_cameraAddress = 0u;
		CameraDetourAddress = 0u;
		_cameraAddress = await CheatsUtilities.SmartAobScan("0F 10 ? B0 ? 0F 28 ? ? ? F3 0F");
		if (_cameraAddress != 0)
		{
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress <= 3)
			{
				await MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().DisableCrcChecks();
			}
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress > 3)
			{
				byte[] newBytes = new byte[84]
				{
					15, 16, 1, 176, 1, 128, 61, 77, 0, 0,
					0, 1, 117, 22, 129, 121, 38, 236, 65, 0,
					0, 117, 2, 235, 42, 129, 121, 38, 22, 67,
					0, 0, 117, 2, 235, 31, 128, 61, 51, 0,
					0, 0, 1, 117, 39, 129, 121, 38, 150, 66,
					103, 123, 117, 2, 235, 21, 129, 121, 38, 84,
					68, 77, 161, 117, 19, 235, 10, 243, 15, 16,
					5, 15, 0, 0, 0, 235, 7, 15, 16, 5,
					11, 0, 0, 0
				};
				CameraDetourAddress = MA_FH5Trainer.Resources.Memory.GetInstance().CreateDetour(_cameraAddress, newBytes, 5);
			}
		}
		else
		{
			CheatsUtilities.ShowError("Fov and Camera Offset", "0F 10 ? B0 ? 0F 28 ? ? ? F3 0F");
		}
	}

	public void Cleanup()
	{
		Mem instance = MA_FH5Trainer.Resources.Memory.GetInstance();
		if (_cameraAddress != 0)
		{
			instance.WriteArrayMemory(_cameraAddress, new byte[5] { 15, 16, 1, 176, 1 });
			CheatsUtilities.Free(CameraDetourAddress);
		}
	}

	public void Reset()
	{
		WereLimitersScanned = false;
		foreach (FieldInfo item in from f in typeof(CameraCheats).GetFields()
			where f.FieldType == typeof(nuint)
			select f)
		{
			item.SetValue(this, UIntPtr.Zero);
		}
	}

	public void Revert()
	{
		Mem instance = MA_FH5Trainer.Resources.Memory.GetInstance();
		if (_cameraAddress != 0)
		{
			instance.WriteArrayMemory(_cameraAddress, new byte[5] { 15, 16, 1, 176, 1 });
		}
	}

	public void Continue()
	{
		Mem instance = MA_FH5Trainer.Resources.Memory.GetInstance();
		if (_cameraAddress != 0)
		{
			instance.WriteArrayMemory(_cameraAddress, CheatsUtilities.CalculateDetour(_cameraAddress, CameraDetourAddress, 5));
		}
	}
}
