using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using MA_FH5Trainer.CarPack;
using MA_FH5Trainer.Cheats.ForzaHorizon5;
using MA_FH5Trainer.Resources;
using MA_FH5Trainer.Resources.Keybinds;
using MA_FH5Trainer.Views.Windows;
using Microsoft.Win32.SafeHandles;

namespace MA_FH5Trainer.Diagnostics;

internal static class XboxDiagnosticRuntime
{
	private sealed record VehicleSample(string pointer, float?[] velocity, float?[] position, double? horizontalSpeedKmh);

	private static int _generation;

	public static void Start(int pid, string platform, CarCheats controls)
	{
		string platform2 = platform;
		CarCheats controls2 = controls;
		if (!GameDiagnostics.Enabled)
		{
			return;
		}
		int generation = Interlocked.Increment(ref _generation);
		checked
		{
			Task.Run(async delegate
			{
				try
				{
					using Process process = Process.GetProcessById(pid);
					ReadOnlyGameMemory memory = new ReadOnlyGameMemory(pid);
					try
					{
						ProcessModule mainModule = process.MainModule;
						ulong num = (ulong)(mainModule?.BaseAddress ?? 0);
						string text = mainModule?.FileName ?? "";
						string fileVersion = null;
						string productVersion = null;
						int metadataError = 0;
						try
						{
							FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(text);
							fileVersion = versionInfo.FileVersion;
							productVersion = versionInfo.ProductVersion;
						}
						catch (Exception ex)
						{
							metadataError = ex.HResult;
						}
						GameDiagnosticBuildInfo gameDiagnosticBuildInfo = GameDiagnosticBuildInfo.Parse(memory.Read(num, 4096));
						uint length = 0u;
						int packageFullName = GetPackageFullName(memory.Handle, ref length, null);
						string packageFullName2 = null;
						if (packageFullName == 122 && length != 0 && length < 32768)
						{
							StringBuilder stringBuilder = new StringBuilder((int)length);
							packageFullName = GetPackageFullName(memory.Handle, ref length, stringBuilder);
							if (packageFullName == 0)
							{
								packageFullName2 = stringBuilder.ToString();
							}
						}
						GameDiagnostics.Publish("game.build", new
						{
							pid = pid,
							platform = platform2,
							module = mainModule?.ModuleName,
							image = $"0x{num:X}",
							moduleSize = mainModule?.ModuleMemorySize,
							fileVersion = fileVersion,
							productVersion = productVersion,
							metadataError = metadataError,
							packageFullName = packageFullName2,
							packageError = packageFullName,
							packageDirectory = Path.GetFileName(Path.GetDirectoryName(text)),
							pe = gameDiagnosticBuildInfo,
							steamHudIdentityMatches = (gameDiagnosticBuildInfo.Valid && NavigationRouteReader.IsSupportedSteamIdentity(gameDiagnosticBuildInfo.Timestamp, gameDiagnosticBuildInfo.ImageSize))
						});
						ulong previousHook = 0uL;
						uint previousSpeed = 0u;
						uint previousBrake = 0u;
						int tick = 0;
						double previousSampleMs = 0.0;
						VehicleSample previousVehicle = null;
						GameDiagnosticPulseTracker.Reset();
						unchecked
						{
							while (memory.Alive && generation == Volatile.Read(ref _generation))
							{
								ulong num2 = controls2.LocalPlayerHookDetourAddress;
								GameDiagnosticControlInfo gameDiagnosticControlInfo;
								uint speedExecutedSinceLastSample;
								uint brakeExecutedSinceLastSample;
								Pose playerPose;
								double nowMs;
								VehicleSample vehicleSample;
								double? elapsedMs;
								double? obj;
								if (num2 != 0L)
								{
									gameDiagnosticControlInfo = GameDiagnosticControlInfo.Parse(memory.Read(num2, 632));
									if (previousHook != num2)
									{
										uint num3;
										previousBrake = (num3 = 0u);
										previousSpeed = num3;
										previousHook = num2;
									}
									speedExecutedSinceLastSample = gameDiagnosticControlInfo.SpeedConsumed - previousSpeed;
									brakeExecutedSinceLastSample = gameDiagnosticControlInfo.BrakeConsumed - previousBrake;
									previousSpeed = gameDiagnosticControlInfo.SpeedConsumed;
									previousBrake = gameDiagnosticControlInfo.BrakeConsumed;
									MainWindow instance = MainWindow.Instance;
									playerPose = ((instance != null && instance.ViewModel.TargetPid == pid) ? instance.PlayerPose : null);
									nowMs = GameDiagnosticPulseMetrics.NowMs;
									vehicleSample = Vehicle(gameDiagnosticControlInfo.LocalPlayer);
									elapsedMs = ((previousSampleMs > 0.0) ? new double?(nowMs - previousSampleMs) : null);
									if (previousVehicle?.pointer == vehicleSample?.pointer)
									{
										double? num4 = previousVehicle?.horizontalSpeedKmh;
										if (num4.HasValue)
										{
											double valueOrDefault = num4.GetValueOrDefault();
											num4 = vehicleSample?.horizontalSpeedKmh;
											if (num4.HasValue)
											{
												double valueOrDefault2 = num4.GetValueOrDefault();
												obj = valueOrDefault2 - valueOrDefault;
												goto IL_03a0;
											}
										}
									}
									obj = null;
									goto IL_03a0;
								}
								if (tick % 5 == 0)
								{
									GameDiagnostics.Publish("control.execution", new
									{
										pid = pid,
										hook = "0x0",
										state = "waiting_for_local_player_hook",
										countersInstalled = false
									});
								}
								goto IL_0473;
								IL_03a0:
								double? deltaKmh = obj;
								GameDiagnostics.Publish("control.execution", new
								{
									pid = pid,
									hook = $"0x{num2:X}",
									countersInstalled = controls2.DiagnosticCountersInstalled,
									state = gameDiagnosticControlInfo,
									speedExecutedSinceLastSample = speedExecutedSinceLastSample,
									brakeExecutedSinceLastSample = brakeExecutedSinceLastSample,
									playerPose = playerPose,
									speedVehicle = Vehicle(gameDiagnosticControlInfo.SpeedConsumer),
									brakeVehicle = Vehicle(gameDiagnosticControlInfo.BrakeConsumer),
									capturedVehicle = vehicleSample,
									sampleMs = nowMs,
									elapsedMs = elapsedMs,
									deltaKmh = deltaKmh,
									heldKeys = HotkeysManager.DiagnosticHeldState(pid),
									pulseTiming = GameDiagnosticPulseTracker.Capture(nowMs),
									interpretation = "budget zero can mean consumed; counter hit does not prove velocity retained; independent non-atomic observations"
								});
								previousSampleMs = nowMs;
								previousVehicle = vehicleSample;
								goto IL_0473;
								IL_0473:
								if (controls2.NoClipDetourAddress != 0)
								{
									GameDiagnostics.Publish("control.noclip.state", new
									{
										pid = pid,
										state = controls2.NoClipDiagnostics(memory)
									});
								}
								ulong num5 = MA_FH5Trainer.Resources.Cheats.GetClass<EnvironmentCheats>().TimeDetourAddress;
								byte[] bytes;
								if (num5 != 0L)
								{
									bytes = memory.Read(checked(num5 + 256), 24);
									if (bytes.Length == 24)
									{
										GameDiagnostics.Publish("control.clock.state", new
										{
											pid = pid,
											enabled = (bytes[0] == 1),
											desired = ReadSeconds(4),
											incoming = ReadSeconds(8),
											clockObject = $"0x{BitConverter.ToUInt64(bytes, 16):X}"
										});
									}
								}
								if (checked(tick++) % 5 == 0)
								{
									GameDiagnostics.Flush(pid);
								}
								await Task.Delay(1000);
								float? ReadSeconds(int offset)
								{
									float num6 = BitConverter.ToSingle(bytes, offset);
									if (!float.IsFinite(num6))
									{
										return null;
									}
									return num6;
								}
							}
							if (GetExitCodeProcess(memory.Handle, out var code))
							{
								GameDiagnostics.Publish("game.observer.end", new
								{
									pid = pid,
									reason = ((code == 259) ? "observer_replaced" : "process_exited"),
									exitCode = $"0x{code:X8}"
								});
							}
							GameDiagnostics.Flush(pid);
						}
					}
					finally
					{
						if (memory != null)
						{
							((IDisposable)memory).Dispose();
						}
					}
					VehicleSample? Vehicle(string pointer)
					{
						if (!ulong.TryParse(pointer.AsSpan(Math.Min(2, pointer.Length)), NumberStyles.HexNumber, null, out var value) || value == 0L)
						{
							return null;
						}
						float?[] array = V(32);
						double? obj2;
						if (array.Length >= 3)
						{
							float? num7 = array[0];
							if (num7.HasValue)
							{
								float valueOrDefault3 = num7.GetValueOrDefault();
								num7 = array[2];
								if (num7.HasValue)
								{
									float valueOrDefault4 = num7.GetValueOrDefault();
									obj2 = Math.Sqrt((double)valueOrDefault3 * (double)valueOrDefault3 + (double)valueOrDefault4 * (double)valueOrDefault4) * 3.6;
									goto IL_00a5;
								}
							}
						}
						obj2 = null;
						goto IL_00a5;
						IL_00a5:
						double? horizontalSpeedKmh = obj2;
						return new VehicleSample(pointer, array, V(80), horizontalSpeedKmh);
						float?[] V(int offset)
						{
							byte[] bytes2 = memory.Read(value + (ulong)offset, 16);
							if (bytes2.Length != 16)
							{
								return Array.Empty<float?>();
							}
							return Enumerable.Range(0, 4).Select(delegate(int i)
							{
								float num8 = BitConverter.ToSingle(bytes2, i * 4);
								return (!float.IsFinite(num8)) ? null : new float?(num8);
							}).ToArray();
						}
					}
				}
				catch (Exception ex2)
				{
					GameDiagnostics.Publish("game.diagnostic_reader_failed", new
					{
						pid = pid,
						type = ex2.GetType().Name,
						hresult = ex2.HResult
					});
				}
			});
		}
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
	private static extern int GetPackageFullName(SafeProcessHandle process, ref uint length, StringBuilder? name);

	[DllImport("kernel32.dll")]
	private static extern bool GetExitCodeProcess(SafeProcessHandle process, out uint code);
}
