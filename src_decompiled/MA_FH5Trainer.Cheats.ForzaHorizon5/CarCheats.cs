using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using MA_FH5Trainer.CarPack;
using MA_FH5Trainer.Diagnostics;
using MA_FH5Trainer.Resources;
using Memory;
using SocksAuth;

namespace MA_FH5Trainer.Cheats.ForzaHorizon5;

public class CarCheats : CheatsUtilities, ICheatsBase, IRevertBase
{
	private sealed record ContactPatch(nuint Source, nuint Cave, int Kind);

	private nuint _localPlayerHookAddress;

	public nuint LocalPlayerHookDetourAddress;

	private nuint _accelAddress;

	public nuint AccelDetourAddress;

	private nuint _gravityAddress;

	public nuint GravityDetourAddress;

	private nuint _waypointAddress;

	public nuint WaypointDetourAddress;

	private nuint _navigationHudAddress;

	public nuint NavigationHudDetourAddress;

	private nuint _freezeAiAddress;

	public nuint FreezeAiDetourAddress;

	private nuint _noWaterDragAddress;

	public nuint NoWaterDragDetourAddress;

	private ContactPatch[] _noClipContacts = Array.Empty<ContactPatch>();

	private readonly SemaphoreSlim _noClipInit = new SemaphoreSlim(1, 1);

	public nuint NoClipDetourAddress;

	private readonly SemaphoreSlim _playerInit = new SemaphoreSlim(1, 1);

	private readonly SemaphoreSlim _waypointInit = new SemaphoreSlim(1, 1);

	private readonly SemaphoreSlim _teleportFlight = new SemaphoreSlim(1, 1);

	private nuint _racePtr;

	private int _processEpoch;

	public bool DiagnosticCountersInstalled { get; private set; }

	public bool NavigationReady
	{
		get
		{
			if (_waypointAddress == 0)
			{
				return NavigationHudDetourAddress != 0;
			}
			return true;
		}
	}

	public async Task<bool> CheatLocalPlayer()
	{
		await _playerInit.WaitAsync();
		try
		{
			bool flag = LocalPlayerHookDetourAddress != 0;
			if (!flag)
			{
				flag = await InitializeLocalPlayer();
			}
			return flag;
		}
		finally
		{
			_playerInit.Release();
		}
	}

