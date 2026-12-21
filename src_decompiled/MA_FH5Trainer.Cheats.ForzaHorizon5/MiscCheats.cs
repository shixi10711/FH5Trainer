using System;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using MA_FH5Trainer.Resources;
using Memory;

namespace MA_FH5Trainer.Cheats.ForzaHorizon5;

public class MiscCheats : CheatsUtilities, ICheatsBase, IRevertBase
{
	private nuint _nameAddress;

	public nuint NameDetourAddress;

	private nuint _sellFactorAddress;

	public nuint SellFactorDetourAddress;

	private nuint _prizeScaleAddress;

	public nuint PrizeScaleDetourAddress;

	private nuint _skillScoreMultiplierAddress;

	public nuint SkillScoreMultiplierDetourAddress;

	private nuint _driftScoreMultiplierAddress;

	public nuint DriftScoreMultiplierDetourAddress;

	private nuint _skillTreeWideEditAddress;

	public nuint SkillTreeWideEditDetourAddress;

	private nuint _skillTreePerksCostAddress;

	public nuint SkillTreePerksCostDetourAddress;

	private nuint _missionTimeScaleAddress;

	public nuint MissionTimeScaleDetourAddress;

	private nuint _trailblazerTimeScaleAddress;

	public nuint TrailblazerTimeScaleDetourAddress;

	private nuint _raceTimeScaleAddress;

	public nuint RaceTimeScaleDetourAddress;

	private nuint _speedZoneMultiplierAddress;

	public nuint SpeedZoneMultiplierDetourAddress;

	private nuint _unbreakableSkillScoreAddress;

	public nuint UnbreakableSkillScoreDetourAddress;

	private nuint _removeBuildCapAddress;

	public nuint RemoveBuildCapDetourAddress;

	private nuint _dangerSign1Address;

	public nuint DangerSign1DetourAddress;

	private nuint _dangerSign2Address;

	public nuint DangerSign2DetourAddress;

	private nuint _dangerSign3Address;

	public nuint DangerSign3DetourAddress;

	private nuint _speedTrapMultiplierAddress;

	public nuint SpeedTrapMultiplierDetourAddress;

	private nuint _droneModeMaxHeightMultiAddress;

	public nuint DroneModeMaxHeightMultiDetourAddress;

