using System;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using MA_FH5Trainer.Resources;
using Memory;

namespace MA_FH5Trainer.Cheats.ForzaHorizon5;

public class PhotomodeCheats : CheatsUtilities, ICheatsBase, IRevertBase
{
	private nuint _noClipAddress;

	public nuint NoClipDetourAddress;

	private nuint _noHeightLimitAddress;

	public nuint NoHeightLimitDetourAddress;

	private nuint _increasedZoomAddress;

	public nuint IncreasedZoomDetourAddress;

	public nuint MainModifiersAddress;

	public nuint SpeedAddress;

	public bool WasModifiersScanSuccessful;

	public async Task CheatNoClip()
	{
		_noClipAddress = 0u;
		NoClipDetourAddress = 0u;
		_noClipAddress = await CheatsUtilities.SmartAobScan("48 89 ? ? 48 C7 45 B0 ? ? ? ? 48 8B ? ? ? ? ? 48 85");
		checked
		{
			if (_noClipAddress != 0)
			{
				_noClipAddress -= 93u;
				if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress <= 3)
				{
					await MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().DisableCrcChecks();
				}
				if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress > 3)
				{
					byte[] newBytes = new byte[20]
					{
						128, 61, 18, 0, 0, 0, 1, 117, 6, 49,
						192, 137, 68, 36, 80, 15, 17, 68, 36, 84
					};
					NoClipDetourAddress = MA_FH5Trainer.Resources.Memory.GetInstance().CreateDetour(_noClipAddress, newBytes, 5);
				}
			}
			else
			{
				CheatsUtilities.ShowError("Photo mode no clip", "48 89 ? ? 48 C7 45 B0 ? ? ? ? 48 8B ? ? ? ? ? 48 85");
			}
		}
	}

	public async Task CheatNoHeightLimits()
	{
		_noHeightLimitAddress = 0u;
		NoHeightLimitDetourAddress = 0u;
		_noHeightLimitAddress = await CheatsUtilities.SmartAobScan("F2 0F ? ? ? ? ? ? 66 0F ? ? 0F 2F");
		if (_noHeightLimitAddress != 0)
		{
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress <= 3)
			{
				await MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().DisableCrcChecks();
			}
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress > 3)
			{
				byte[] newBytes = new byte[31]
				{
					128, 61, 29, 0, 0, 0, 1, 117, 14, 104,
					165, 212, 104, 83, 243, 15, 16, 20, 36, 72,
					131, 196, 8, 242, 15, 16, 158, 192, 5, 0,
					0
				};
				NoHeightLimitDetourAddress = MA_FH5Trainer.Resources.Memory.GetInstance().CreateDetour(_noHeightLimitAddress, newBytes, 8);
			}
		}
		else
		{
			CheatsUtilities.ShowError("Photo mode no height limits", "F2 0F ? ? ? ? ? ? 66 0F ? ? 0F 2F");
		}
	}

	public async Task CheatIncreasedZoom()
	{
		_increasedZoomAddress = 0u;
		IncreasedZoomDetourAddress = 0u;
		_increasedZoomAddress = await CheatsUtilities.SmartAobScan("FF 90 ? ? ? ? F3 0F ? ? ? ? ? ? F3 0F ? ? ? ? ? ? 0F 28 ? F3 0F ? ? F3 0F ? ? F3 0F ? ? ? F3 0F ? ? ? ? F3 0F");
		if (_increasedZoomAddress != 0)
		{
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress <= 3)
			{
				await MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().DisableCrcChecks();
			}
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress > 3)
			{
				byte[] newBytes = new byte[28]
				{
					128, 61, 26, 0, 0, 0, 1, 117, 13, 106,
					0, 243, 15, 16, 4, 36, 72, 131, 196, 8,
					235, 6, 255, 144, 120, 3, 0, 0
				};
				IncreasedZoomDetourAddress = MA_FH5Trainer.Resources.Memory.GetInstance().CreateDetour(_increasedZoomAddress, newBytes, 6);
			}
		}
		else
		{
			CheatsUtilities.ShowError("Photo mode increased zoom", "FF 90 ? ? ? ? F3 0F ? ? ? ? ? ? F3 0F ? ? ? ? ? ? 0F 28 ? F3 0F ? ? F3 0F ? ? F3 0F ? ? ? F3 0F ? ? ? ? F3 0F");
		}
	}

	public async Task CheatModifiers()
	{
		MainModifiersAddress = 0u;
		SpeedAddress = 0u;
		int successCount = 0;
		MainModifiersAddress = await CheatsUtilities.SmartAobScan("3B 1D ? ? ? ? 0F 4E");
		checked
		{
			if (MainModifiersAddress == 0)
			{
				CheatsUtilities.ShowError("Photo mode main modifiers", "3B 1D ? ? ? ? 0F 4E");
			}
			else
			{
				int num = MA_FH5Trainer.Resources.Memory.GetInstance().ReadMemory<int>(MainModifiersAddress + 2);
				MainModifiersAddress = (nuint)((nint)MainModifiersAddress + num + 6);
				int num2 = successCount + 1;
				successCount = num2;
				SpeedAddress = await CheatsUtilities.SmartAobScan("F3 0F ? ? ? ? ? ? F3 0F ? ? ? ? ? ? 48 8B ? ? ? ? ? ? 0F 10 ? ? ? ? ? 0F 28");
				if (SpeedAddress == 0)
				{
					CheatsUtilities.ShowError("Photo mode speed modifiers", "F3 0F ? ? ? ? ? ? F3 0F ? ? ? ? ? ? 48 8B ? ? ? ? ? ? 0F 10 ? ? ? ? ? 0F 28");
				}
				else
				{
					int num3 = MA_FH5Trainer.Resources.Memory.GetInstance().ReadMemory<int>(SpeedAddress + 4);
					SpeedAddress = (nuint)((nint)SpeedAddress + num3 + 8);
					num2 = successCount + 1;
					successCount = num2;
				}
			}
			WasModifiersScanSuccessful = successCount == 2;
		}
	}

	public void Cleanup()
	{
		Mem instance = MA_FH5Trainer.Resources.Memory.GetInstance();
		if (_noClipAddress != 0)
		{
			instance.WriteArrayMemory(_noClipAddress, new byte[5] { 15, 17, 68, 36, 84 });
			CheatsUtilities.Free(NoClipDetourAddress);
		}
		if (_noHeightLimitAddress != 0)
		{
			instance.WriteArrayMemory(_noHeightLimitAddress, new byte[8] { 242, 15, 16, 158, 192, 5, 0, 0 });
			CheatsUtilities.Free(NoHeightLimitDetourAddress);
		}
		if (_increasedZoomAddress != 0)
		{
			instance.WriteArrayMemory(_increasedZoomAddress, new byte[6] { 255, 144, 120, 3, 0, 0 });
			CheatsUtilities.Free(IncreasedZoomDetourAddress);
		}
	}

	public void Reset()
	{
		WasModifiersScanSuccessful = false;
		foreach (FieldInfo item in from f in typeof(PhotomodeCheats).GetFields()
			where f.FieldType == typeof(nuint)
			select f)
		{
			item.SetValue(this, UIntPtr.Zero);
		}
	}

	public void Revert()
	{
		Mem instance = MA_FH5Trainer.Resources.Memory.GetInstance();
		if (_noClipAddress != 0)
		{
			instance.WriteArrayMemory(_noClipAddress, new byte[5] { 15, 17, 68, 36, 84 });
		}
		if (_noHeightLimitAddress != 0)
		{
			instance.WriteArrayMemory(_noHeightLimitAddress, new byte[8] { 242, 15, 16, 158, 192, 5, 0, 0 });
		}
		if (_increasedZoomAddress != 0)
		{
			instance.WriteArrayMemory(_increasedZoomAddress, new byte[6] { 255, 144, 120, 3, 0, 0 });
		}
	}

	public void Continue()
	{
		Mem instance = MA_FH5Trainer.Resources.Memory.GetInstance();
		if (_noClipAddress != 0)
		{
			instance.WriteArrayMemory(_noClipAddress, CheatsUtilities.CalculateDetour(_noClipAddress, NoClipDetourAddress, 5));
		}
		if (_noHeightLimitAddress != 0)
		{
			instance.WriteArrayMemory(_noHeightLimitAddress, CheatsUtilities.CalculateDetour(_noHeightLimitAddress, NoHeightLimitDetourAddress, 8));
		}
		if (_increasedZoomAddress != 0)
		{
			instance.WriteArrayMemory(_increasedZoomAddress, CheatsUtilities.CalculateDetour(_increasedZoomAddress, IncreasedZoomDetourAddress, 6));
		}
	}
}