	private async Task<bool> InitializeLocalPlayer()
	{
		int pid = MA_FH5Trainer.Resources.Memory.GetInstance().MProc.ProcessId;
		int epoch = Volatile.Read(ref _processEpoch);
		_localPlayerHookAddress = 0u;
		LocalPlayerHookDetourAddress = 0u;
		nuint localPlayerHookAddress = await CheatsUtilities.SmartAobScan("F3 0F 10 4F 24 49 8B ? 49 8B ? 0F 28");
		if (!Current())
		{
			return false;
		}
		_localPlayerHookAddress = localPlayerHookAddress;
		if (_localPlayerHookAddress == 0)
		{
			CheatsUtilities.ShowError("CheatLocalPlayer", "_localPlayerHookAddress == 0");
			return false;
		}
		Bypass bypass = MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>();
		if (bypass.CallAddress <= 3)
		{
			await bypass.DisableCrcChecks();
		}
		if (bypass.CallAddress <= 3)
		{
			return false;
		}
		if (!Current())
		{
			return false;
		}
		byte[] array = new byte[8];
		byte[] obj = new byte[486]
		{
			83, 72, 131, 236, 48, 243, 15, 127, 4, 36,
			243, 15, 127, 76, 36, 16, 243, 15, 127, 84,
			36, 32, 72, 184, 0, 0, 0, 0, 0, 0,
			0, 0, 72, 139, 0, 72, 139, 64, 80, 72,
			141, 128, 216, 3, 0, 0, 144, 144, 144, 144,
			144, 144, 144, 144, 144, 144, 144, 144, 243, 15,
			16, 79, 32, 243, 15, 16, 87, 40, 243, 15,
			89, 201, 243, 15, 89, 210, 243, 15, 88, 202,
			243, 15, 81, 193, 243, 15, 16, 200, 104, 41,
			92, 15, 64, 243, 15, 89, 12, 36, 72, 131,
			196, 8, 128, 61, 126, 1, 0, 0, 1, 117,
			52, 15, 47, 13, 122, 1, 0, 0, 119, 43,
			243, 15, 16, 71, 32, 243, 15, 16, 87, 40,
			243, 15, 89, 5, 98, 1, 0, 0, 243, 15,
			89, 21, 90, 1, 0, 0, 243, 15, 17, 71,
			32, 243, 15, 17, 87, 40, 198, 5, 72, 1,
			0, 0, 0, 128, 61, 74, 1, 0, 0, 1,
			117, 43, 243, 15, 16, 71, 32, 243, 15, 16,
			87, 40, 243, 15, 89, 5, 55, 1, 0, 0,
			243, 15, 89, 21, 47, 1, 0, 0, 243, 15,
			17, 71, 32, 243, 15, 17, 87, 40, 198, 5,
			29, 1, 0, 0, 0, 128, 61, 28, 1, 0,
			0, 1, 117, 25, 243, 15, 16, 71, 36, 243,
			15, 88, 5, 14, 1, 0, 0, 243, 15, 17,
			71, 36, 198, 5, 1, 1, 0, 0, 0, 128,
			61, 249, 0, 0, 0, 1, 117, 40, 72, 49,
			192, 72, 49, 219, 72, 105, 195, 192, 10, 0,
			0, 199, 132, 56, 192, 38, 0, 0, 0, 0,
			0, 0, 72, 255, 195, 72, 131, 251, 3, 118,
			229, 198, 5, 207, 0, 0, 0, 0, 128, 61,
			206, 0, 0, 0, 1, 15, 133, 141, 0, 0,
			0, 139, 5, 200, 0, 0, 0, 57, 135, 192,
			38, 0, 0, 15, 135, 123, 0, 0, 0, 243,
			15, 16, 5, 176, 0, 0, 0, 104, 0, 0,
			32, 65, 243, 15, 94, 4, 36, 72, 131, 196,
			8, 243, 15, 16, 143, 192, 38, 0, 0, 128,
			61, 146, 0, 0, 0, 0, 117, 6, 243, 15,
			88, 200, 235, 40, 104, 0, 0, 200, 66, 243,
			15, 94, 12, 36, 72, 131, 196, 8, 243, 15,
			88, 200, 104, 236, 81, 128, 63, 243, 15, 89,
			12, 36, 72, 131, 196, 8, 243, 15, 88, 143,
			192, 38, 0, 0, 72, 49, 192, 72, 49, 219,
			72, 105, 195, 192, 10, 0, 0, 243, 15, 17,
			140, 56, 192, 38, 0, 0, 72, 255, 195, 72,
			131, 251, 3, 118, 231, 198, 5, 59, 0, 0,
			0, 0, 243, 15, 111, 84, 36, 32, 243, 15,
			111, 76, 36, 16, 243, 15, 111, 4, 36, 72,
			131, 196, 48, 91, 243, 15, 16, 79, 36, 72,
			137, 61, 35, 0, 0, 0
		};
		obj[24] = array[0];
		obj[25] = array[1];
		obj[26] = array[2];
		obj[27] = array[3];
		obj[28] = array[4];
		obj[29] = array[5];
		obj[30] = array[6];
		obj[31] = array[7];
		byte[] array2 = obj;
		DiagnosticCountersInstalled = false;
		if (StartupDiagnostics.Enabled)
		{
			try
			{
				array2 = WaypointCode.BuildLocalPlayerHook(array2, diagnostics: true);
				DiagnosticCountersInstalled = true;
			}
			catch (InvalidOperationException ex)
			{
				GameDiagnostics.Publish("control.counters_unavailable", new
				{
					type = ex.GetType().Name
				});
				array2 = WaypointCode.BuildLocalPlayerHook(array2);
			}
		}
		else
		{
			array2 = WaypointCode.BuildLocalPlayerHook(array2);
		}
		nuint localPlayerHookDetourAddress = MA_FH5Trainer.Resources.Memory.GetInstance().CreateDetour(_localPlayerHookAddress, array2, 5, null, 0, 4096u, makeDetour: true, pid);
		if (!Current())
		{
			return false;
		}
		LocalPlayerHookDetourAddress = localPlayerHookDetourAddress;
		GameDiagnostics.Publish("control.hook", new
		{
			pid = MA_FH5Trainer.Resources.Memory.GetInstance().MProc.ProcessId,
			source = $"0x{_localPlayerHookAddress:X}",
			cave = $"0x{LocalPlayerHookDetourAddress:X}",
			DiagnosticCountersInstalled = DiagnosticCountersInstalled
		});
		if (LocalPlayerHookDetourAddress == 0)
		{
			CheatsUtilities.ShowError("CheatLocalPlayer", "LocalPlayerHookDetourAddress == 0");
			return false;
		}
		return true;
		bool Current()
		{
			if (MA_FH5Trainer.Resources.Memory.GetInstance().MProc.ProcessId == pid)
			{
				return Volatile.Read(ref _processEpoch) == epoch;
			}
			return false;
		}
	}

	private static async Task<nuint> CheatRacePtr()
	{
		checked
		{
			nint num = (nint)(await CheatsUtilities.SmartAobScan("48 8B ? ? ? ? ? 48 8B ? ? ? 48 8B ? ? ? ? ? ? 48 85 ? 74 ? 48 8B ? ? 48 85"));
			if (num > 0)
			{
				nint num2 = num + 3;
				int num3 = MA_FH5Trainer.Resources.Memory.GetInstance().ReadMemory<int>((nuint)num2);
				return (nuint)(num + num3 + 7);
			}
			CheatsUtilities.ShowError("Race Ptr", "48 8B ? ? ? ? ? 48 8B ? ? ? 48 8B ? ? ? ? ? ? 48 85 ? 74 ? 48 8B ? ? 48 85");
			return 0u;
		}
	}