	public async Task CheatName()
	{
		_nameAddress = 0u;
		NameDetourAddress = 0u;
		_nameAddress = await CheatsUtilities.SmartAobScan("90 48 8B ? ? EB ? 48 8D ? ? 48 89");
		checked
		{
			if (_nameAddress != 0)
			{
				_nameAddress -= 61u;
				if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress <= 3)
				{
					await MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().DisableCrcChecks();
				}
				if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress > 3)
				{
					nuint num = await CheatNamePtr();
					if (num != 0)
					{
						byte[] bytes = BitConverter.GetBytes(num);
						byte[] obj = new byte[80]
						{
							128, 61, 78, 0, 0, 0, 1, 117, 64, 72,
							186, 0, 0, 0, 0, 0, 0, 0, 0, 72,
							139, 18, 72, 139, 146, 240, 0, 0, 0, 72,
							133, 210, 116, 39, 72, 139, 82, 48, 72, 133,
							210, 116, 30, 72, 139, 82, 48, 72, 133, 210,
							116, 21, 72, 139, 82, 8, 72, 133, 210, 116,
							12, 72, 57, 208, 117, 7, 72, 141, 5, 13,
							0, 0, 0, 72, 139, 208, 72, 141, 77, 23
						};
						obj[11] = bytes[0];
						obj[12] = bytes[1];
						obj[13] = bytes[2];
						obj[14] = bytes[3];
						obj[15] = bytes[4];
						obj[16] = bytes[5];
						obj[17] = bytes[6];
						obj[18] = bytes[7];
						byte[] newBytes = obj;
						NameDetourAddress = MA_FH5Trainer.Resources.Memory.GetInstance().CreateDetour(_nameAddress, newBytes, 7);
					}
				}
			}
			else
			{
				CheatsUtilities.ShowError("Name Spoofer", "90 48 8B ? ? EB ? 48 8D ? ? 48 89");
			}
		}
	}

	private static async Task<nuint> CheatNamePtr()
	{
		checked
		{
			nint num = (nint)(await CheatsUtilities.SmartAobScan("E8 ? ? ? ? 4C 8B ? 48 8B ? 41 FF ? ? 48 8B ? 48 85 ? 74 ? 48 8B ? 48 8B ? FF 90"));
			if (num > 0)
			{
				nint num2 = num + 1;
				int num3 = MA_FH5Trainer.Resources.Memory.GetInstance().ReadMemory<int>((nuint)num2);
				num = num + num3 + 5;
				nint num4 = num + 3;
				int num5 = MA_FH5Trainer.Resources.Memory.GetInstance().ReadMemory<int>((nuint)num4);
				return (nuint)(num + num5 + 7);
			}
			CheatsUtilities.ShowError("Name Ptr", "E8 ? ? ? ? 4C 8B ? 48 8B ? 41 FF ? ? 48 8B ? 48 85 ? 74 ? 48 8B ? 48 8B ? FF 90");
			return 0u;
		}
	}

	public async Task CheatPrizeScale()
	{
		_prizeScaleAddress = 0u;
		PrizeScaleDetourAddress = 0u;
		_prizeScaleAddress = await CheatsUtilities.SmartAobScan("F3 0F ? ? ? 33 D2 48 8B ? ? E8 ? ? ? ? 90 48 85 ? 74 ? 8B C5");
		if (_prizeScaleAddress != 0)
		{
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress <= 3)
			{
				await MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().DisableCrcChecks();
			}
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress > 3)
			{
				byte[] newBytes = new byte[22]
				{
					243, 15, 16, 115, 16, 128, 61, 15, 0, 0,
					0, 1, 117, 8, 243, 15, 16, 53, 6, 0,
					0, 0
				};
				PrizeScaleDetourAddress = MA_FH5Trainer.Resources.Memory.GetInstance().CreateDetour(_prizeScaleAddress, newBytes, 5);
			}
		}
		else
		{
			CheatsUtilities.ShowError("Spin prize scale", "F3 0F ? ? ? 33 D2 48 8B ? ? E8 ? ? ? ? 90 48 85 ? 74 ? 8B C5");
		}
	}

	public async Task CheatSellFactor()
	{
		_sellFactorAddress = 0u;
		SellFactorDetourAddress = 0u;
		_sellFactorAddress = await CheatsUtilities.SmartAobScan("44 8B ? ? ? ? ? 33 D2 48 8B ? ? ? ? ? E8 ? ? ? ? 90");
		if (_sellFactorAddress != 0)
		{
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress <= 3)
			{
				await MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().DisableCrcChecks();
			}
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress > 3)
			{
				byte[] newBytes = new byte[23]
				{
					68, 139, 179, 128, 0, 0, 0, 128, 61, 14,
					0, 0, 0, 1, 117, 7, 68, 139, 53, 6,
					0, 0, 0
				};
				SellFactorDetourAddress = MA_FH5Trainer.Resources.Memory.GetInstance().CreateDetour(_sellFactorAddress, newBytes, 7);
			}
		}
		else
		{
			CheatsUtilities.ShowError("Sell factor", "44 8B ? ? ? ? ? 33 D2 48 8B ? ? ? ? ? E8 ? ? ? ? 90");
		}
	}

	public async Task CheatSkillScoreMultiplier()
	{
		_skillScoreMultiplierAddress = 0u;
		SkillScoreMultiplierDetourAddress = 0u;
		_skillScoreMultiplierAddress = await CheatsUtilities.SmartAobScan("8B 78 ? 48 8B ? ? 48 85 ? 74 ? 41 8B");
		if (_skillScoreMultiplierAddress != 0)
		{
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress <= 3)
			{
				await MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().DisableCrcChecks();
			}
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress > 3)
			{
				byte[] newBytes = new byte[23]
				{
					139, 120, 8, 72, 139, 77, 96, 128, 61, 14,
					0, 0, 0, 1, 117, 7, 15, 175, 61, 6,
					0, 0, 0
				};
				SkillScoreMultiplierDetourAddress = MA_FH5Trainer.Resources.Memory.GetInstance().CreateDetour(_skillScoreMultiplierAddress, newBytes, 7);
			}
		}
		else
		{
			CheatsUtilities.ShowError("Skill score multiplier", "8B 78 ? 48 8B ? ? 48 85 ? 74 ? 41 8B");
		}
	}

	public async Task CheatDriftScoreMultiplier()
	{
		_driftScoreMultiplierAddress = 0u;
		DriftScoreMultiplierDetourAddress = 0u;
		_driftScoreMultiplierAddress = checked(await CheatsUtilities.SmartAobScan("E8 ? ? ? ? F3 0F ? ? 0F 28 ? ? ? 0F 28") + 5);
		if (_driftScoreMultiplierAddress > 5)
		{
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress <= 3)
			{
				await MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().DisableCrcChecks();
			}
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress > 3)
			{
				byte[] newBytes = new byte[26]
				{
					128, 61, 24, 0, 0, 0, 1, 117, 8, 243,
					15, 89, 61, 15, 0, 0, 0, 243, 15, 88,
					247, 15, 40, 124, 36, 32
				};
				DriftScoreMultiplierDetourAddress = MA_FH5Trainer.Resources.Memory.GetInstance().CreateDetour(_driftScoreMultiplierAddress, newBytes, 9);
			}
		}
		else
		{
			CheatsUtilities.ShowError("Drift score multiplier", "E8 ? ? ? ? F3 0F ? ? 0F 28 ? ? ? 0F 28");
		}
	}

	public async Task CheatSkillTreeWideEdit()
	{
		_skillTreeWideEditAddress = 0u;
		SkillTreeWideEditDetourAddress = 0u;
		_skillTreeWideEditAddress = checked(await CheatsUtilities.SmartAobScan("40 ? 48 83 EC ? 48 8B ? ? 33 D2 0F 29") + 32);
		if (_skillTreeWideEditAddress > 32)
		{
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress <= 3)
			{
				await MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().DisableCrcChecks();
			}
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress > 3)
			{
				byte[] newBytes = new byte[22]
				{
					243, 15, 16, 115, 64, 128, 61, 15, 0, 0,
					0, 1, 117, 8, 243, 15, 16, 53, 6, 0,
					0, 0
				};
				SkillTreeWideEditDetourAddress = MA_FH5Trainer.Resources.Memory.GetInstance().CreateDetour(_skillTreeWideEditAddress, newBytes, 5);
			}
		}
		else
		{
			CheatsUtilities.ShowError("Skill tree wide edit", "40 ? 48 83 EC ? 48 8B ? ? 33 D2 0F 29");
		}
	}

	public async Task CheatSkillTreePerksCost()
	{
		_skillTreePerksCostAddress = 0u;
		SkillTreePerksCostDetourAddress = 0u;
		_skillTreePerksCostAddress = checked(await CheatsUtilities.SmartAobScan("48 89 5C 24 08 57 48 83 EC 20 48 8B 79 18 33 D2 48 8B 4F 28") + 29);
		if (_skillTreePerksCostAddress > 29)
		{
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress <= 3)
			{
				await MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().DisableCrcChecks();
			}
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress > 3)
			{
				byte[] newBytes = new byte[21]
				{
					49, 210, 139, 95, 32, 128, 61, 14, 0, 0,
					0, 1, 117, 7, 72, 139, 29, 6, 0, 0,
					0
				};
				SkillTreePerksCostDetourAddress = MA_FH5Trainer.Resources.Memory.GetInstance().CreateDetour(_skillTreePerksCostAddress, newBytes, 5);
			}
		}
		else
		{
			CheatsUtilities.ShowError("Skill tree perks cost", "48 89 5C 24 08 57 48 83 EC 20 48 8B 79 18 33 D2 48 8B 4F 28");
		}
	}

	public async Task CheatMissionTimeScale()
	{
		_missionTimeScaleAddress = 0u;
		MissionTimeScaleDetourAddress = 0u;
		_missionTimeScaleAddress = await CheatsUtilities.SmartAobScan("F3 0F ? ? F3 0F ? ? ? ? ? ? 0F 2F ? 0F 87 ? ? ? ? C7 ? ? ? ? ? 00 00 00 00");
		if (_missionTimeScaleAddress != 0)
		{
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress <= 3)
			{
				await MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().DisableCrcChecks();
			}
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress > 3)
			{
				byte[] newBytes = new byte[29]
				{
					128, 61, 27, 0, 0, 0, 1, 117, 8, 243,
					15, 89, 61, 18, 0, 0, 0, 243, 15, 92,
					199, 243, 15, 17, 135, 12, 4, 0, 0
				};
				MissionTimeScaleDetourAddress = MA_FH5Trainer.Resources.Memory.GetInstance().CreateDetour(_missionTimeScaleAddress, newBytes, 12);
			}
		}
		else
		{
			CheatsUtilities.ShowError("Mission time scale", "F3 0F ? ? F3 0F ? ? ? ? ? ? 0F 2F ? 0F 87 ? ? ? ? C7 ? ? ? ? ? 00 00 00 00");
		}
	}

	public async Task CheatSpeedZoneMultiplier()
	{
		_speedZoneMultiplierAddress = 0u;
		SpeedZoneMultiplierDetourAddress = 0u;
		_speedZoneMultiplierAddress = await CheatsUtilities.SmartAobScan("F3 41 ? ? ? ? ? ? ? 0F 28 ? 0F 28 ? ? ? 48 83 C4");
		if (_speedZoneMultiplierAddress != 0)
		{
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress <= 3)
			{
				await MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().DisableCrcChecks();
			}
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress > 3)
			{
				byte[] newBytes = new byte[26]
				{
					128, 61, 24, 0, 0, 0, 1, 117, 8, 243,
					15, 89, 53, 15, 0, 0, 0, 243, 65, 15,
					94, 183, 232, 0, 0, 0
				};
				SpeedZoneMultiplierDetourAddress = MA_FH5Trainer.Resources.Memory.GetInstance().CreateDetour(_speedZoneMultiplierAddress, newBytes, 9);
			}
		}
		else
		{
			CheatsUtilities.ShowError("Speedzone multiplier", "F3 41 ? ? ? ? ? ? ? 0F 28 ? 0F 28 ? ? ? 48 83 C4");
		}
	}

	public async Task CheatTrailblazerTimeScale()
	{
		_trailblazerTimeScaleAddress = 0u;
		TrailblazerTimeScaleDetourAddress = 0u;
		_trailblazerTimeScaleAddress = await CheatsUtilities.SmartAobScan("F3 0F ? ? F3 0F ? ? ? ? ? ? 4C 8D ? ? ? ? ? F3 0F ? ? 33 D2");
		if (_trailblazerTimeScaleAddress != 0)
		{
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress <= 3)
			{
				await MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().DisableCrcChecks();
			}
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress > 3)
			{
				byte[] newBytes = new byte[29]
				{
					128, 61, 27, 0, 0, 0, 1, 117, 8, 243,
					15, 89, 5, 18, 0, 0, 0, 243, 15, 88,
					248, 243, 15, 17, 191, 172, 3, 0, 0
				};
				TrailblazerTimeScaleDetourAddress = MA_FH5Trainer.Resources.Memory.GetInstance().CreateDetour(_trailblazerTimeScaleAddress, newBytes, 12);
			}
		}
		else
		{
			CheatsUtilities.ShowError("Trailblazer time scale", "F3 0F ? ? F3 0F ? ? ? ? ? ? 4C 8D ? ? ? ? ? F3 0F ? ? 33 D2");
		}
	}

	public async Task CheatUnbreakableSkillScore()
	{
		_unbreakableSkillScoreAddress = 0u;
		UnbreakableSkillScoreDetourAddress = 0u;
		_unbreakableSkillScoreAddress = await CheatsUtilities.SmartAobScan("0F B6 ? 40 38 ? ? ? ? ? 74 ? 84 C0");
		if (_unbreakableSkillScoreAddress != 0)
		{
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress <= 3)
			{
				await MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().DisableCrcChecks();
			}
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress > 3)
			{
				byte[] newBytes = new byte[21]
				{
					128, 61, 19, 0, 0, 0, 1, 117, 2, 48,
					192, 15, 182, 240, 64, 56, 175, 116, 2, 0,
					0
				};
				UnbreakableSkillScoreDetourAddress = MA_FH5Trainer.Resources.Memory.GetInstance().CreateDetour(_unbreakableSkillScoreAddress, newBytes, 10);
			}
		}
		else
		{
			CheatsUtilities.ShowError("Unbreakable skill score", "0F B6 ? 40 38 ? ? ? ? ? 74 ? 84 C0");
		}
	}

	public async Task CheatRaceTimeScale()
	{
		_raceTimeScaleAddress = 0u;
		RaceTimeScaleDetourAddress = 0u;
		_raceTimeScaleAddress = checked(await CheatsUtilities.SmartAobScan("40 ? 48 83 EC ? 48 8B ? 48 8B ? 0F 29 ? ? ? 0F 28 ? FF 50 ? 0F 57") + 29);
		if (_raceTimeScaleAddress > 29)
		{
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress <= 3)
			{
				await MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().DisableCrcChecks();
			}
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress > 3)
			{
				byte[] newBytes = new byte[47]
				{
					243, 15, 90, 206, 128, 61, 41, 0, 0, 0,
					1, 117, 30, 72, 131, 236, 16, 243, 15, 127,
					20, 36, 243, 15, 90, 21, 23, 0, 0, 0,
					242, 15, 89, 202, 243, 15, 111, 20, 36, 72,
					131, 196, 16, 242, 15, 88, 200
				};
				RaceTimeScaleDetourAddress = MA_FH5Trainer.Resources.Memory.GetInstance().CreateDetour(_raceTimeScaleAddress, newBytes, 8);
			}
		}
		else
		{
			CheatsUtilities.ShowError("Race Time Scale", "40 ? 48 83 EC ? 48 8B ? 48 8B ? 0F 29 ? ? ? 0F 28 ? FF 50 ? 0F 57");
		}
	}

	public async Task CheatRemoveBuildCap()
	{
		_removeBuildCapAddress = 0u;
		RemoveBuildCapDetourAddress = 0u;
		_removeBuildCapAddress = checked(await CheatsUtilities.SmartAobScan("E8 ? ? ? ? F3 0F ? ? ? 48 8B ? ? ? 48 8B") + 5);
		if (_removeBuildCapAddress > 5)
		{
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress <= 3)
			{
				await MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().DisableCrcChecks();
			}
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress > 3)
			{
				byte[] newBytes = new byte[17]
				{
					128, 61, 15, 0, 0, 0, 1, 117, 3, 15,
					87, 192, 243, 15, 17, 67, 68
				};
				RemoveBuildCapDetourAddress = MA_FH5Trainer.Resources.Memory.GetInstance().CreateDetour(_removeBuildCapAddress, newBytes, 5);
			}
		}
		else
		{
			CheatsUtilities.ShowError("Remove build cap", "E8 ? ? ? ? F3 0F ? ? ? 48 8B ? ? ? 48 8B");
		}
	}

	public async Task CheatDangerSignMultiplier()
	{
		_dangerSign1Address = 0u;
		DangerSign1DetourAddress = 0u;
		_dangerSign2Address = 0u;
		DangerSign2DetourAddress = 0u;
		_dangerSign3Address = 0u;
		DangerSign3DetourAddress = 0u;
		checked
		{
			_dangerSign1Address = await CheatsUtilities.SmartAobScan("0F 51 ? F3 0F ? ? ? ? ? ? 0F 28 ? 48 8B") + 3;
			if (_dangerSign1Address > 3)
			{
				if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress <= 3)
				{
					await MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().DisableCrcChecks();
				}
				if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress <= 3)
				{
					return;
				}
				byte[] newBytes = new byte[50]
				{
					128, 61, 48, 0, 0, 0, 1, 117, 33, 72,
					131, 236, 16, 243, 15, 127, 12, 36, 243, 15,
					16, 13, 30, 0, 0, 0, 15, 198, 201, 0,
					15, 89, 193, 243, 15, 111, 12, 36, 72, 131,
					196, 16, 243, 15, 17, 134, 180, 3, 0, 0
				};
				DangerSign1DetourAddress = MA_FH5Trainer.Resources.Memory.GetInstance().CreateDetour(_dangerSign1Address, newBytes, 8);
				nuint newScanStart = _dangerSign1Address - 4096;
				nuint newScanEnd = _dangerSign1Address + 4096;
				_dangerSign2Address = await CheatsUtilities.SmartAobScan("0F 29 ? ? ? 49 8B ? 49 8B ? 48 8B ? ? ? ? ? 48 85", newScanStart, newScanEnd);
				if (_dangerSign2Address != 0)
				{
					if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress <= 3)
					{
						await MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().DisableCrcChecks();
					}
					if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress <= 3)
					{
						return;
					}
					byte[] newBytes2 = new byte[47]
					{
						128, 61, 45, 0, 0, 0, 1, 117, 33, 72,
						131, 236, 16, 243, 15, 127, 12, 36, 243, 15,
						16, 13, 27, 0, 0, 0, 15, 198, 201, 0,
						15, 89, 193, 243, 15, 111, 12, 36, 72, 131,
						196, 16, 15, 41, 68, 36, 80
					};
					DangerSign2DetourAddress = MA_FH5Trainer.Resources.Memory.GetInstance().CreateDetour(_dangerSign2Address, newBytes2, 5);
					_dangerSign3Address = await CheatsUtilities.SmartAobScan("0F 29 ? ? ? 49 8B ? 48 8B ? ? ? ? ? 48 85", newScanStart, newScanEnd);
					if (_dangerSign3Address != 0)
					{
						if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress <= 3)
						{
							await MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().DisableCrcChecks();
						}
						if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress > 3)
						{
							byte[] newBytes3 = new byte[47]
							{
								128, 61, 45, 0, 0, 0, 1, 117, 33, 72,
								131, 236, 16, 243, 15, 127, 12, 36, 243, 15,
								16, 13, 27, 0, 0, 0, 15, 198, 201, 0,
								15, 89, 193, 243, 15, 111, 12, 36, 72, 131,
								196, 16, 15, 41, 68, 36, 80
							};
							DangerSign3DetourAddress = MA_FH5Trainer.Resources.Memory.GetInstance().CreateDetour(_dangerSign3Address, newBytes3, 5);
						}
					}
					else
					{
						CheatsUtilities.ShowError("Danger Sign Multiplier", "0F 29 ? ? ? 49 8B ? 48 8B ? ? ? ? ? 48 85");
					}
				}
				else
				{
					CheatsUtilities.ShowError("Danger Sign Multiplier", "0F 29 ? ? ? 49 8B ? 49 8B ? 48 8B ? ? ? ? ? 48 85");
				}
			}
			else
			{
				CheatsUtilities.ShowError("Danger Sign Multiplier", "0F 51 ? F3 0F ? ? ? ? ? ? 0F 28 ? 48 8B");
			}
		}
	}

	public async Task CheatSpeedTrapMultiplier()
	{
		_speedTrapMultiplierAddress = 0u;
		SpeedTrapMultiplierDetourAddress = 0u;
		_speedTrapMultiplierAddress = await CheatsUtilities.SmartAobScan("0F 29 ? ? ? 48 8B ? 48 8B ? ? ? ? ? 48 85 ? 74");
		if (_speedTrapMultiplierAddress != 0)
		{
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress <= 3)
			{
				await MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().DisableCrcChecks();
			}
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress > 3)
			{
				byte[] newBytes = new byte[47]
				{
					128, 61, 45, 0, 0, 0, 1, 117, 33, 72,
					131, 236, 16, 243, 15, 127, 12, 36, 243, 15,
					16, 13, 27, 0, 0, 0, 15, 198, 201, 0,
					15, 89, 193, 243, 15, 111, 12, 36, 72, 131,
					196, 16, 15, 41, 68, 36, 48
				};
				SpeedTrapMultiplierDetourAddress = MA_FH5Trainer.Resources.Memory.GetInstance().CreateDetour(_speedTrapMultiplierAddress, newBytes, 5);
			}
		}
		else
		{
			CheatsUtilities.ShowError("Speed Trap Multiplier", "0F 29 ? ? ? 48 8B ? 48 8B ? ? ? ? ? 48 85 ? 74");
		}
	}

	public async Task CheatDroneModeMaxHeightMulti()
	{
		_droneModeMaxHeightMultiAddress = 0u;
		DroneModeMaxHeightMultiDetourAddress = 0u;
		_droneModeMaxHeightMultiAddress = await CheatsUtilities.SmartAobScan("0F 57 ? 41 0F ? ? 73 ? 0F 28 ? 0F 57 ? F3 0F ? ? ? ? F3 0F");
		if (_droneModeMaxHeightMultiAddress != 0)
		{
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress <= 3)
			{
				await MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().DisableCrcChecks();
			}
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress > 3)
			{
				byte[] newBytes = new byte[24]
				{
					128, 61, 22, 0, 0, 0, 1, 117, 8, 243,
					15, 89, 5, 13, 0, 0, 0, 15, 87, 201,
					65, 15, 47, 194
				};
				DroneModeMaxHeightMultiDetourAddress = MA_FH5Trainer.Resources.Memory.GetInstance().CreateDetour(_droneModeMaxHeightMultiAddress, newBytes, 7);
			}
		}
		else
		{
			CheatsUtilities.ShowError("Drone Mode Max Height Multi", "0F 57 ? 41 0F ? ? 73 ? 0F 28 ? 0F 57 ? F3 0F ? ? ? ? F3 0F");
		}
	}

	public void Cleanup()
	{
		Mem instance = MA_FH5Trainer.Resources.Memory.GetInstance();
		if (_nameAddress != 0)
		{
			instance.WriteArrayMemory(_nameAddress, new byte[7] { 72, 139, 208, 72, 141, 77, 23 });
			CheatsUtilities.Free(NameDetourAddress);
		}
		if (_prizeScaleAddress != 0)
		{
			instance.WriteArrayMemory(_prizeScaleAddress, new byte[5] { 243, 15, 16, 115, 16 });
			CheatsUtilities.Free(PrizeScaleDetourAddress);
		}
		if (_sellFactorAddress != 0)
		{
			instance.WriteArrayMemory(_sellFactorAddress, new byte[7] { 68, 139, 179, 128, 0, 0, 0 });
			CheatsUtilities.Free(SellFactorDetourAddress);
		}
		if (_skillScoreMultiplierAddress != 0)
		{
			instance.WriteArrayMemory(_skillScoreMultiplierAddress, new byte[7] { 139, 120, 8, 72, 139, 77, 96 });
			CheatsUtilities.Free(SkillScoreMultiplierDetourAddress);
		}
		if (_driftScoreMultiplierAddress > 5)
		{
			instance.WriteArrayMemory(_driftScoreMultiplierAddress, new byte[9] { 243, 15, 88, 247, 15, 40, 124, 36, 32 });
			CheatsUtilities.Free(DriftScoreMultiplierDetourAddress);
		}
		if (_skillTreeWideEditAddress > 32)
		{
			instance.WriteArrayMemory(_skillTreeWideEditAddress, new byte[5] { 243, 15, 16, 115, 64 });
			CheatsUtilities.Free(SkillTreeWideEditDetourAddress);
		}
		if (_skillTreePerksCostAddress > 32)
		{
			instance.WriteArrayMemory(_skillTreePerksCostAddress, new byte[5] { 51, 210, 139, 95, 32 });
			CheatsUtilities.Free(SkillTreePerksCostDetourAddress);
		}
		if (_missionTimeScaleAddress != 0)
		{
			instance.WriteArrayMemory(_missionTimeScaleAddress, new byte[12]
			{
				243, 15, 92, 199, 243, 15, 17, 135, 12, 4,
				0, 0
			});
			CheatsUtilities.Free(MissionTimeScaleDetourAddress);
		}
		if (_trailblazerTimeScaleAddress != 0)
		{
			instance.WriteArrayMemory(_trailblazerTimeScaleAddress, new byte[12]
			{
				243, 15, 88, 248, 243, 15, 17, 191, 172, 3,
				0, 0
			});
			CheatsUtilities.Free(TrailblazerTimeScaleDetourAddress);
		}
		if (_speedZoneMultiplierAddress != 0)
		{
			instance.WriteArrayMemory(_speedZoneMultiplierAddress, new byte[9] { 243, 65, 15, 94, 183, 232, 0, 0, 0 });
			CheatsUtilities.Free(SpeedZoneMultiplierDetourAddress);
		}
		if (_unbreakableSkillScoreAddress != 0)
		{
			instance.WriteArrayMemory(_unbreakableSkillScoreAddress, new byte[10] { 15, 182, 240, 64, 56, 175, 116, 2, 0, 0 });
			CheatsUtilities.Free(UnbreakableSkillScoreDetourAddress);
		}
		if (_raceTimeScaleAddress > 29)
		{
			instance.WriteArrayMemory(_raceTimeScaleAddress, new byte[8] { 243, 15, 90, 206, 242, 15, 88, 200 });
			CheatsUtilities.Free(RaceTimeScaleDetourAddress);
		}
		if (DangerSign1DetourAddress != 0)
		{
			instance.WriteArrayMemory(_dangerSign1Address, new byte[8] { 243, 15, 17, 134, 180, 3, 0, 0 });
			CheatsUtilities.Free(DangerSign1DetourAddress);
		}
		if (DangerSign2DetourAddress != 0)
		{
			instance.WriteArrayMemory(_dangerSign2Address, new byte[5] { 15, 41, 68, 36, 80 });
			CheatsUtilities.Free(DangerSign2DetourAddress);
		}
		if (DangerSign3DetourAddress != 0)
		{
			instance.WriteArrayMemory(_dangerSign3Address, new byte[5] { 15, 41, 68, 36, 80 });
			CheatsUtilities.Free(DangerSign3DetourAddress);
		}
		if (SpeedTrapMultiplierDetourAddress != 0)
		{
			instance.WriteArrayMemory(_speedTrapMultiplierAddress, new byte[5] { 15, 41, 68, 36, 48 });
			CheatsUtilities.Free(SpeedTrapMultiplierDetourAddress);
		}
		if (DroneModeMaxHeightMultiDetourAddress != 0)
		{
			instance.WriteArrayMemory(_droneModeMaxHeightMultiAddress, new byte[7] { 15, 87, 201, 65, 15, 47, 194 });
			CheatsUtilities.Free(DroneModeMaxHeightMultiDetourAddress);
		}
		if (_removeBuildCapAddress > 5)
		{
			instance.WriteArrayMemory(_removeBuildCapAddress, new byte[5] { 243, 15, 17, 67, 68 });
			CheatsUtilities.Free(RemoveBuildCapDetourAddress);
		}
	}

	public void Reset()
	{
		foreach (FieldInfo item in from f in typeof(MiscCheats).GetFields()
			where f.FieldType == typeof(nuint)
			select f)
		{
			item.SetValue(this, UIntPtr.Zero);
		}
	}

	public void Revert()
	{
		Mem instance = MA_FH5Trainer.Resources.Memory.GetInstance();
		if (_nameAddress != 0)
		{
			instance.WriteArrayMemory(_nameAddress, new byte[7] { 72, 139, 208, 72, 141, 77, 23 });
		}
		if (_prizeScaleAddress != 0)
		{
			instance.WriteArrayMemory(_prizeScaleAddress, new byte[5] { 243, 15, 16, 115, 16 });
		}
		if (_sellFactorAddress != 0)
		{
			instance.WriteArrayMemory(_sellFactorAddress, new byte[7] { 68, 139, 179, 128, 0, 0, 0 });
		}
		if (_skillScoreMultiplierAddress != 0)
		{
			instance.WriteArrayMemory(_skillScoreMultiplierAddress, new byte[7] { 139, 120, 8, 72, 139, 77, 96 });
		}
		if (_driftScoreMultiplierAddress > 5)
		{
			instance.WriteArrayMemory(_driftScoreMultiplierAddress, new byte[9] { 243, 15, 88, 247, 15, 40, 124, 36, 32 });
		}
		if (_skillTreeWideEditAddress > 32)
		{
			instance.WriteArrayMemory(_skillTreeWideEditAddress, new byte[5] { 243, 15, 16, 115, 72 });
		}
		if (_skillTreePerksCostAddress > 32)
		{
			instance.WriteArrayMemory(_skillTreePerksCostAddress, new byte[5] { 51, 210, 139, 95, 40 });
		}
		if (_missionTimeScaleAddress != 0)
		{
			instance.WriteArrayMemory(_missionTimeScaleAddress, new byte[12]
			{
				243, 15, 92, 199, 243, 15, 17, 135, 12, 4,
				0, 0
			});
		}
		if (_trailblazerTimeScaleAddress != 0)
		{
			instance.WriteArrayMemory(_trailblazerTimeScaleAddress, new byte[12]
			{
				243, 15, 88, 248, 243, 15, 17, 191, 172, 3,
				0, 0
			});
		}
		if (_speedZoneMultiplierAddress != 0)
		{
			instance.WriteArrayMemory(_speedZoneMultiplierAddress, new byte[9] { 243, 65, 15, 94, 183, 232, 0, 0, 0 });
		}
		if (_unbreakableSkillScoreAddress != 0)
		{
			instance.WriteArrayMemory(_unbreakableSkillScoreAddress, new byte[10] { 15, 182, 240, 64, 56, 175, 116, 2, 0, 0 });
		}
		if (_raceTimeScaleAddress > 29)
		{
			instance.WriteArrayMemory(_raceTimeScaleAddress, new byte[8] { 243, 15, 90, 206, 242, 15, 88, 200 });
		}
		if (DangerSign1DetourAddress != 0)
		{
			instance.WriteArrayMemory(_dangerSign1Address, new byte[8] { 243, 15, 17, 134, 180, 3, 0, 0 });
		}
		if (DangerSign2DetourAddress != 0)
		{
			instance.WriteArrayMemory(_dangerSign2Address, new byte[5] { 15, 41, 68, 36, 80 });
		}
		if (DangerSign3DetourAddress != 0)
		{
			instance.WriteArrayMemory(_dangerSign3Address, new byte[5] { 15, 41, 68, 36, 80 });
		}
		if (SpeedTrapMultiplierDetourAddress != 0)
		{
			instance.WriteArrayMemory(_speedTrapMultiplierAddress, new byte[5] { 15, 41, 68, 36, 48 });
		}
		if (DroneModeMaxHeightMultiDetourAddress != 0)
		{
			instance.WriteArrayMemory(_droneModeMaxHeightMultiAddress, new byte[7] { 15, 87, 201, 65, 15, 47, 194 });
		}
		if (_removeBuildCapAddress > 5)
		{
			instance.WriteArrayMemory(_removeBuildCapAddress, new byte[5] { 243, 15, 17, 67, 68 });
		}
	}

	public void Continue()
	{
		Mem instance = MA_FH5Trainer.Resources.Memory.GetInstance();
		if (_nameAddress != 0)
		{
			instance.WriteArrayMemory(_nameAddress, CheatsUtilities.CalculateDetour(_nameAddress, NameDetourAddress, 7));
		}
		if (_prizeScaleAddress != 0)
		{
			instance.WriteArrayMemory(_prizeScaleAddress, CheatsUtilities.CalculateDetour(_prizeScaleAddress, PrizeScaleDetourAddress, 5));
		}
		if (_sellFactorAddress != 0)
		{
			instance.WriteArrayMemory(_sellFactorAddress, CheatsUtilities.CalculateDetour(_sellFactorAddress, SellFactorDetourAddress, 7));
		}
		if (_skillScoreMultiplierAddress != 0)
		{
			instance.WriteArrayMemory(_skillScoreMultiplierAddress, CheatsUtilities.CalculateDetour(_skillScoreMultiplierAddress, SkillScoreMultiplierDetourAddress, 7));
		}
		if (_driftScoreMultiplierAddress > 5)
		{
			instance.WriteArrayMemory(_driftScoreMultiplierAddress, CheatsUtilities.CalculateDetour(_driftScoreMultiplierAddress, DriftScoreMultiplierDetourAddress, 9));
		}
		if (_skillTreeWideEditAddress > 32)
		{
			instance.WriteArrayMemory(_skillTreeWideEditAddress, CheatsUtilities.CalculateDetour(_skillTreeWideEditAddress, SkillTreeWideEditDetourAddress, 5));
		}
		if (_skillTreePerksCostAddress > 32)
		{
			instance.WriteArrayMemory(_skillTreePerksCostAddress, CheatsUtilities.CalculateDetour(_skillTreePerksCostAddress, SkillTreePerksCostDetourAddress, 5));
		}
		if (_missionTimeScaleAddress != 0)
		{
			instance.WriteArrayMemory(_missionTimeScaleAddress, CheatsUtilities.CalculateDetour(_missionTimeScaleAddress, MissionTimeScaleDetourAddress, 12));
		}
		if (_trailblazerTimeScaleAddress != 0)
		{
			instance.WriteArrayMemory(_trailblazerTimeScaleAddress, CheatsUtilities.CalculateDetour(_trailblazerTimeScaleAddress, TrailblazerTimeScaleDetourAddress, 12));
		}
		if (_speedZoneMultiplierAddress != 0)
		{
			instance.WriteArrayMemory(_speedZoneMultiplierAddress, CheatsUtilities.CalculateDetour(_speedZoneMultiplierAddress, SpeedZoneMultiplierDetourAddress, 9));
		}
		if (_unbreakableSkillScoreAddress != 0)
		{
			instance.WriteArrayMemory(_unbreakableSkillScoreAddress, CheatsUtilities.CalculateDetour(_unbreakableSkillScoreAddress, UnbreakableSkillScoreDetourAddress, 10));
		}
		if (_raceTimeScaleAddress > 29)
		{
			instance.WriteArrayMemory(_raceTimeScaleAddress, CheatsUtilities.CalculateDetour(_raceTimeScaleAddress, RaceTimeScaleDetourAddress, 8));
		}
		if (DangerSign1DetourAddress != 0)
		{
			instance.WriteArrayMemory(_dangerSign1Address, CheatsUtilities.CalculateDetour(_dangerSign1Address, DangerSign1DetourAddress, 8));
		}
		if (DangerSign2DetourAddress != 0)
		{
			instance.WriteArrayMemory(_dangerSign2Address, CheatsUtilities.CalculateDetour(_dangerSign2Address, DangerSign2DetourAddress, 5));
		}
		if (DangerSign3DetourAddress != 0)
		{
			instance.WriteArrayMemory(_dangerSign3Address, CheatsUtilities.CalculateDetour(_dangerSign3Address, DangerSign3DetourAddress, 5));
		}
		if (SpeedTrapMultiplierDetourAddress != 0)
		{
			instance.WriteArrayMemory(_speedTrapMultiplierAddress, CheatsUtilities.CalculateDetour(_speedTrapMultiplierAddress, SpeedTrapMultiplierDetourAddress, 5));
		}
		if (DroneModeMaxHeightMultiDetourAddress != 0)
		{
			instance.WriteArrayMemory(_droneModeMaxHeightMultiAddress, CheatsUtilities.CalculateDetour(_droneModeMaxHeightMultiAddress, DroneModeMaxHeightMultiDetourAddress, 7));
		}
		if (_removeBuildCapAddress > 5)
		{
			instance.WriteArrayMemory(_removeBuildCapAddress, CheatsUtilities.CalculateDetour(_removeBuildCapAddress, RemoveBuildCapDetourAddress, 5));
		}
	}
}
