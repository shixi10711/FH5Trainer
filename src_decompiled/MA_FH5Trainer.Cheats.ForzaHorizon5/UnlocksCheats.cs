using System;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using MA_FH5Trainer.Diagnostics;
using MA_FH5Trainer.Resources;
using Memory;

namespace MA_FH5Trainer.Cheats.ForzaHorizon5;

public class UnlocksCheats : CheatsUtilities, ICheatsBase, IRevertBase
{
	public enum EPerkType : byte
	{
		Unknown,
		XP,
		FP,
		Credits
	}

	private nuint _creditsAddress;

	public nuint CreditsDetourAddress;

	private nuint _xpPointsAddress;

	public nuint XpPointsDetourAddress;

	private nuint _xpAddress;

	public nuint XpDetourAddress;

	private nuint _spinsAddress;

	public nuint SpinsDetourAddress;

	private nuint _skillPointsAddress;

	public nuint SkillPointsDetourAddress;

	private nuint _seriesAddress;

	public nuint SeriesDetourAddress;

	private nuint _seasonalAddress;

	public nuint SeasonalDetourAddress;

	private nuint _bxmlEncryptionAddress;

	public nuint BxmlEncryptionDetourAddress;

	private nuint _clothing1Address;

	public nuint Clothing1DetourAddress;

	private nuint _clothing2Address;

	public nuint Clothing2DetourAddress;

	private nuint _emoteAddress;

	public nuint EmoteDetourAddress;

	private nuint _getRewardsAddress;

	private nuint _getPerkPrizeAddress;

	private nuint _getWheelspinsAddress;

	private nuint _getSuperWheelspinsAddress;

	public string InstantAddStatus { get; private set; } = "";


	public async Task<bool> CheatWheelspins(float value)
	{
		if (_getWheelspinsAddress == 0)
		{
			_getWheelspinsAddress = await CheatsUtilities.SmartAobScan("48 89 ? ? ? 57 48 83 EC ? E8 ? ? ? ? F3 48 ? ? ? 48 8D ? ? ? 48 8B ? ? ? ? ? E8 ? ? ? ? 90 44 8B ? 33 D2");
		}
		if (_getWheelspinsAddress == 0)
		{
			CheatsUtilities.ShowError("CheatWheelspins", "_getWheelspinsAddress == 0");
			return false;
		}
		byte[] bytes = BitConverter.GetBytes(value);
		byte[] bytes2 = BitConverter.GetBytes(_getWheelspinsAddress);
		byte[] obj = new byte[62]
		{
			81, 82, 65, 80, 65, 81, 72, 131, 236, 40,
			72, 141, 5, 77, 0, 0, 0, 199, 64, 64,
			0, 0, 0, 0, 72, 141, 13, 31, 0, 0,
			0, 72, 137, 65, 24, 255, 21, 2, 0, 0,
			0, 235, 8, 0, 0, 0, 0, 0, 0, 0,
			0, 72, 131, 196, 40, 65, 89, 65, 88, 90,
			89, 195
		};
		obj[20] = bytes[0];
		obj[21] = bytes[1];
		obj[22] = bytes[2];
		obj[23] = bytes[3];
		obj[43] = bytes2[0];
		obj[44] = bytes2[1];
		obj[45] = bytes2[2];
		obj[46] = bytes2[3];
		obj[47] = bytes2[4];
		obj[48] = bytes2[5];
		obj[49] = bytes2[6];
		obj[50] = bytes2[7];
		byte[] write = obj;
		Mem instance = MA_FH5Trainer.Resources.Memory.GetInstance();
		nint handle = instance.MProc.Handle;
		nuint num = Imps.VirtualAllocEx(handle, 0u, 4096u, 12288u, 64u);
		if (num == 0)
		{
			CheatsUtilities.ShowError("CheatWheelspins", "_asmAddress == 0");
			return false;
		}
		instance.WriteArrayMemory(num, write);
		nint threadId;
		nint num2 = Imports.CreateRemoteThread(handle, 0, 0u, num, 0u, 0u, out threadId);
		long num3 = num2;
		if (((ulong)(num3 - -1) <= 1uL) ? true : false)
		{
			CheatsUtilities.ShowError("CheatWheelspins", "thread == 0 || thread == -1");
			CheatsUtilities.Free(num);
			return false;
		}
		int num4 = Imports.WaitForSingleObject(num2, int.MaxValue);
		if (num4 == -1 || (long)num4 == 258)
		{
			CheatsUtilities.ShowError("CheatWheelspins", "wait == -1 || wait == 0x00000102L");
			Imports.CloseHandle(num2);
			CheatsUtilities.Free(num);
			return false;
		}
		Imports.CloseHandle(num2);
		CheatsUtilities.Free(num);
		return true;
	}