	public async Task<bool> CheatAccel()
	{
		_accelAddress = 0u;
		AccelDetourAddress = 0u;
		_accelAddress = await CheatsUtilities.SmartAobScan("F3 0F ? ? ? 41 0F ? ? 0F C6 DB ? 41 0F");
		if (_accelAddress == 0)
		{
			CheatsUtilities.ShowError("CheatAccel", "_accelAddress == 0");
			return false;
		}
		if (LocalPlayerHookDetourAddress == 0)
		{
			await CheatLocalPlayer();
		}
		if (LocalPlayerHookDetourAddress == 0)
		{
			return false;
		}
		byte[] localPlayerAddr = BitConverter.GetBytes(checked(LocalPlayerHookDetourAddress + 521));
		if (_racePtr == 0)
		{
			_racePtr = await CheatRacePtr();
		}
		if (_racePtr == 0)
		{
			return false;
		}
		byte[] bytes = BitConverter.GetBytes(_racePtr);
		byte[] obj = new byte[83]
		{
			243, 15, 16, 93, 12, 80, 72, 184, 0, 0,
			0, 0, 0, 0, 0, 0, 72, 139, 0, 72,
			139, 64, 80, 72, 141, 128, 216, 3, 0, 0,
			144, 144, 144, 144, 144, 144, 144, 144, 144, 144,
			144, 144, 72, 184, 0, 0, 0, 0, 0, 0,
			0, 0, 72, 57, 40, 117, 25, 243, 15, 17,
			29, 28, 0, 0, 0, 128, 61, 16, 0, 0,
			0, 1, 117, 8, 243, 15, 89, 29, 7, 0,
			0, 0, 88
		};
		obj[8] = bytes[0];
		obj[9] = bytes[1];
		obj[10] = bytes[2];
		obj[11] = bytes[3];
		obj[12] = bytes[4];
		obj[13] = bytes[5];
		obj[14] = bytes[6];
		obj[15] = bytes[7];
		obj[44] = localPlayerAddr[0];
		obj[45] = localPlayerAddr[1];
		obj[46] = localPlayerAddr[2];
		obj[47] = localPlayerAddr[3];
		obj[48] = localPlayerAddr[4];
		obj[49] = localPlayerAddr[5];
		obj[50] = localPlayerAddr[6];
		obj[51] = localPlayerAddr[7];
		byte[] newBytes = obj;
		AccelDetourAddress = MA_FH5Trainer.Resources.Memory.GetInstance().CreateDetour(_accelAddress, newBytes, 5);
		if (AccelDetourAddress == 0)
		{
			CheatsUtilities.ShowError("CheatAccel", "AccelDetourAddress == 0");
			return false;
		}
		return true;
	}

	public async Task CheatGravity()
	{
		_gravityAddress = 0u;
		GravityDetourAddress = 0u;
		_gravityAddress = await CheatsUtilities.SmartAobScan("F3 0F ? ? ? F3 0F ? ? ? ? ? ? F3 0F ? ? ? ? ? ? 45 84 ? 74");
		if (_gravityAddress != 0)
		{
			if (LocalPlayerHookDetourAddress == 0)
			{
				await CheatLocalPlayer();
			}
			if (LocalPlayerHookDetourAddress != 0)
			{
				byte[] localPlayerAddr = BitConverter.GetBytes(checked(LocalPlayerHookDetourAddress + 521));
				if (_racePtr == 0)
				{
					_racePtr = await CheatRacePtr();
				}
				if (_racePtr != 0)
				{
					byte[] bytes = BitConverter.GetBytes(_racePtr);
					byte[] obj = new byte[84]
					{
						80, 81, 72, 184, 0, 0, 0, 0, 0, 0,
						0, 0, 72, 139, 0, 72, 139, 64, 80, 72,
						141, 128, 216, 3, 0, 0, 144, 144, 144, 144,
						144, 144, 144, 144, 72, 184, 0, 0, 0, 0,
						0, 0, 0, 0, 72, 57, 24, 117, 28, 139,
						75, 8, 137, 13, 36, 0, 0, 0, 128, 61,
						24, 0, 0, 0, 1, 117, 10, 243, 15, 89,
						13, 15, 0, 0, 0, 144, 144, 243, 15, 89,
						75, 8, 89, 88
					};
					obj[4] = bytes[0];
					obj[5] = bytes[1];
					obj[6] = bytes[2];
					obj[7] = bytes[3];
					obj[8] = bytes[4];
					obj[9] = bytes[5];
					obj[10] = bytes[6];
					obj[11] = bytes[7];
					obj[36] = localPlayerAddr[0];
					obj[37] = localPlayerAddr[1];
					obj[38] = localPlayerAddr[2];
					obj[39] = localPlayerAddr[3];
					obj[40] = localPlayerAddr[4];
					obj[41] = localPlayerAddr[5];
					obj[42] = localPlayerAddr[6];
					obj[43] = localPlayerAddr[7];
					byte[] newBytes = obj;
					GravityDetourAddress = MA_FH5Trainer.Resources.Memory.GetInstance().CreateDetour(_gravityAddress, newBytes, 5);
				}
			}
		}
		else
		{
			CheatsUtilities.ShowError("Gravity", "F3 0F ? ? ? F3 0F ? ? ? ? ? ? F3 0F ? ? ? ? ? ? 45 84 ? 74");
		}
	}

