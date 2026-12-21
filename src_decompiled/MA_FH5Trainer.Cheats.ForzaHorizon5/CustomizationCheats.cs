using System;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using MA_FH5Trainer.Resources;
using Memory;

namespace MA_FH5Trainer.Cheats.ForzaHorizon5;

public class CustomizationCheats : CheatsUtilities, ICheatsBase, IRevertBase
{
	private nuint _paintAddress;

	public nuint PaintDetourAddress;

	private nuint _headlightColourAddress;

	public nuint HeadlightColourDetourAddress;

	private nuint _cleanlinessAddress;

	public nuint CleanlinessDetourAddress;

	private nuint _backfireTimeAddress;

	public nuint BackfireTimeDetourAddress;

	public async Task CheatGlowingPaint()
	{
		_paintAddress = 0u;
		PaintDetourAddress = 0u;
		_paintAddress = await CheatsUtilities.SmartAobScan("0F 11 ? C6 ? ? ? 49");
		if (_paintAddress != 0)
		{
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress <= 3)
			{
				await MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().DisableCrcChecks();
			}
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress > 3)
			{
				byte[] newBytes = new byte[49]
				{
					128, 61, 47, 0, 0, 0, 1, 117, 33, 72,
					131, 236, 16, 243, 15, 127, 4, 36, 243, 15,
					16, 5, 29, 0, 0, 0, 15, 198, 192, 0,
					15, 89, 200, 243, 15, 111, 4, 36, 72, 131,
					196, 16, 15, 17, 10, 198, 66, 240, 1
				};
				PaintDetourAddress = MA_FH5Trainer.Resources.Memory.GetInstance().CreateDetour(_paintAddress, newBytes, 7);
			}
		}
		else
		{
			CheatsUtilities.ShowError("Glowing paint", "0F 11 ? C6 ? ? ? 49");
		}
	}

	public async Task CheatHeadlightColour()
	{
		_headlightColourAddress = 0u;
		HeadlightColourDetourAddress = 0u;
		_headlightColourAddress = await CheatsUtilities.SmartAobScan("0F 10 ? ? F3 44 ? ? ? ? ? ? ? 83 7B 48");
		if (_headlightColourAddress != 0)
		{
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress <= 3)
			{
				await MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().DisableCrcChecks();
			}
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress > 3)
			{
				byte[] newBytes = new byte[29]
				{
					15, 16, 123, 80, 128, 61, 23, 0, 0, 0,
					1, 117, 7, 15, 16, 61, 15, 0, 0, 0,
					243, 68, 15, 16, 131, 132, 0, 0, 0
				};
				HeadlightColourDetourAddress = MA_FH5Trainer.Resources.Memory.GetInstance().CreateDetour(_headlightColourAddress, newBytes, 13);
			}
		}
		else
		{
			CheatsUtilities.ShowError("Headlight colour", "0F 10 ? ? F3 44 ? ? ? ? ? ? ? 83 7B 48");
		}
	}

	public async Task CheatCleanliness()
	{
		_cleanlinessAddress = 0u;
		CleanlinessDetourAddress = 0u;
		_cleanlinessAddress = await CheatsUtilities.SmartAobScan("F3 0F ? ? ? ? ? ? F3 0F ? ? ? ? B9 ? ? ? ? E8");
		if (_cleanlinessAddress != 0)
		{
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress <= 3)
			{
				await MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().DisableCrcChecks();
			}
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress > 3)
			{
				byte[] newBytes = new byte[50]
				{
					128, 61, 48, 0, 0, 0, 1, 117, 12, 139,
					13, 41, 0, 0, 0, 137, 136, 4, 138, 0,
					0, 128, 61, 32, 0, 0, 0, 1, 117, 12,
					139, 13, 25, 0, 0, 0, 137, 136, 8, 138,
					0, 0, 243, 15, 16, 136, 12, 138, 0, 0
				};
				CleanlinessDetourAddress = MA_FH5Trainer.Resources.Memory.GetInstance().CreateDetour(_cleanlinessAddress, newBytes, 8);
			}
		}
		else
		{
			CheatsUtilities.ShowError("Cleanliness", "F3 0F ? ? ? ? ? ? F3 0F ? ? ? ? B9 ? ? ? ? E8");
		}
	}

	public async Task CheatBackfireTime()
	{
		_backfireTimeAddress = 0u;
		BackfireTimeDetourAddress = 0u;
		_backfireTimeAddress = await CheatsUtilities.SmartAobScan("F3 0F ? ? ? ? ? ? E8 ? ? ? ? 0F 28 ? F3 0F ? ? ? ? ? ? 48 8B");
		if (_backfireTimeAddress != 0)
		{
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress <= 3)
			{
				await MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().DisableCrcChecks();
			}
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress > 3)
			{
				byte[] newBytes = new byte[33]
				{
					243, 15, 16, 129, 124, 58, 0, 0, 128, 61,
					23, 0, 0, 0, 1, 117, 16, 243, 15, 16,
					5, 14, 0, 0, 0, 243, 15, 16, 13, 10,
					0, 0, 0
				};
				BackfireTimeDetourAddress = MA_FH5Trainer.Resources.Memory.GetInstance().CreateDetour(_backfireTimeAddress, newBytes, 8);
			}
		}
		else
		{
			CheatsUtilities.ShowError("Backfire Time", "F3 0F ? ? ? ? ? ? E8 ? ? ? ? 0F 28 ? F3 0F ? ? ? ? ? ? 48 8B");
		}
	}

	public void Cleanup()
	{
		Mem instance = MA_FH5Trainer.Resources.Memory.GetInstance();
		if (_paintAddress != 0)
		{
			instance.WriteArrayMemory(_paintAddress, new byte[7] { 15, 17, 10, 198, 66, 240, 1 });
			CheatsUtilities.Free(PaintDetourAddress);
		}
		if (_headlightColourAddress != 0)
		{
			instance.WriteArrayMemory(_headlightColourAddress, new byte[13]
			{
				15, 16, 123, 80, 243, 68, 15, 16, 131, 132,
				0, 0, 0
			});
			CheatsUtilities.Free(HeadlightColourDetourAddress);
		}
		if (_cleanlinessAddress != 0)
		{
			instance.WriteArrayMemory(_cleanlinessAddress, new byte[8] { 243, 15, 16, 136, 12, 138, 0, 0 });
			CheatsUtilities.Free(CleanlinessDetourAddress);
		}
		if (_backfireTimeAddress != 0)
		{
			instance.WriteArrayMemory(_backfireTimeAddress, new byte[8] { 243, 15, 16, 129, 124, 58, 0, 0 });
			CheatsUtilities.Free(BackfireTimeDetourAddress);
		}
	}

	public void Reset()
	{
		foreach (FieldInfo item in from f in typeof(CustomizationCheats).GetFields()
			where f.FieldType == typeof(nuint)
			select f)
		{
			item.SetValue(this, UIntPtr.Zero);
		}
	}

	public void Revert()
	{
		Mem instance = MA_FH5Trainer.Resources.Memory.GetInstance();
		if (_paintAddress != 0)
		{
			instance.WriteArrayMemory(_paintAddress, new byte[7] { 15, 17, 10, 198, 66, 240, 1 });
		}
		if (_headlightColourAddress != 0)
		{
			instance.WriteArrayMemory(_headlightColourAddress, new byte[13]
			{
				15, 16, 123, 80, 243, 68, 15, 16, 131, 132,
				0, 0, 0
			});
		}
		if (_cleanlinessAddress != 0)
		{
			instance.WriteArrayMemory(_cleanlinessAddress, new byte[8] { 243, 15, 16, 136, 12, 138, 0, 0 });
		}
		if (_backfireTimeAddress != 0)
		{
			instance.WriteArrayMemory(_backfireTimeAddress, new byte[8] { 243, 15, 16, 129, 124, 58, 0, 0 });
		}
	}

	public void Continue()
	{
		Mem instance = MA_FH5Trainer.Resources.Memory.GetInstance();
		if (_paintAddress != 0)
		{
			instance.WriteArrayMemory(_paintAddress, CheatsUtilities.CalculateDetour(_paintAddress, PaintDetourAddress, 7));
		}
		if (_headlightColourAddress != 0)
		{
			instance.WriteArrayMemory(_headlightColourAddress, CheatsUtilities.CalculateDetour(_headlightColourAddress, HeadlightColourDetourAddress, 13));
		}
		if (_cleanlinessAddress != 0)
		{
			instance.WriteArrayMemory(_cleanlinessAddress, CheatsUtilities.CalculateDetour(_cleanlinessAddress, CleanlinessDetourAddress, 8));
		}
		if (_backfireTimeAddress != 0)
		{
			instance.WriteArrayMemory(_backfireTimeAddress, CheatsUtilities.CalculateDetour(_backfireTimeAddress, BackfireTimeDetourAddress, 8));
		}
	}
}