	public async Task<bool> CheatSuperWheelspins(float value)
	{
		if (_getSuperWheelspinsAddress == 0)
		{
			_getSuperWheelspinsAddress = await CheatsUtilities.SmartAobScan("48 89 ? ? ? 57 48 83 EC ? E8 ? ? ? ? F3 48 ? ? ? 48 8D ? ? ? 48 8B ? ? ? ? ? E8 ? ? ? ? 90 44 8B ? BA 01");
		}
		if (_getSuperWheelspinsAddress == 0)
		{
			CheatsUtilities.ShowError("CheatSuperWheelspins", "_getSuperWheelspinsAddress == 0");
			return false;
		}
		byte[] bytes = BitConverter.GetBytes(value);
		byte[] bytes2 = BitConverter.GetBytes(_getSuperWheelspinsAddress);
		byte[] obj = new byte[62]
		{
			81, 82, 65, 80, 65, 81, 72, 131, 236, 40,
			72, 141, 5, 77, 0, 0, 0, 199, 64, 64,
			0, 0, 0, 0, 72, 141, 13, 31, 0, 0,
			0, 72, 137, 65, 24, 255, 21, 2, 0, 0,
			0, 235, 8, 0, 0, 0, 0, 0, 0, 0,
			0, 72, 131, 196, 40, 65, 89, 65, 88, 90,
			89, 195
		};
		obj[20] = bytes[0];
		obj[21] = bytes[1];
		obj[22] = bytes[2];
		obj[23] = bytes[3];
		obj[43] = bytes2[0];
		obj[44] = bytes2[1];
		obj[45] = bytes2[2];
		obj[46] = bytes2[3];
		obj[47] = bytes2[4];
		obj[48] = bytes2[5];
		obj[49] = bytes2[6];
		obj[50] = bytes2[7];
		byte[] write = obj;
		Mem instance = MA_FH5Trainer.Resources.Memory.GetInstance();
		nint handle = instance.MProc.Handle;
		nuint num = Imps.VirtualAllocEx(handle, 0u, 4096u, 12288u, 64u);
		if (num == 0)
		{
			CheatsUtilities.ShowError("CheatSuperWheelspins", "_asmAddress == 0");
			return false;
		}
		instance.WriteArrayMemory(num, write);
		nint threadId;
		nint num2 = Imports.CreateRemoteThread(handle, 0, 0u, num, 0u, 0u, out threadId);
		long num3 = num2;
		if (((ulong)(num3 - -1) <= 1uL) ? true : false)
		{
			CheatsUtilities.ShowError("CheatSuperWheelspins", "thread == 0 || thread == -1");
			CheatsUtilities.Free(num);
			return false;
		}
		int num4 = Imports.WaitForSingleObject(num2, int.MaxValue);
		if (num4 == -1 || (long)num4 == 258)
		{
			CheatsUtilities.ShowError("CheatSuperWheelspins", "wait == -1 || wait == 0x00000102L");
			Imports.CloseHandle(num2);
			CheatsUtilities.Free(num);
			return false;
		}
		Imports.CloseHandle(num2);
		CheatsUtilities.Free(num);
		return true;
	}