	public async Task CheatWaypoint()
	{
		await _waypointInit.WaitAsync();
		try
		{
			int pid = MA_FH5Trainer.Resources.Memory.GetInstance().MProc.ProcessId;
			int epoch = Volatile.Read(ref _processEpoch);
			if (LocalPlayerHookDetourAddress == 0)
			{
				await CheatLocalPlayer();
			}
			if (!Current() || LocalPlayerHookDetourAddress == 0)
			{
				return;
			}
			if (_waypointAddress == 0)
			{
				await InitializeWaypoint();
			}
			if (!Current())
			{
				return;
			}
			checked
			{
				if (NavigationHudDetourAddress == 0)
				{
					Mem mem = MA_FH5Trainer.Resources.Memory.GetInstance();
					ReadOnlyGameMemory reader = new ReadOnlyGameMemory(pid);
					try
					{
						ulong image = (ulong)mem.MProc.Process.MainModule.BaseAddress;
						ulong num = await Task.Run(() => NavigationRouteReader.FindHudHookWithDiagnostics(reader.Read, image, delegate(HudDiscoveryReport report)
						{
							GameDiagnostics.Publish("teleport.hud.discovery.detail", new
							{
								pid = pid,
								image = $"0x{image:X}",
								result = report
							});
						}, () => Marshal.GetLastPInvokeError()));
						if (!Current())
						{
							return;
						}
						_navigationHudAddress = (nuint)num;
						GameDiagnostics.Publish("teleport.hud.discovery", new
						{
							pid = pid,
							image = $"0x{image:X}",
							source = $"0x{num:X}"
						});
						if (_navigationHudAddress != 0)
						{
							nuint num2 = mem.CreateDetour(_navigationHudAddress, WaypointCode.BuildHudCapture(), 6, null, 0, 4096u, makeDetour: true, pid);
							if (!Current())
							{
								return;
							}
							if (num2 != 0)
							{
								NavigationHudDetourAddress = num2;
							}
						}
					}
					finally
					{
						if (reader != null)
						{
							((IDisposable)reader).Dispose();
						}
					}
				}
				if (!Current())
				{
					return;
				}
				if (WaypointDetourAddress == 0)
				{
					WaypointDetourAddress = Imps.VirtualAllocEx(MA_FH5Trainer.Resources.Memory.GetInstance().MProc.Handle, 0u, 4096u, 12288u, 4u);
				}
			}
			if (WaypointDetourAddress != 0)
			{
				Mem instance = MA_FH5Trainer.Resources.Memory.GetInstance();
				bool flag = instance.WriteMemory(checked(LocalPlayerHookDetourAddress + 544), (ulong)WaypointDetourAddress, removeWriteProtection: true);
				if (NavigationHudDetourAddress != 0)
				{
					flag = instance.WriteMemory(checked(NavigationHudDetourAddress + 72), (ulong)WaypointDetourAddress, removeWriteProtection: true) && flag;
				}
				GameDiagnostics.Publish("teleport.control.ready", new
				{
					pid = pid,
					linked = flag,
					engine = (_waypointAddress != 0),
					hud = (NavigationHudDetourAddress != 0),
					control = $"0x{WaypointDetourAddress:X}"
				});
				if (!flag)
				{
					WaypointDetourAddress = 0u;
				}
			}
			bool Current()
			{
				if (MA_FH5Trainer.Resources.Memory.GetInstance().MProc.ProcessId == pid)
				{
					return Volatile.Read(ref _processEpoch) == epoch;
				}
				return false;
			}
		}
		finally
		{
			_waypointInit.Release();
		}
	}

	private async Task InitializeWaypoint()
	{
		int pid = MA_FH5Trainer.Resources.Memory.GetInstance().MProc.ProcessId;
		int epoch = Volatile.Read(ref _processEpoch);
		nuint source = await CheatsUtilities.SmartAobScan("0F 10 97 30 02 00 00 0F 28 ? 0F C2 ? 00 0F 50");
		if (!Current())
		{
			return;
		}
		if (source != 0)
		{
			if (LocalPlayerHookDetourAddress == 0)
			{
				await CheatLocalPlayer();
			}
			if (LocalPlayerHookDetourAddress == 0 || !Current())
			{
				return;
			}
			using ReadOnlyGameMemory readOnlyGameMemory = new ReadOnlyGameMemory(pid);
			if (!WaypointCode.IsCaptureSite(readOnlyGameMemory.Read(source, 16)))
			{
				GameDiagnostics.Publish("teleport.engine.discovery", new
				{
					pid = pid,
					reason = "instruction_mismatch"
				});
				return;
			}
			nuint num = MA_FH5Trainer.Resources.Memory.GetInstance().CreateDetour(source, WaypointCode.BuildCapture(), 7, null, 0, 4096u, makeDetour: true, pid);
			if (Current())
			{
				if (num != 0)
				{
					_waypointAddress = source;
					WaypointDetourAddress = num;
				}
				GameDiagnostics.Publish("teleport.engine.discovery", new
				{
					pid = pid,
					source = $"0x{source:X}",
					installed = (num != 0)
				});
			}
			return;
		}
		GameDiagnostics.Publish("teleport.engine.discovery", new
		{
			pid = pid,
			reason = "not_ready_or_not_found"
		});
		bool Current()
		{
			if (MA_FH5Trainer.Resources.Memory.GetInstance().MProc.ProcessId == pid)
			{
				return Volatile.Read(ref _processEpoch) == epoch;
			}
			return false;
		}
	}

	public async Task CheatFreezeAi()
	{
		_freezeAiAddress = 0u;
		FreezeAiDetourAddress = 0u;
		_freezeAiAddress = await CheatsUtilities.SmartAobScan("F3 0F ? ? ? ? ? ? F3 0F ? ? F3 0F ? ? 0F 57 ? F3 0F ? ? ? ? ? ? F3 0F ? ? C3");
		if (_freezeAiAddress != 0)
		{
			if (LocalPlayerHookDetourAddress == 0)
			{
				await CheatLocalPlayer();
			}
			if (LocalPlayerHookDetourAddress != 0)
			{
				byte[] bytes = BitConverter.GetBytes(checked(LocalPlayerHookDetourAddress + 521));
				byte[] obj = new byte[74]
				{
					128, 61, 72, 0, 0, 0, 1, 117, 57, 86,
					72, 190, 0, 0, 0, 0, 0, 0, 0, 0,
					72, 139, 54, 72, 141, 182, 112, 5, 0, 0,
					72, 57, 206, 116, 30, 199, 129, 176, 250, 255,
					255, 0, 0, 0, 0, 199, 129, 180, 250, 255,
					255, 0, 0, 0, 0, 199, 129, 184, 250, 255,
					255, 0, 0, 0, 0, 94, 243, 15, 88, 129,
					84, 1, 0, 0
				};
				obj[12] = bytes[0];
				obj[13] = bytes[1];
				obj[14] = bytes[2];
				obj[15] = bytes[3];
				obj[16] = bytes[4];
				obj[17] = bytes[5];
				obj[18] = bytes[6];
				obj[19] = bytes[7];
				byte[] newBytes = obj;
				FreezeAiDetourAddress = MA_FH5Trainer.Resources.Memory.GetInstance().CreateDetour(_freezeAiAddress, newBytes, 8);
			}
		}
		else
		{
			CheatsUtilities.ShowError("Freeze Ai", "F3 0F ? ? ? ? ? ? F3 0F ? ? F3 0F ? ? 0F 57 ? F3 0F ? ? ? ? ? ? F3 0F ? ? C3");
		}
	}

