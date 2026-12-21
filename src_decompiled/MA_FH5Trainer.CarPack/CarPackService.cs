using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using MA_FH5Trainer.Diagnostics;

namespace MA_FH5Trainer.CarPack;

internal sealed class CarPackService : IDisposable
{
	private readonly CancellationTokenSource _stop = new CancellationTokenSource();

	private readonly Stopwatch _clock = Stopwatch.StartNew();

	private Task? _runner;

	private Task? _udp;

	private UdpClient? _client;

	private CarPackSnapshot _snapshot = new CarPackSnapshot(0, Array.Empty<Crate>(), Array.Empty<MapFrame>(), null, "正在自动读取车包…", "Data Out：127.0.0.1:8000", Scanning: false);

	private Pose? _pose;

	private double _poseAt;

	private string _udpMessage = "等待 Data Out：127.0.0.1:8000";

	private readonly MapRecoveryState _recovery = new MapRecoveryState();

	private int _disposed;

	private int _pickupRescanEpoch;

	public double Now => _clock.Elapsed.TotalSeconds;

	public double ViewportAspect => _recovery.Aspect;

	public int ViewportGeneration => _recovery.Generation;

	public CarPackSnapshot Snapshot => Volatile.Read(ref _snapshot);

	public bool SetViewport(int width, int height)
	{
		bool num = _recovery.UpdateWindow(width, height, Now);
		if (num)
		{
			GameDiagnostics.Publish("map.viewport.changed", new
			{
				width = width,
				height = height,
				windowAspect = ViewportAspect,
				generation = ViewportGeneration,
				revision = _recovery.Revision,
				renderPolicy = "fit-camera-viewport"
			});
		}
		return num;
	}

	public void Start(int port = 8000)
	{
		if (_runner == null)
		{
			_runner = Task.Run((Func<Task?>)Run);
			_udp = Task.Run(() => Receive(port));
		}
	}

	public void Rescan()
	{
		Interlocked.Increment(ref _pickupRescanEpoch);
		_recovery.Request(Now);
		GameDiagnostics.Publish("pickup.rescan.requested", new
		{
			pid = Snapshot.Pid,
			generation = _recovery.Revision
		});
	}

	private async Task Receive(int port)
	{
		try
		{
			_stop.Token.ThrowIfCancellationRequested();
			using UdpClient client = new UdpClient(new IPEndPoint(IPAddress.Loopback, port));
			_client = client;
			_stop.Token.ThrowIfCancellationRequested();
			_udpMessage = $"等待 Data Out：127.0.0.1:{port}";
			GameDiagnostics.Publish("telemetry.listen", new
			{
				port = port,
				loopbackOnly = true
			});
			while (!_stop.IsCancellationRequested)
			{
				UdpReceiveResult udpReceiveResult = await client.ReceiveAsync(_stop.Token);
				Pose pose = Geometry.Telemetry(udpReceiveResult.Buffer);
				string reason = ((pose == null) ? "packet_invalid_or_not_racing" : "packet_valid");
				GameDiagnostics.Count(0, "telemetry", reason, GameDiagnostics.NeedsSample(0, "telemetry", reason) ? new
				{
					bytes = udpReceiveResult.Buffer.Length,
					port = port
				} : null);
				if (pose != null)
				{
					Volatile.Write(ref _pose, pose);
					Volatile.Write(ref _poseAt, Now);
					_udpMessage = "Data Out 已连接";
				}
			}
		}
		catch (OperationCanceledException)
		{
		}
		catch (ObjectDisposedException) when (_stop.IsCancellationRequested)
		{
		}
		catch (SocketException ex3)
		{
			GameDiagnostics.Publish("telemetry.listen.failed", new
			{
				port = port,
				socketError = ex3.SocketErrorCode.ToString(),
				nativeError = ex3.NativeErrorCode
			});
			_udpMessage = $"Data Out 端口不可用：{ex3.SocketErrorCode}，修改上方端口后将自动重连";
		}
	}