	public async Task<bool> CheatPerkPrize(float value, EPerkType type)
	{
		StartupDiagnostics.Stage("resources.instant-add.begin", $"type={type}; amount={value:R}; pid={MA_FH5Trainer.Resources.Memory.GetInstance().MProc.ProcessId}");
		bool flag = !float.IsFinite(value) || value < 1f || value > 1E+09f;
		if (!flag)
		{
			EPerkType ePerkType = type;
			bool flag2 = ePerkType - 1 <= EPerkType.FP;
			flag = !flag2;
		}
		if (flag)
		{
			return Finish(success: false, "添加已取消：资源类型或数值无效");
		}
		if (_getRewardsAddress == 0)
		{
			_getRewardsAddress = await CheatsUtilities.SmartAobScan("48 89 ? ? ? 57 48 83 EC ? 33 FF E8 ? ? ? ? 48 8B ? 48 8B ? FF 52");
		}
		if (_getPerkPrizeAddress == 0)
		{
			_getPerkPrizeAddress = await CheatsUtilities.SmartAobScan("48 89 ? ? ? 57 48 83 EC ? 48 8B ? 48 8B ? E8 ? ? ? ? 83 E8");
		}
		if (_getRewardsAddress == 0 || _getPerkPrizeAddress == 0)
		{
			CheatsUtilities.ShowError("GetPerkPrize", "_getRewardsAddress == 0 || _getPerkPrizeAddress == 0");
			return Finish(success: false, "添加未执行：没有找到原版奖励函数，请检查游戏版本");
		}
		Mem mem = MA_FH5Trainer.Resources.Memory.GetInstance();
		ProcessModule mainModule = mem.MProc.Process.MainModule;
		byte[] asm;
		nint procHandle;
		string failure;
		int pid;
		checked
		{
			StartupDiagnostics.Stage("resources.instant-add.functions.ready", $"rewardsRva=0x{_getRewardsAddress - (nuint)mainModule.BaseAddress:X}; perkRva=0x{_getPerkPrizeAddress - (nuint)mainModule.BaseAddress:X}");
			CreditCallPlan creditCallPlan = null;
			if (type == EPerkType.Credits)
			{
				creditCallPlan = CreditCall.Resolve(_getPerkPrizeAddress, mem.ReadArrayMemory<byte>(_getPerkPrizeAddress, 296), (nuint address, int size) => mem.ReadArrayMemory<byte>(address, size), (nuint)mainModule.BaseAddress, (nuint)mainModule.ModuleMemorySize);
				byte[] array = mem.ReadArrayMemory<byte>(_getRewardsAddress, 10);
				if (creditCallPlan == null || !array.AsSpan().SequenceEqual(new byte[10] { 72, 137, 92, 36, 8, 87, 72, 131, 236, 32 }))
				{
					return Finish(success: false, "CR 添加未执行：当前游戏的账户函数或 CR 发放分支校验失败");
				}
				StartupDiagnostics.Stage("resources.instant-add.credit.binding", $"path=direct-integer-credit; targetRva=0x{creditCallPlan.Address - (nuint)mainModule.BaseAddress:X}; amount={(long)value}; reasonBytes={creditCallPlan.Reason.Length}");
			}
			asm = ((creditCallPlan != null) ? CreditCall.Build(_getRewardsAddress, creditCallPlan.Address, (long)value, creditCallPlan.Reason) : PerkPrizeCall.Build(_getRewardsAddress, _getPerkPrizeAddress, value, unchecked((byte)type)));
			if (creditCallPlan == null)
			{
				StartupDiagnostics.Stage("resources.instant-add.perk.binding", $"path=reference-perk; type={type}; amount={value:R}; threadResult=explicit; data=aligned-initialized");
			}
			procHandle = mem.MProc.Handle;
			nuint asmAddress = Imps.VirtualAllocEx(procHandle, 0u, 4096u, 12288u, 64u);
			if (asmAddress == 0)
			{
				CheatsUtilities.ShowError("GetPerkPrize", "_asmAddress == 0");
				return Finish(success: false, "添加未执行：无法分配调用内存");
			}
			failure = "添加未执行：调用代码写入失败，请检查授权和游戏连接";
			pid = mem.MProc.ProcessId;
			nint thread = 0;
			bool releasePage = true;
			try
			{
				thread = RemoteCallPreparation.Start(asmAddress, asm, Write, Read, Start);
				if (thread == 0)
				{
					return Finish(success: false, failure);
				}
				releasePage = false;
				int num = await Task.Run(() => Imports.WaitForSingleObject(thread, 15000));
				StartupDiagnostics.Stage("resources.instant-add.thread.wait", $"result=0x{num:X8}");
				if (num != 0)
				{
					return Finish(success: false, "添加结果尚未确认，请勿重复点击；调用内存保留至游戏退出");
				}
				releasePage = true;
				uint code;
				bool exitCodeThread = Imports.GetExitCodeThread(thread, out code);
				bool flag3 = mem.MProc.ProcessId == pid && !mem.MProc.Process.HasExited;
				StartupDiagnostics.Stage("resources.instant-add.thread.exit", $"codeAvailable={exitCodeThread}; code=0x{code:X8}; gameAlive={flag3}");
				if (!flag3)
				{
					return Finish(success: false, "游戏进程已退出，请提供本次日志以检查奖励调用");
				}
				if (!exitCodeThread || code != 0)
				{
					return Finish(success: false, (code == 1) ? "添加未执行：游戏账户尚未就绪，请回到自由驾驶后重试" : $"添加未完成：奖励调用返回异常状态 0x{code:X8}");
				}
				return Finish(success: true, "资源添加调用已完成；若未显示，请让游戏内对应数值发生一次变动");
			}
			finally
			{
				if (thread != 0)
				{
					Imports.CloseHandle(thread);
				}
				if (releasePage && mem.MProc.ProcessId == pid)
				{
					CheatsUtilities.Free(asmAddress);
				}
			}
		}
		bool Finish(bool success, string status)
		{
			InstantAddStatus = status;
			StartupDiagnostics.Stage("resources.instant-add.result", $"success={success}; {status}");
			return success;
		}
		byte[] Read(nuint address, int size)
		{
			byte[] array2 = ((mem.MProc.ProcessId == pid) ? mem.ReadArrayMemory<byte>(address, size) : Array.Empty<byte>());
			bool flag6 = array2.AsSpan().SequenceEqual(asm);
			StartupDiagnostics.Stage("resources.instant-add.code.verify", $"verified={flag6}; bytes={array2.Length}");
			if (!flag6)
			{
				failure = "添加未执行：调用代码回读校验失败";
			}
			return array2;
		}
		nint Start(nuint address)
		{
			failure = "添加未执行：无法创建游戏调用线程";
			nint threadId;
			nint num2 = Imports.CreateRemoteThread(procHandle, 0, 0u, address, 0u, 0u, out threadId);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(16, 2);
			defaultInterpolatedStringHandler.AppendLiteral("started=");
			long num3 = num2;
			bool flag4 = (((ulong)(num3 - -1) <= 1uL) ? true : false);
			defaultInterpolatedStringHandler.AppendFormatted(!flag4);
			defaultInterpolatedStringHandler.AppendLiteral("; error=");
			num3 = num2;
			bool flag5 = (((ulong)(num3 - -1) <= 1uL) ? true : false);
			defaultInterpolatedStringHandler.AppendFormatted(flag5 ? Marshal.GetLastPInvokeError() : 0);
			StartupDiagnostics.Stage("resources.instant-add.thread.start", defaultInterpolatedStringHandler.ToStringAndClear());
			return num2;
		}
		bool Write(nuint address, byte[] bytes)
		{
			bool flag7 = mem.MProc.ProcessId == pid && mem.WriteArrayMemory(address, bytes);
			StartupDiagnostics.Stage("resources.instant-add.code.write", $"accepted={flag7}; bytes={bytes.Length}");
			return flag7;
		}
	}