	public Task<string> TeleportOnce(int pid, Pose? pose, Func<Pose?>? refreshPose = null)
	{
		Pose pose2 = pose;
		Func<Pose?> refreshPose2 = refreshPose;
		return Task.Run(() => TeleportCore(pid, pose2, null, refreshPose2));
	}

	public Task<string> TeleportToCrate(int pid, Pose? pose, Crate crate)
	{
		Pose pose2 = pose;
		Crate crate2 = crate;
		return Task.Run(() => TeleportCore(pid, pose2, crate2));
	}

	private async Task<string> TeleportCore(int pid, Pose? pose, Crate? crate, Func<Pose?>? refreshPose = null)
	{
		if (!(await _teleportFlight.WaitAsync(0)))
		{
			return "已有瞬移正在执行，请稍候";
		}
		ulong control;
		ReadOnlyGameMemory reader;
		Mem mem;
		checked
		{
			try
			{
				if (MA_FH5Trainer.Resources.Memory.GetInstance().MProc.ProcessId != pid)
				{
					return "游戏连接已变化，请重新读取车包";
				}
				StartupDiagnostics.Stage("teleport.initialize.begin", $"pid={pid}; target={((crate == null) ? "navigation" : "crate")}");
				await CheatWaypoint();
				if (MA_FH5Trainer.Resources.Memory.GetInstance().MProc.ProcessId != pid)
				{
					return "游戏连接已变化，请重新操作";
				}
				StartupDiagnostics.Stage("teleport.initialize.end", $"waypoint={WaypointDetourAddress != 0}; player={LocalPlayerHookDetourAddress != 0}; hud={NavigationHudDetourAddress != 0}");
				if (WaypointDetourAddress == 0 || LocalPlayerHookDetourAddress == 0)
				{
					return "瞬移初始化失败，请检查游戏连接";
				}
				control = WaypointDetourAddress;
				ulong slot = unchecked((ulong)LocalPlayerHookDetourAddress) + 521uL;
				reader = new ReadOnlyGameMemory(pid);
				try
				{
					mem = MA_FH5Trainer.Resources.Memory.GetInstance();
					NavigationDestination destination = null;
					string navigationSource = "unavailable";
					if (crate == null)
					{
						byte[] array = reader.Read(control + 260, 4);
						if (array.Length != 4)
						{
							return "无法读取导航采样状态，请检查游戏连接";
						}
						uint baseline = BitConverter.ToUInt32(array);
						if (!mem.WriteMemory(WaypointDetourAddress + 258, (byte)0, removeWriteProtection: true))
						{
							return "无法请求实时导航采样，请检查授权和游戏连接";
						}
						bool hudAvailable = NavigationHudDetourAddress != 0 && mem.WriteMemory(NavigationHudDetourAddress + 64, 0uL);
						ulong image = (ulong)mem.MProc.Process.MainModule.BaseAddress;
						ulong lastHud = 0uL;
						NavigationRouteReport lastRouteReport = null;
						for (int k = 0; k < 100; k++)
						{
							if (!reader.Alive)
							{
								break;
							}
							ulong num = (hudAvailable ? reader.U64(unchecked((ulong)NavigationHudDetourAddress) + 64uL) : 0);
							if (num != 0L)
							{
								lastHud = num;
							}
							if (num != 0L)
							{
								destination = NavigationRouteReader.ReadWithDiagnostics(reader.Read, image, num, delegate(NavigationRouteReport report)
								{
									lastRouteReport = report;
								});
								if (destination != null)
								{
									navigationSource = "hud";
									break;
								}
							}
							destination = NavigationRouteReader.ReadCapturedWaypoint(reader.Read, control, baseline);
							if (destination != null)
							{
								navigationSource = "fresh-engine-capture";
								break;
							}
							await Task.Delay(10);
						}
						StartupDiagnostics.Stage("teleport.navigation.sample", $"source={navigationSource}; hudAvailable={hudAvailable}");
						GameDiagnostics.Publish("teleport.hud.sample", new
						{
							pid = pid,
							hudAvailable = hudAvailable,
							lastHud = $"0x{lastHud:X}",
							routeValidation = lastRouteReport,
							graph = ((lastHud != 0L) ? NavigationRouteReader.Describe(reader.Read, lastHud) : null)
						});
						if (destination == null)
						{
							return "未读取到当前有效导航终点；PK 请等待终点生成，自由模式请设置导航点";
						}
					}
					HashSet<ulong> vehicles = new HashSet<ulong>();
					for (int k = 0; k < 20; k++)
					{
						if (!reader.Alive)
						{
							break;
						}
						ulong num2 = reader.U64(slot);
						if (num2 != 0L)
						{
							vehicles.Add(num2);
						}
						await Task.Delay(6);
					}
					if (refreshPose != null)
					{
						pose = refreshPose();
					}
					StartupDiagnostics.Stage("teleport.player.sample", $"candidates={vehicles.Count}; telemetry={pose != null}");
					bool flag = ((crate == null) ? TeleportRequest.QueuePosition(reader.Read, Write, control, vehicles.ToArray(), pose, destination.X, destination.Y, destination.Z) : TeleportRequest.QueueCrate(reader.Read, Write, control, vehicles.ToArray(), pose, crate, new CarPackReader(reader).ReadCrate));
					StartupDiagnostics.Stage("teleport.request.queued", $"accepted={flag}; target=0x{reader.U64(control + 288):X}; destination={((destination == null) ? "crate" : $"({destination.X:R},{destination.Y:R},{destination.Z:R})")}");
					if (!flag)
					{
						return (crate == null) ? "已读取导航终点，但本车识别未通过；请确认 Data Out 已连接并返回驾驶画面" : "车包已变化或本车未就绪；请确认已落地驾驶，必要时开启 Data Out 后重试";
					}
					ulong hudControl = NavigationHudDetourAddress;
					bool allowHudFallback = crate == null && navigationSource == "hud" && hudControl != 0L && reader.U64(hudControl + 72) == control;
					byte[] hudSequence = (allowHudFallback ? reader.Read(hudControl + 80, 4) : Array.Empty<byte>());
					bool fallback = false;
					for (int k = 0; k < ((crate != null) ? 1000 : (allowHudFallback ? 100 : 40)); k++)
					{
						if (!reader.Alive)
						{
							break;
						}
						if (MA_FH5Trainer.Resources.Memory.GetInstance().MProc.ProcessId != pid)
						{
							break;
						}
						await Task.Delay(15);
						byte[] array2 = reader.Read(control + 257, 1);
						if (array2.Length == 1 && array2[0] == 0)
						{
							StartupDiagnostics.Stage("teleport.request.consumed", $"consumer={ReadByte(329)}; observed=0x{reader.U64(control + 320):X}");
							return await ConfirmTeleportArrival(reader, control, pid, crate != null);
						}
						if (allowHudFallback && !fallback && k >= 11 && hudSequence.Length == 4)
						{
							byte[] array3 = reader.Read(hudControl + 80, 4);
							if (array3.Length == 4 && !array3.SequenceEqual(hudSequence) && TeleportRequest.TryHudFallback(reader.Read, Write, control))
							{
								fallback = true;
								StartupDiagnostics.Stage("teleport.request.hudFallback", $"observed=0x{reader.U64(control + 320):X}; hudSequence={BitConverter.ToUInt32(array3)}");
							}
						}
					}
					StartupDiagnostics.Stage("teleport.request.timeout", $"phase={ReadByte(328)}; pending={ReadByte(257)}; observed=0x{reader.U64(control + 320):X}; target=0x{reader.U64(control + 288):X}; hudFallback={fallback}; engineSequence={reader.U64(control + 260)}");
					Write(control + 256, new byte[1]);
					Write(control + 257, new byte[1]);
					return (crate == null) ? "车辆更新尚未就绪，请返回游戏后按 F10 重试" : "车辆更新未就绪，已取消本次请求；返回游戏驾驶画面后重试";
				}
				finally
				{
					if (reader != null)
					{
						((IDisposable)reader).Dispose();
					}
				}
			}
			finally
			{
				_teleportFlight.Release();
			}
		}
		int ReadByte(int offset)
		{
			byte[] array4 = reader.Read(checked(control + (ulong)offset), 1);
			if (array4.Length != 1)
			{
				return -1;
			}
			return array4[0];
		}
		bool Write(ulong address, byte[] bytes)
		{
			if (reader.Alive && mem.MProc.ProcessId == pid)
			{
				return mem.WriteArrayMemory(checked((nuint)address), bytes, removeWriteProtection: false);
			}
			return false;
		}
	}