	private async Task Run()
	{
		while (!_stop.IsCancellationRequested)
		{
			try
			{
				Process process = Process.GetProcessesByName("ForzaHorizon5").FirstOrDefault();
				if (process == null)
				{
					_snapshot = new CarPackSnapshot(0, Array.Empty<Crate>(), Array.Empty<MapFrame>(), null, "等待地平线5启动", _udpMessage, Scanning: false);
					await Task.Delay(1000, _stop.Token);
					continue;
				}
				using (process)
				{
					ReadOnlyGameMemory memory = new ReadOnlyGameMemory(process.Id);
					CancellationTokenSource gameStop;
					try
					{
						gameStop = CancellationTokenSource.CreateLinkedTokenSource(_stop.Token);
						try
						{
							CarPackReader reader = new CarPackReader(memory);
							ConcurrentDictionary<ulong, byte> anchors = new ConcurrentDictionary<ulong, byte>();
							ConcurrentDictionary<ulong, byte> cameras = new ConcurrentDictionary<ulong, byte>();
							GameDiagnostics.Publish("pickup.profile", new
							{
								pid = memory.Pid,
								profile = reader.DiagnosticProfile
							});
							ConcurrentDictionary<ulong, byte> seeds = new ConcurrentDictionary<ulong, byte>();
							ConcurrentDictionary<ulong, byte> cameraSeeds = new ConcurrentDictionary<ulong, byte>();
							long processStarted = 0L;
							try
							{
								processStarted = process.StartTime.ToUniversalTime().Ticks;
							}
							catch
							{
							}
							PickupSeedCache cache = new PickupSeedCache(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FH5Socks", "pickup-seeds.json"));
							PickupSeedSnapshot pickupSeedSnapshot = cache.Load(memory.Pid, processStarted);
							ulong[] seeds2 = pickupSeedSnapshot.Seeds;
							foreach (ulong key in seeds2)
							{
								seeds.TryAdd(key, 0);
							}
							PickupSearchPolicy policy = new PickupSearchPolicy(pickupSeedSnapshot.ExpectedCount, Now);
							PickupSearchRunner search = new PickupSearchRunner(policy);
							PickupReadableFallback readableFallback = new PickupReadableFallback();
							PickupScanResult residentSurvey = null;
							GameDiagnostics.Publish("pickup.seed_cache.load", new
							{
								pid = memory.Pid,
								Reason = pickupSeedSnapshot.Reason,
								hints = pickupSeedSnapshot.Seeds.Length,
								ExpectedCount = pickupSeedSnapshot.ExpectedCount,
								processIdentityKnown = (processStarted > 0)
							});
							int scanning = 0;
							object saveGate = new object();
							double lastSave = -100.0;
							string savedSignature = "";
							Task[] workers = new Task[4]
							{
								Task.Run((Func<Task?>)Pickups, gameStop.Token),
								Task.Run((Func<Task?>)Cameras, gameStop.Token),
								Task.Run((Func<Task?>)Nearby, gameStop.Token),
								Task.Run((Func<Task?>)Readables, gameStop.Token)
							};
							double lastCrates = -100.0;
							double lastDiagnostic = -100.0;
							int probeOffset = 0;
							Crate[] crates = Array.Empty<Crate>();
							try
							{
								while (memory.Alive && !_stop.IsCancellationRequested)
								{
									double now = Now;
									Task[] array = workers;
									foreach (Task task in array)
									{
										if (task.IsFaulted)
										{
											throw task.Exception.GetBaseException();
										}
									}
									if (now - lastCrates >= 0.05)
									{
										lastCrates = now;
										List<Crate> list = new List<Crate>();
										foreach (ulong key2 in anchors.Keys)
										{
											Crate crate = reader.ReadCrate(key2);
											if (crate != null)
											{
												list.Add(crate);
											}
											else if (!reader.NamedPickup(key2))
											{
												anchors.TryRemove(key2, out var _);
											}
										}
										crates = list.ToArray();
									}
									ulong[] array2 = Snapshot.Frames.Select((MapFrame f) => f.Camera.Address).ToArray();
									ulong[] pending = cameras.Keys.Except(array2).ToArray();
									ulong[] second = ((pending.Length == 0) ? Array.Empty<ulong>() : (from i in Enumerable.Range(0, Math.Min(16, pending.Length))
										select pending[checked(probeOffset + i) % pending.Length]).ToArray());
									probeOffset = checked(probeOffset + 16);
									int viewportGeneration = ViewportGeneration;
									MapFrame[] array3 = (from a in array2.Concat(second).Distinct()
										select reader.ReadMap(a, Now) into f
										where f != null
										select f).Cast<MapFrame>().ToArray();
									if (viewportGeneration == ViewportGeneration && _recovery.ObserveFrames(array3.Select((MapFrame f) => f.Camera.Address).ToArray(), Now))
									{
										GameDiagnostics.Publish("map.recovery.requested", new
										{
											pid = memory.Pid,
											reason = ((array3.Length == 0) ? "projection_lost" : "camera_set_changed"),
											revision = _recovery.Revision,
											generation = viewportGeneration,
											cameras = array3.Select((MapFrame f) => $"0x{f.Camera.Address:X}").ToArray(),
											nearbyDelayMs = 80
										});
									}
									Pose pose = ((Now - Volatile.Read(ref _poseAt) < 3.0) ? Volatile.Read(ref _pose) : null);
									bool flag = Volatile.Read(ref scanning) == 1;
									_snapshot = new CarPackSnapshot(memory.Pid, crates, array3, pose, (crates.Length != 0) ? $"已识别 {crates.Length} 个车包" : (flag ? "正在扫描车包，匹配与选择出生点时自动重试…" : "等待淘汰之王车包生成，自动扫描中…"), (pose != null) ? "Data Out 已连接" : _udpMessage, flag, viewportGeneration);
									if (now - lastDiagnostic >= 5.0)
									{
										lastDiagnostic = now;
										GameDiagnostics.Publish("pickup.state", new
										{
											pid = memory.Pid,
											anchors = anchors.Count,
											seeds = seeds.Count,
											crates = crates.Length,
											cameras = cameras.Count,
											frames = array3.Length,
											telemetry = (pose != null),
											telemetryAgeSeconds = ((Volatile.Read(ref _pose) != null) ? new double?(Now - Volatile.Read(ref _poseAt)) : null),
											highestLevel = ((crates.Length != 0) ? crates.Max((Crate c) => c.Level) : 0),
											viewportAspect = ViewportAspect,
											scanning = flag,
											search = policy.Decide(Now),
											profile = reader.DiagnosticProfile
										});
										GameDiagnostics.Flush(memory.Pid);
										GameDiagnostics.Flush(0);
									}
									await Task.Delay(33, gameStop.Token);
								}
							}
							finally
							{
								gameStop.Cancel();
								try
								{
									await Task.WhenAll(workers);
								}
								catch (OperationCanceledException)
								{
								}
							}
							async Task Cameras()
							{
								while (!gameStop.IsCancellationRequested)
								{
									int revision = _recovery.Revision;
									ScanCameras(memory, cameras, cameraSeeds, gameStop.Token, null, _recovery.ScanEpoch);
									await WaitForRetry((Snapshot.Frames.Count == 0) ? 0.25 : 3.0, revision);
								}
							}
							PickupScanResult Directed()
							{
								Stopwatch stopwatch2 = Stopwatch.StartNew();
								PickupScanResult pickupScanResult5 = PickupDiscovery.Scan(memory, PickupDiscovery.Nearby(seeds.Keys), Publish, gameStop.Token);
								GameDiagnostics.Count(memory.Pid, "pickup.directed", pickupScanResult5.Complete ? "complete" : "interrupted", GameDiagnostics.NeedsSample(memory.Pid, "pickup.directed", pickupScanResult5.Complete ? "complete" : "interrupted") ? new
								{
									ValidCrates = pickupScanResult5.ValidCrates,
									NamedPickups = pickupScanResult5.NamedPickups,
									pools = seeds.Count,
									elapsedMs = stopwatch2.Elapsed.TotalMilliseconds
								} : null);
								return pickupScanResult5;
							}
							async Task Nearby()
							{
								double lastPickups = -1.0;
								while (!gameStop.IsCancellationRequested)
								{
									ScanCameras(memory, cameras, cameraSeeds, gameStop.Token, PickupDiscovery.Nearby(cameraSeeds.Keys));
									if (Volatile.Read(ref scanning) == 1 && Now - lastPickups >= 0.25)
									{
										lastPickups = Now;
										PickupScanResult pickupScanResult4 = Directed();
										policy.ObserveDirected(pickupScanResult4.ValidCrates, pickupScanResult4.Complete, Now);
										if (pickupScanResult4.ValidCrates > 0)
										{
											SaveHints();
										}
									}
									await Task.Delay(TimeSpan.FromSeconds(_recovery.DelaySeconds(Now)), gameStop.Token);
								}
							}
							async Task Pickups()
							{
								int acknowledged = Volatile.Read(ref _pickupRescanEpoch);
								string lastReason = "";
								double lastDecision = -100.0;
								while (!gameStop.IsCancellationRequested)
								{
									int epoch2 = Volatile.Read(ref _pickupRescanEpoch);
									bool force2 = epoch2 != acknowledged;
									PickupSearchRunResult pickupSearchRunResult = search.Run(Directed, delegate(PickupSearchDecision decision, Func<bool> keepGoing)
									{
										Func<bool> keepGoing2 = keepGoing;
										Stopwatch stopwatch3 = Stopwatch.StartNew();
										PickupScanResult pickupScanResult6 = null;
										Interlocked.Exchange(ref scanning, 1);
										try
										{
											return pickupScanResult6 = PickupDiscovery.Scan(memory, memory.ResidentSpans(gameStop.Token), Publish, gameStop.Token, () => epoch2 == Volatile.Read(ref _pickupRescanEpoch) && keepGoing2());
										}
										finally
										{
											Interlocked.Exchange(ref scanning, 0);
											GameDiagnostics.Publish("pickup.scan.end", new
											{
												pid = memory.Pid,
												generation = epoch2,
												kind = "global",
												Reason = decision.Reason,
												complete = (pickupScanResult6?.Complete ?? false),
												validCrates = (pickupScanResult6?.ValidCrates ?? 0),
												elapsedMs = stopwatch3.Elapsed.TotalMilliseconds,
												anchors = anchors.Count,
												seeds = seeds.Count,
												readStatistics = pickupScanResult6,
												completeMeans = "enumeration_finished_not_all_reads_succeeded",
												stoppedWhenCacheRecovered = ((object)pickupScanResult6 != null && !pickupScanResult6.Complete && policy.CanStopFallback(Now, decision.Reason))
											});
										}
									}, () => Now, force2);
									PickupScanResult global = pickupSearchRunResult.Global;
									if ((object)global != null && global.Complete)
									{
										Volatile.Write(ref residentSurvey, pickupSearchRunResult.Global);
									}
									global = pickupSearchRunResult.Global;
									if ((object)global != null && global.Complete)
									{
										if (epoch2 == Volatile.Read(ref _pickupRescanEpoch))
										{
											acknowledged = epoch2;
										}
										SaveHints(force: true);
									}
									else if (pickupSearchRunResult.Directed.ValidCrates > 0)
									{
										SaveHints();
									}
									if (lastReason != pickupSearchRunResult.Decision.Reason || Now - lastDecision >= 5.0)
									{
										lastReason = pickupSearchRunResult.Decision.Reason;
										lastDecision = Now;
										GameDiagnostics.Publish("pickup.search.decision", new
										{
											pid = memory.Pid,
											Full = pickupSearchRunResult.Decision.Full,
											Reason = pickupSearchRunResult.Decision.Reason,
											DirectedCount = pickupSearchRunResult.Decision.DirectedCount,
											expectedCount = policy.ExpectedCount,
											seeds = seeds.Count
										});
									}
									await WaitForRetry((pickupSearchRunResult.Global != null) ? 0.75 : 0.25, _recovery.Revision);
								}
							}
							void Publish(ulong anchor)
							{
								GameDiagnostics.Count(memory.Pid, "scan", "named_pickup");
								if (anchors.Count < 1024)
								{
									anchors.TryAdd(anchor, 0);
								}
								if (seeds.Count < 64)
								{
									seeds.TryAdd(anchor & 0xFFFFFFFFFFFF0000uL, 0);
								}
							}
							async Task Readables()
							{
								while (!gameStop.IsCancellationRequested)
								{
									PickupScanResult pickupScanResult = Volatile.Read(ref residentSurvey);
									if (pickupScanResult != null)
									{
										CarPackSnapshot snapshot = Snapshot;
										int val = ((snapshot.Pid == memory.Pid) ? snapshot.Crates.Count : 0);
										PickupScanResult pickupScanResult2 = readableFallback.Run(pickupScanResult with
										{
											ValidCrates = Math.Max(pickupScanResult.ValidCrates, val)
										}, delegate(ulong resume, long budget, Func<bool> keep)
										{
											Func<bool> keep2 = keep;
											Stopwatch stopwatch = Stopwatch.StartNew();
											int epoch = Volatile.Read(ref _pickupRescanEpoch);
											PickupScanResult pickupScanResult3 = PickupDiscovery.ScanReadableWindow(memory, Publish, gameStop.Token, () => keep2() && epoch == Volatile.Read(ref _pickupRescanEpoch) && (Snapshot.Pid != memory.Pid || Snapshot.Crates.Count == 0), resume, budget);
											GameDiagnostics.Publish("pickup.scan.end", new
											{
												pid = memory.Pid,
												kind = "readable_private_fallback",
												reason = "resident_no_valid_crates",
												complete = pickupScanResult3.Complete,
												validCrates = pickupScanResult3.ValidCrates,
												elapsedMs = stopwatch.Elapsed.TotalMilliseconds,
												resumeFrom = $"0x{resume:X}",
												resumeNext = $"0x{pickupScanResult3.ResumeAddress:X}",
												logicalByteBudget = budget,
												timeBudgetSeconds = 2,
												readStatistics = pickupScanResult3,
												anchors = anchors.Count,
												seeds = seeds.Count
											});
											return pickupScanResult3;
										}, () => Now);
										if ((object)pickupScanResult2 != null && pickupScanResult2.ValidCrates > 0)
										{
											SaveHints();
										}
									}
									await Task.Delay(750, gameStop.Token);
								}
							}
							void SaveHints(bool force = false)
							{
								lock (saveGate)
								{
									if (force || !(Now - lastSave < 5.0))
									{
										ulong[] array4 = seeds.Keys.Order().ToArray();
										int expectedCount = policy.ExpectedCount;
										string text = expectedCount + ":" + string.Join(",", array4);
										if (!(text == savedSignature) && array4.Length != 0)
										{
											lastSave = Now;
											bool flag2 = cache.Save(memory.Pid, processStarted, array4, expectedCount);
											if (flag2)
											{
												savedSignature = text;
											}
											GameDiagnostics.Publish("pickup.seed_cache.save", new
											{
												pid = memory.Pid,
												ok = flag2,
												hints = array4.Length,
												expected = expectedCount
											});
										}
									}
								}
							}
						}
						finally
						{
							if (gameStop != null)
							{
								((IDisposable)gameStop).Dispose();
							}
						}
					}
					finally
					{
						if (memory != null)
						{
							((IDisposable)memory).Dispose();
						}
					}
					async Task WaitForRetry(double seconds, int generation)
					{
						double until = Now + seconds;
						while (Now < until && _recovery.Revision == generation)
						{
							await Task.Delay(100, gameStop.Token);
						}
					}
				}
				await Task.Delay(500, _stop.Token);
			}
			catch (OperationCanceledException)
			{
				break;
			}
			catch (Exception ex3)
			{
				GameDiagnostics.Publish("pickup.reader.failed", new
				{
					type = ex3.GetType().Name,
					hresult = ex3.HResult
				});
				_snapshot = new CarPackSnapshot(0, Array.Empty<Crate>(), Array.Empty<MapFrame>(), null, "读取暂停：" + ex3.Message, _udpMessage, Scanning: false);
				await Task.Delay(1000, _stop.Token);
			}
		}
	}

	private void ScanCameras(ReadOnlyGameMemory memory, ConcurrentDictionary<ulong, byte> cameras, ConcurrentDictionary<ulong, byte> seeds, CancellationToken token, IEnumerable<(ulong Address, int Size)>? regions = null, int? revision = null)
	{
		ConcurrentDictionary<ulong, byte> cameras2 = cameras;
		ReadOnlyGameMemory memory2 = memory;
		IEnumerable<(ulong Address, int Size)> regions2 = regions;
		ConcurrentDictionary<ulong, byte> seeds2 = seeds;
		Stopwatch clock = Stopwatch.StartNew();
		int discovered = 0;
		int count = cameras2.Count;
		int scanRevision = revision ?? _recovery.ScanEpoch;
		double viewportAspect = ViewportAspect;
		foreach (ulong key in cameras2.Keys)
		{
			if (Geometry.Camera(memory2.Read(key, 96), key) == null)
			{
				cameras2.TryRemove(key, out var _);
			}
		}
		bool flag = MapCameraDiscovery.Scan(memory2, regions2 ?? memory2.ResidentSpans(token), viewportAspect, checked(delegate(ulong camera)
		{
			if (cameras2.Count >= 256 && !cameras2.ContainsKey(camera))
			{
				GameDiagnostics.Count(memory2.Pid, "map.camera", "candidate.capacity");
			}
			else
			{
				if (cameras2.TryAdd(camera, 0))
				{
					discovered++;
					MapCamera camera2 = Geometry.Camera(memory2.Read(camera, 96), camera);
					GameDiagnostics.Publish("map.camera.discovered", new
					{
						pid = memory2.Pid,
						address = $"0x{camera:X}",
						elapsedMs = clock.Elapsed.TotalMilliseconds,
						nearby = (regions2 != null),
						viewportAspect = ViewportAspect,
						camera = camera2
					});
				}
				if (seeds2.Count < 32)
				{
					seeds2.TryAdd(camera & 0xFFFFFFFFFFFF0000uL, 0);
				}
			}
		}), token, () => scanRevision == _recovery.ScanEpoch);
		if (regions2 == null || discovered > 0)
		{
			GameDiagnostics.Publish("map.scan.completed", new
			{
				pid = memory2.Pid,
				elapsedMs = clock.Elapsed.TotalMilliseconds,
				nearby = (regions2 != null),
				camerasBefore = count,
				camerasAfter = cameras2.Count,
				discovered = discovered,
				complete = flag,
				interruptedByRecovery = !flag,
				scanRevision = scanRevision,
				currentRevision = _recovery.ScanEpoch,
				scanAspect = viewportAspect
			});
		}
	}

	public void Dispose()
	{
		if (Interlocked.Exchange(ref _disposed, 1) == 0)
		{
			_stop.Cancel();
			_client?.Dispose();
			_ = Drain();
		}
	}

	private async Task Drain()
	{
		try
		{
			await Task.WhenAll(_runner ?? Task.CompletedTask, _udp ?? Task.CompletedTask);
		}
		catch (OperationCanceledException)
		{
		}
		catch (Exception)
		{
		}
		finally
		{
			_stop.Dispose();
		}
	}
}