	public async Task CheatEmote()
	{
		_emoteAddress = 0u;
		EmoteDetourAddress = 0u;
		_emoteAddress = await CheatsUtilities.SmartAobScan("8B 0C B8 89 8D B0 00 00 00");
		if (_emoteAddress == 0)
		{
			CheatsUtilities.ShowError("Emote", "_emoteAddress == 0");
			return;
		}
		Bypass bypass = MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>();
		if (bypass.CallAddress == 0)
		{
			await bypass.DisableCrcChecks();
		}
		if (bypass.CallAddress != 0)
		{
			Mem instance = MA_FH5Trainer.Resources.Memory.GetInstance();
			byte[] newBytes = new byte[26]
			{
				128, 61, 24, 0, 0, 0, 1, 116, 5, 139,
				12, 184, 235, 6, 139, 13, 12, 0, 0, 0,
				137, 141, 176, 0, 0, 0
			};
			EmoteDetourAddress = instance.CreateDetour(_emoteAddress, newBytes, 9);
			if (EmoteDetourAddress == 0)
			{
				CheatsUtilities.ShowError("Emote", "EmoteDetourAddress == 0");
			}
		}
	}

	public async Task CheatCredits()
	{
		_creditsAddress = 0u;
		CreditsDetourAddress = 0u;
		_creditsAddress = await CheatsUtilities.SmartAobScan("E8 ? ? ? ? 89 84 ? ? ? ? ? 4C 8D ? ? ? ? ? 48 8B");
		checked
		{
			if (_creditsAddress != 0)
			{
				if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress <= 3)
				{
					await MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().DisableCrcChecks();
				}
				if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress > 3)
				{
					nuint address = _creditsAddress + 1;
					int num = MA_FH5Trainer.Resources.Memory.GetInstance().ReadMemory<int>(address);
					_creditsAddress = (nuint)((nint)_creditsAddress + num + 5 + 24);
					byte[] newBytes = new byte[44]
					{
						72, 139, 79, 8, 128, 61, 38, 0, 0, 0,
						1, 117, 29, 72, 139, 84, 36, 32, 72, 184,
						67, 114, 101, 100, 105, 116, 115, 0, 72, 57,
						66, 180, 117, 8, 139, 21, 10, 0, 0, 0,
						137, 23, 49, 210
					};
					CreditsDetourAddress = MA_FH5Trainer.Resources.Memory.GetInstance().CreateDetour(_creditsAddress, newBytes, 6);
				}
			}
			else
			{
				CheatsUtilities.ShowError("Credits", "E8 ? ? ? ? 89 84 ? ? ? ? ? 4C 8D ? ? ? ? ? 48 8B");
			}
		}
	}

	public async Task CheatXp()
	{
		_xpPointsAddress = 0u;
		XpPointsDetourAddress = 0u;
		_xpAddress = 0u;
		XpDetourAddress = 0u;
		checked
		{
			_xpPointsAddress = await CheatsUtilities.SmartAobScan("44 89 ? ? 8B 89 ? ? ? ? 85 C9") + 4;
			if (_xpPointsAddress > 4)
			{
				if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress <= 3)
				{
					await MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().DisableCrcChecks();
				}
				if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress > 3)
				{
					_xpAddress = _xpPointsAddress + 14;
					byte[] newBytes = new byte[22]
					{
						128, 61, 20, 0, 0, 0, 1, 117, 7, 198,
						129, 136, 0, 0, 0, 1, 139, 137, 136, 0,
						0, 0
					};
					byte[] newBytes2 = new byte[22]
					{
						65, 139, 135, 140, 0, 0, 0, 128, 61, 13,
						0, 0, 0, 1, 117, 6, 139, 5, 6, 0,
						0, 0
					};
					XpPointsDetourAddress = MA_FH5Trainer.Resources.Memory.GetInstance().CreateDetour(_xpPointsAddress, newBytes, 6);
					XpDetourAddress = MA_FH5Trainer.Resources.Memory.GetInstance().CreateDetour(_xpAddress, newBytes2, 7);
				}
			}
			else
			{
				CheatsUtilities.ShowError("Xp", "44 89 ? ? 8B 89 ? ? ? ? 85 C9");
			}
		}
	}

	public async Task CheatSpins()
	{
		_spinsAddress = 0u;
		SpinsDetourAddress = 0u;
		_spinsAddress = checked(await CheatsUtilities.SmartAobScan("48 89 5C 24 08 57 48 83 EC 20 48 8B FA 33 D2 48 8B 4F 10") + 28);
		if (_spinsAddress > 28)
		{
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress <= 3)
			{
				await MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().DisableCrcChecks();
			}
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress > 3)
			{
				byte[] newBytes = new byte[23]
				{
					128, 61, 21, 0, 0, 0, 1, 117, 9, 139,
					21, 14, 0, 0, 0, 137, 87, 8, 51, 210,
					139, 95, 8
				};
				SpinsDetourAddress = MA_FH5Trainer.Resources.Memory.GetInstance().CreateDetour(_spinsAddress, newBytes, 5);
			}
		}
		else
		{
			CheatsUtilities.ShowError("Spins", "48 89 5C 24 08 57 48 83 EC 20 48 8B FA 33 D2 48 8B 4F 10");
		}
	}

	public async Task CheatSkillPoints()
	{
		_skillPointsAddress = 0u;
		SkillPointsDetourAddress = 0u;
		_skillPointsAddress = checked(await CheatsUtilities.SmartAobScan("85 D2 78 32 48 89 5C 24 08 57 48 83 EC 20 8B DA 48 8B F9 48 8B 49 48") + 34);
		if (_skillPointsAddress > 34)
		{
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress <= 3)
			{
				await MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().DisableCrcChecks();
			}
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress > 3)
			{
				byte[] newBytes = new byte[20]
				{
					128, 61, 18, 0, 0, 0, 1, 117, 6, 139,
					29, 11, 0, 0, 0, 51, 210, 137, 95, 64
				};
				SkillPointsDetourAddress = MA_FH5Trainer.Resources.Memory.GetInstance().CreateDetour(_skillPointsAddress, newBytes, 5);
			}
		}
		else
		{
			CheatsUtilities.ShowError("Skill points", "85 D2 78 32 48 89 5C 24 08 57 48 83 EC 20 8B DA 48 8B F9 48 8B 49 48");
		}
	}

	public async Task CheatBxmlEncryption()
	{
		_bxmlEncryptionAddress = 0u;
		BxmlEncryptionDetourAddress = 0u;
		_bxmlEncryptionAddress = checked(await CheatsUtilities.SmartAobScan("48 89 5C 24 08 57 48 83 EC 20 48 8B 79 08 33 D2 48") + 29);
		if (_bxmlEncryptionAddress > 29)
		{
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress <= 3)
			{
				await MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().DisableCrcChecks();
			}
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress > 3)
			{
				byte[] newBytes = new byte[79]
				{
					128, 61, 77, 0, 0, 0, 1, 117, 15, 131,
					127, 32, 7, 117, 9, 139, 21, 64, 0, 0,
					0, 137, 87, 40, 128, 61, 58, 0, 0, 0,
					1, 117, 17, 131, 127, 32, 1, 117, 11, 139,
					21, 45, 0, 0, 0, 209, 234, 137, 87, 40,
					128, 61, 37, 0, 0, 0, 1, 117, 15, 131,
					127, 32, 3, 117, 9, 139, 21, 24, 0, 0,
					0, 137, 87, 40, 49, 210, 139, 95, 40
				};
				BxmlEncryptionDetourAddress = MA_FH5Trainer.Resources.Memory.GetInstance().CreateDetour(_bxmlEncryptionAddress, newBytes, 5);
			}
		}
		else
		{
			CheatsUtilities.ShowError("Bxml Encryption", "48 89 5C 24 08 57 48 83 EC 20 48 8B 79 08 33 D2 48");
		}
	}

	public async Task CheatSeasonal()
	{
		_seasonalAddress = 0u;
		SeasonalDetourAddress = 0u;
		_seasonalAddress = await CheatsUtilities.SmartAobScan("49 63 ? 8B 44 ? ? C3");
		if (_seasonalAddress != 0)
		{
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress <= 3)
			{
				await MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().DisableCrcChecks();
			}
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress > 3)
			{
				byte[] newBytes = new byte[30]
				{
					73, 99, 192, 128, 61, 25, 0, 0, 0, 1,
					117, 14, 82, 72, 139, 21, 16, 0, 0, 0,
					72, 137, 84, 129, 96, 90, 139, 68, 129, 96
				};
				SeasonalDetourAddress = MA_FH5Trainer.Resources.Memory.GetInstance().CreateDetour(_seasonalAddress, newBytes, 7);
			}
		}
		else
		{
			CheatsUtilities.ShowError("Seasonal points", "49 63 ? 8B 44 ? ? C3");
		}
	}

	public async Task CheatSeries()
	{
		_seriesAddress = 0u;
		SeriesDetourAddress = 0u;
		_seriesAddress = await CheatsUtilities.SmartAobScan("89 59 ? 48 83 C4 ? 5B C3 CC CC CC CC CC 44 89");
		if (_seriesAddress != 0)
		{
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress <= 3)
			{
				await MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().DisableCrcChecks();
			}
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress > 3)
			{
				byte[] newBytes = new byte[22]
				{
					128, 61, 20, 0, 0, 0, 1, 117, 6, 139,
					29, 13, 0, 0, 0, 137, 89, 20, 72, 131,
					196, 48
				};
				SeriesDetourAddress = MA_FH5Trainer.Resources.Memory.GetInstance().CreateDetour(_seriesAddress, newBytes, 7);
			}
		}
		else
		{
			CheatsUtilities.ShowError("Series points", "89 59 ? 48 83 C4 ? 5B C3 CC CC CC CC CC 44 89");
		}
	}

	public async Task CheatClothing()
	{
		_clothing1Address = 0u;
		Clothing1DetourAddress = 0u;
		_clothing2Address = 0u;
		Clothing2DetourAddress = 0u;
		_clothing1Address = checked(await CheatsUtilities.SmartAobScan("48 8B ? ? ? 8B 88 ? ? ? ? 39 4B") + 5);
		if (_clothing1Address > 5)
		{
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress <= 3)
			{
				await MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().DisableCrcChecks();
			}
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress <= 3)
			{
				return;
			}
			byte[] newBytes = new byte[20]
			{
				139, 136, 136, 0, 0, 0, 131, 61, 12, 0,
				0, 0, 1, 15, 68, 13, 5, 0, 0, 0
			};
			Clothing1DetourAddress = MA_FH5Trainer.Resources.Memory.GetInstance().CreateDetour(_clothing1Address, newBytes, 6);
			_clothing2Address = await CheatsUtilities.SmartAobScan("8B B8 ? ? ? ? 0F B6 ? ? ? ? ? 49 8B");
			if (_clothing2Address != 0)
			{
				if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress <= 3)
				{
					await MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().DisableCrcChecks();
				}
				if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress > 3)
				{
					byte[] newBytes2 = new byte[20]
					{
						139, 184, 136, 0, 0, 0, 131, 61, 12, 0,
						0, 0, 1, 15, 68, 61, 5, 0, 0, 0
					};
					Clothing2DetourAddress = MA_FH5Trainer.Resources.Memory.GetInstance().CreateDetour(_clothing2Address, newBytes2, 6);
				}
			}
			else
			{
				CheatsUtilities.ShowError("Free Clothing", "8B B8 ? ? ? ? 0F B6 ? ? ? ? ? 49 8B");
			}
		}
		else
		{
			CheatsUtilities.ShowError("Free Clothing", "48 8B ? ? ? 8B 88 ? ? ? ? 39 4B");
		}
	}

	public void Cleanup()
	{
		Mem instance = MA_FH5Trainer.Resources.Memory.GetInstance();
		if (_creditsAddress != 0)
		{
			instance.WriteArrayMemory(_creditsAddress, new byte[6] { 72, 139, 79, 8, 51, 210 });
			CheatsUtilities.Free(CreditsDetourAddress);
		}
		if (_xpPointsAddress > 4)
		{
			instance.WriteArrayMemory(_xpPointsAddress, new byte[6] { 139, 137, 136, 0, 0, 0 });
			CheatsUtilities.Free(XpPointsDetourAddress);
		}
		if (_xpAddress != 0)
		{
			instance.WriteArrayMemory(_xpAddress, new byte[7] { 65, 139, 135, 140, 0, 0, 0 });
			CheatsUtilities.Free(XpDetourAddress);
		}
		if (_spinsAddress > 28)
		{
			instance.WriteArrayMemory(_spinsAddress, new byte[5] { 51, 210, 139, 95, 8 });
			CheatsUtilities.Free(SpinsDetourAddress);
		}
		if (_bxmlEncryptionAddress > 29)
		{
			instance.WriteArrayMemory(_bxmlEncryptionAddress, new byte[5] { 51, 210, 139, 95, 40 });
			CheatsUtilities.Free(BxmlEncryptionDetourAddress);
		}
		if (_skillPointsAddress > 34)
		{
			instance.WriteArrayMemory(_skillPointsAddress, new byte[5] { 51, 210, 137, 95, 64 });
			CheatsUtilities.Free(SkillPointsDetourAddress);
		}
		if (_clothing1Address > 5)
		{
			instance.WriteArrayMemory(_clothing1Address, new byte[6] { 139, 136, 136, 0, 0, 0 });
			CheatsUtilities.Free(Clothing1DetourAddress);
		}
		if (_clothing2Address != 0)
		{
			instance.WriteArrayMemory(_clothing2Address, new byte[6] { 139, 184, 136, 0, 0, 0 });
			CheatsUtilities.Free(Clothing2DetourAddress);
		}
		if (_seasonalAddress != 0)
		{
			instance.WriteArrayMemory(_seasonalAddress, new byte[7] { 73, 99, 192, 139, 68, 129, 96 });
			CheatsUtilities.Free(SeasonalDetourAddress);
		}
		if (_emoteAddress != 0)
		{
			instance.WriteArrayMemory(_emoteAddress, new byte[9] { 139, 12, 184, 137, 141, 176, 0, 0, 0 });
			CheatsUtilities.Free(EmoteDetourAddress);
		}
		if (_seriesAddress != 0)
		{
			instance.WriteArrayMemory(_seriesAddress, new byte[7] { 137, 89, 20, 72, 131, 196, 48 });
			CheatsUtilities.Free(SeriesDetourAddress);
		}
	}

	public void Reset()
	{
		foreach (FieldInfo item in from f in typeof(UnlocksCheats).GetFields()
			where f.FieldType == typeof(nuint)
			select f)
		{
			item.SetValue(this, UIntPtr.Zero);
		}
	}

	public void Revert()
	{
		Mem instance = MA_FH5Trainer.Resources.Memory.GetInstance();
		if (_creditsAddress != 0)
		{
			instance.WriteArrayMemory(_creditsAddress, new byte[6] { 72, 139, 79, 8, 51, 210 });
		}
		if (_xpPointsAddress > 4)
		{
			instance.WriteArrayMemory(_xpPointsAddress, new byte[6] { 139, 137, 136, 0, 0, 0 });
		}
		if (_xpAddress != 0)
		{
			instance.WriteArrayMemory(_xpAddress, new byte[7] { 65, 139, 135, 140, 0, 0, 0 });
		}
		if (_spinsAddress > 28)
		{
			instance.WriteArrayMemory(_spinsAddress, new byte[5] { 51, 210, 139, 95, 8 });
		}
		if (_bxmlEncryptionAddress > 29)
		{
			instance.WriteArrayMemory(_bxmlEncryptionAddress, new byte[5] { 51, 210, 139, 95, 40 });
		}
		if (_skillPointsAddress > 34)
		{
			instance.WriteArrayMemory(_skillPointsAddress, new byte[5] { 51, 210, 137, 95, 64 });
		}
		if (_clothing1Address > 5)
		{
			instance.WriteArrayMemory(_clothing1Address, new byte[6] { 139, 136, 136, 0, 0, 0 });
		}
		if (_clothing2Address != 0)
		{
			instance.WriteArrayMemory(_clothing2Address, new byte[6] { 139, 184, 136, 0, 0, 0 });
		}
		if (_seasonalAddress != 0)
		{
			instance.WriteArrayMemory(_seasonalAddress, new byte[7] { 73, 99, 192, 139, 68, 129, 96 });
		}
		if (_seriesAddress != 0)
		{
			instance.WriteArrayMemory(_seriesAddress, new byte[7] { 137, 89, 20, 72, 131, 196, 48 });
		}
	}

	public void Continue()
	{
		Mem instance = MA_FH5Trainer.Resources.Memory.GetInstance();
		if (_creditsAddress != 0)
		{
			instance.WriteArrayMemory(_creditsAddress, CheatsUtilities.CalculateDetour(_creditsAddress, CreditsDetourAddress, 6));
		}
		if (_xpPointsAddress > 4)
		{
			instance.WriteArrayMemory(_xpPointsAddress, CheatsUtilities.CalculateDetour(_xpPointsAddress, XpPointsDetourAddress, 6));
		}
		if (_xpAddress != 0)
		{
			instance.WriteArrayMemory(_xpAddress, CheatsUtilities.CalculateDetour(_xpAddress, XpDetourAddress, 7));
		}
		if (_spinsAddress > 28)
		{
			instance.WriteArrayMemory(_spinsAddress, CheatsUtilities.CalculateDetour(_spinsAddress, SpinsDetourAddress, 5));
		}
		if (_bxmlEncryptionAddress > 29)
		{
			instance.WriteArrayMemory(_bxmlEncryptionAddress, CheatsUtilities.CalculateDetour(_bxmlEncryptionAddress, BxmlEncryptionDetourAddress, 5));
		}
		if (_skillPointsAddress > 34)
		{
			instance.WriteArrayMemory(_skillPointsAddress, CheatsUtilities.CalculateDetour(_skillPointsAddress, SkillPointsDetourAddress, 5));
		}
		if (_clothing1Address > 5)
		{
			instance.WriteArrayMemory(_clothing1Address, CheatsUtilities.CalculateDetour(_clothing1Address, Clothing1DetourAddress, 6));
		}
		if (_clothing2Address != 0)
		{
			instance.WriteArrayMemory(_clothing2Address, CheatsUtilities.CalculateDetour(_clothing2Address, Clothing2DetourAddress, 6));
		}
		if (_seasonalAddress != 0)
		{
			instance.WriteArrayMemory(_seasonalAddress, CheatsUtilities.CalculateDetour(_seasonalAddress, SeasonalDetourAddress, 7));
		}
		if (_seriesAddress != 0)
		{
			instance.WriteArrayMemory(_seriesAddress, CheatsUtilities.CalculateDetour(_seriesAddress, SeriesDetourAddress, 7));
		}
	}
}