	private static async Task<string> ConfirmTeleportArrival(ReadOnlyGameMemory reader, ulong control, int pid, bool crate)
	{
		checked
		{
			ulong target = reader.U64(control + 288);
			byte[] array = reader.Read(control + 304, 12);
			if (target < 65536 || array.Length != 12)
			{
				return "瞬移请求已处理，但无法校验车辆位置";
			}
			float x = BitConverter.ToSingle(array);
			float y = BitConverter.ToSingle(array, 4);
			float z = BitConverter.ToSingle(array, 8);
			TeleportArrivalTracker arrival = new TeleportArrivalTracker(x, y, z);
			Stopwatch clock = Stopwatch.StartNew();
			byte[] actual = Array.Empty<byte>();
			while (clock.Elapsed.TotalSeconds < 1.2 && reader.Alive && MA_FH5Trainer.Resources.Memory.GetInstance().MProc.ProcessId == pid)
			{
				if (reader.U64(control + 288) != target)
				{
					return "瞬移校验中车辆对象已变化，请重新操作";
				}
				actual = reader.Read(target + 80, 12);
				if (arrival.Observe(actual, clock.Elapsed.TotalSeconds))
				{
					StartupDiagnostics.Stage("teleport.arrival", $"confirmed=True; distance={arrival.LastHorizontalError:0.00}; target=({x:R},{y:R},{z:R})");
					return crate ? "已确认瞬移到车辆位置" : "已确认瞬移到导航点";
				}
				await Task.Delay(25);
			}
			string value = ((actual.Length == 12) ? $"({BitConverter.ToSingle(actual):R},{BitConverter.ToSingle(actual, 4):R},{BitConverter.ToSingle(actual, 8):R})" : "unavailable");
			StartupDiagnostics.Stage("teleport.arrival", $"confirmed=False; distance={arrival.LastHorizontalError:0.00}; target=({x:R},{y:R},{z:R}); actual={value}");
			return "瞬移请求已处理，但车辆未保持在目标位置，请提供本次日志";
		}
	}

	public async Task CheatNoWaterDrag()
	{
		_noWaterDragAddress = 0u;
		NoWaterDragDetourAddress = 0u;
		_noWaterDragAddress = await CheatsUtilities.SmartAobScan("48 8B ? F3 0F ? ? ? 53 55");
		if (_noWaterDragAddress != 0)
		{
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress <= 3)
			{
				await MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().DisableCrcChecks();
			}
			if (MA_FH5Trainer.Resources.Cheats.GetClass<Bypass>().CallAddress > 3)
			{
				byte[] newBytes = new byte[18]
				{
					128, 61, 16, 0, 0, 0, 1, 117, 1, 195,
					72, 139, 196, 243, 15, 17, 72, 16
				};
				NoWaterDragDetourAddress = MA_FH5Trainer.Resources.Memory.GetInstance().CreateDetour(_noWaterDragAddress, newBytes, 8);
			}
		}
		else
		{
			CheatsUtilities.ShowError("No water drag", "48 8B ? F3 0F ? ? ? 53 55");
		}
	}

	public async Task CheatNoClip()
	{
		await _noClipInit.WaitAsync();
		try
		{
			if (NoClipDetourAddress != 0)
			{
				return;
			}
			Mem mem = MA_FH5Trainer.Resources.Memory.GetInstance();
			int pid = mem.MProc.ProcessId;
			int epoch = Volatile.Read(ref _processEpoch);
			if (_noClipContacts.Length != 0)
			{
				CheatsUtilities.ShowError("No clip incomplete initialization; restart game", "48 8B C4 4C 89 48 20 56 41 55 41 57 48 81 EC 00 01 00 00");
				return;
			}
			nuint anchor = await CheatsUtilities.SmartAobScan("48 8B C4 4C 89 48 20 56 41 55 41 57 48 81 EC 00 01 00 00");
			if (!Current())
			{
				return;
			}
			using (ReadOnlyGameMemory reader = new ReadOnlyGameMemory(pid))
			{
				if (anchor == 0 || !VehicleContactFilterCode.ValidateSolver(reader.Read(anchor, 2688)))
				{
					CheatsUtilities.ShowError("No clip contact layout", "48 8B C4 4C 89 48 20 56 41 55 41 57 48 81 EC 00 01 00 00");
					return;
				}
				if (LocalPlayerHookDetourAddress == 0)
				{
					await CheatLocalPlayer();
				}
				if (!Current() || LocalPlayerHookDetourAddress == 0)
				{
					return;
				}
				List<ContactPatch> list = new List<ContactPatch>();
				nuint num = 0u;
				(int, int, int)[] points = VehicleContactFilterCode.Points;
				for (int i = 0; i < points.Length; i++)
				{
					(int, int, int) tuple = points[i];
					if (!Current())
					{
						return;
					}
					checked
					{
						nuint num2 = anchor + (nuint)tuple.Item1;
						byte[] array = VehicleContactFilterCode.Build(unchecked((ulong)LocalPlayerHookDetourAddress) + 521uL, anchor + (ulong)tuple.Item2, tuple.Item3, num);
						nuint num3 = mem.CreateDetour(num2, array, 5, VehicleContactFilterCode.ControlBlock(), 1024 - array.Length - 5, 4096u, makeDetour: true, pid);
						if (!Current())
						{
							return;
						}
						if (num3 == 0)
						{
							GameDiagnostics.Publish("control.noclip.incomplete", new
							{
								pid = pid,
								installed = list.Count
							});
							return;
						}
						if (num == 0)
						{
							num = num3 + 1024;
						}
						list.Add(new ContactPatch(num2, num3, tuple.Item3));
						_noClipContacts = list.ToArray();
					}
				}
				NoClipDetourAddress = list[0].Cave;
				GameDiagnostics.Publish("control.noclip.ready", new
				{
					pid = pid,
					installed = true,
					perContactFilter = true,
					preserveGroundAndRamps = true,
					hookCount = list.Count
				});
			}
			bool Current()
			{
				if (mem.MProc.ProcessId == pid)
				{
					return Volatile.Read(ref _processEpoch) == epoch;
				}
				return false;
			}
		}
		finally
		{
			_noClipInit.Release();
		}
	}

	internal object NoClipDiagnostics(ReadOnlyGameMemory reader)
	{
		ReadOnlyGameMemory reader2 = reader;
		checked
		{
			return new
			{
				active = (NoClipDetourAddress != 0 && reader2.Read(unchecked((ulong)NoClipDetourAddress) + 1024uL, 1).FirstOrDefault() == 1),
				contacts = _noClipContacts.Select((ContactPatch p) => new
				{
					Kind = p.Kind,
					examined = reader2.U64(unchecked((ulong)p.Cave) + 1040uL),
					skipped = reader2.U64(unchecked((ulong)p.Cave) + 1048uL),
					normal = (from b in reader2.Read(unchecked((ulong)p.Cave) + 1104uL, 12).Chunk(4)
						where b.Length == 4
						select b).Select(delegate(byte[] b)
					{
						float num = BitConverter.ToSingle(b);
						return (!float.IsFinite(num)) ? null : new float?(num);
					}).ToArray()
				}).ToArray()
			};
		}
	}

	public void Cleanup()
	{
		Mem instance = MA_FH5Trainer.Resources.Memory.GetInstance();
		if (_navigationHudAddress != 0 && NavigationHudDetourAddress != 0)
		{
			instance.WriteArrayMemory(_navigationHudAddress, new int[6] { 72, 139, 249, 15, 87, 192 });
			CheatsUtilities.Free(NavigationHudDetourAddress);
		}
		if (AccelDetourAddress != 0)
		{
			instance.WriteArrayMemory(_accelAddress, new byte[5] { 243, 15, 16, 93, 12 });
			CheatsUtilities.Free(AccelDetourAddress);
		}
		if (GravityDetourAddress != 0)
		{
			instance.WriteArrayMemory(_gravityAddress, new byte[5] { 243, 15, 89, 75, 8 });
			CheatsUtilities.Free(GravityDetourAddress);
		}
		if (_waypointAddress != 0)
		{
			if (LocalPlayerHookDetourAddress != 0)
			{
				instance.WriteMemory(checked(LocalPlayerHookDetourAddress + 544), 0uL);
			}
			instance.WriteArrayMemory(_waypointAddress, new byte[7] { 15, 16, 151, 48, 2, 0, 0 });
			CheatsUtilities.Free(WaypointDetourAddress);
		}
		if (_freezeAiAddress != 0)
		{
			instance.WriteArrayMemory(_freezeAiAddress, new byte[8] { 243, 15, 88, 129, 84, 1, 0, 0 });
			CheatsUtilities.Free(FreezeAiDetourAddress);
		}
		if (_noWaterDragAddress != 0)
		{
			instance.WriteArrayMemory(_noWaterDragAddress, new byte[8] { 72, 139, 196, 243, 15, 17, 72, 16 });
			CheatsUtilities.Free(NoWaterDragDetourAddress);
		}
		ContactPatch[] noClipContacts = _noClipContacts;
		foreach (ContactPatch contactPatch in noClipContacts)
		{
			instance.WriteArrayMemory(contactPatch.Source, VehicleContactFilterCode.Original(contactPatch.Kind));
		}
		if (LocalPlayerHookDetourAddress != 0)
		{
			instance.WriteArrayMemory(_localPlayerHookAddress, new byte[5] { 243, 15, 16, 79, 36 });
			CheatsUtilities.Free(LocalPlayerHookDetourAddress);
		}
	}

	public void Reset()
	{
		Interlocked.Increment(ref _processEpoch);
		DiagnosticCountersInstalled = false;
		_noClipContacts = Array.Empty<ContactPatch>();
		foreach (FieldInfo item in from f in typeof(CarCheats).GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
			where f.FieldType == typeof(nuint)
			select f)
		{
			item.SetValue(this, UIntPtr.Zero);
		}
	}

	public void Revert()
	{
		Mem instance = MA_FH5Trainer.Resources.Memory.GetInstance();
		if (_navigationHudAddress != 0 && NavigationHudDetourAddress != 0)
		{
			instance.WriteArrayMemory(_navigationHudAddress, new int[6] { 72, 139, 249, 15, 87, 192 });
		}
		if (AccelDetourAddress != 0)
		{
			instance.WriteArrayMemory(_accelAddress, new byte[5] { 243, 15, 16, 93, 12 });
		}
		if (GravityDetourAddress != 0)
		{
			instance.WriteArrayMemory(_gravityAddress, new byte[5] { 243, 15, 89, 75, 8 });
		}
		if (_waypointAddress != 0)
		{
			instance.WriteArrayMemory(_waypointAddress, new byte[7] { 15, 16, 151, 48, 2, 0, 0 });
		}
		if (_freezeAiAddress != 0)
		{
			instance.WriteArrayMemory(_freezeAiAddress, new byte[8] { 243, 15, 88, 129, 84, 1, 0, 0 });
		}
		if (_noWaterDragAddress != 0)
		{
			instance.WriteArrayMemory(_noWaterDragAddress, new byte[8] { 72, 139, 196, 243, 15, 17, 72, 16 });
		}
		ContactPatch[] noClipContacts = _noClipContacts;
		foreach (ContactPatch contactPatch in noClipContacts)
		{
			instance.WriteArrayMemory(contactPatch.Source, VehicleContactFilterCode.Original(contactPatch.Kind));
		}
		if (LocalPlayerHookDetourAddress != 0)
		{
			instance.WriteArrayMemory(_localPlayerHookAddress, new byte[5] { 243, 15, 16, 79, 36 });
		}
	}

	public void Continue()
	{
		Mem instance = MA_FH5Trainer.Resources.Memory.GetInstance();
		if (_navigationHudAddress != 0 && NavigationHudDetourAddress != 0)
		{
			instance.WriteArrayMemory(_navigationHudAddress, CheatsUtilities.CalculateDetour(_navigationHudAddress, NavigationHudDetourAddress, 6));
		}
		if (AccelDetourAddress != 0)
		{
			instance.WriteArrayMemory(_accelAddress, CheatsUtilities.CalculateDetour(_accelAddress, AccelDetourAddress, 5));
		}
		if (GravityDetourAddress != 0)
		{
			instance.WriteArrayMemory(_gravityAddress, CheatsUtilities.CalculateDetour(_gravityAddress, GravityDetourAddress, 5));
		}
		if (_waypointAddress != 0)
		{
			instance.WriteArrayMemory(_waypointAddress, CheatsUtilities.CalculateDetour(_waypointAddress, WaypointDetourAddress, 7));
		}
		if (_freezeAiAddress != 0)
		{
			instance.WriteArrayMemory(_freezeAiAddress, CheatsUtilities.CalculateDetour(_freezeAiAddress, FreezeAiDetourAddress, 8));
		}
		if (_noWaterDragAddress != 0)
		{
			instance.WriteArrayMemory(_noWaterDragAddress, CheatsUtilities.CalculateDetour(_noWaterDragAddress, NoWaterDragDetourAddress, 7));
		}
		ContactPatch[] noClipContacts = _noClipContacts;
		foreach (ContactPatch contactPatch in noClipContacts)
		{
			instance.WriteArrayMemory(contactPatch.Source, CheatsUtilities.CalculateDetour(contactPatch.Source, contactPatch.Cave, 5));
		}
		if (LocalPlayerHookDetourAddress != 0)
		{
			instance.WriteArrayMemory(_localPlayerHookAddress, CheatsUtilities.CalculateDetour(_localPlayerHookAddress, LocalPlayerHookDetourAddress, 5));
		}
	}
}
