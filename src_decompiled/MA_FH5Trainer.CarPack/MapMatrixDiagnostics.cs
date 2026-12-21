using System;
using System.Collections.Generic;
using System.Linq;

namespace MA_FH5Trainer.CarPack;

internal static class MapMatrixDiagnostics
{
	internal sealed record Check(string reason, bool? passed, double? value, string constraint);

	internal sealed record Candidate(string address, long offsetFromCamera, int offsetFromWindow, bool passesProduction, bool prefilterPassed, double? actualAspect, double? targetAspect, double? declaredAspect, Check[] checks, string[] rejectedReasons, float?[] values);

	internal sealed record Window(string start, int requested, int returned, int inspectedBytes, long headerOffset, string coverage);

	internal sealed record Summary(int alignedWindows, int eligibleCandidates, int positiveFiniteDiagonal, int uniqueCandidates, int retainedCandidates, int maximumCandidates, int omittedByLimit, Dictionary<string, int> rejectionCounts);

	internal sealed record Snapshot(int schema, string cameraAddress, MapCamera camera, string outcome, int attempts, Window window, Summary summary, string ranking, string actualAspectMeaning, Candidate[] candidates, double sampledAtSeconds, int batchIndex = 0, int batchCount = 1);

	private static double? Finite(double value)
	{
		if (!double.IsFinite(value))
		{
			return null;
		}
		return value;
	}

	public static Candidate Describe(float[] m, MapCamera c, ulong at, ulong start)
	{
		List<Check> checks = new List<Check>();
		bool flag = m.Length == 16;
		bool flag2 = flag && m.All(float.IsFinite);
		bool flag3 = flag && float.IsFinite(m[0]) && float.IsFinite(m[9]) && m[0] > 0f && m[9] > 0f;
		Add("prefilter.diagonal", flag3, null, "finite m[0] > 0 and m[9] > 0");
		Add("matrix.length", flag, m.Length, "16");
		Add("matrix.finite", flag2, null, "all 16 values finite");
		double num = (flag2 ? (c.X * (double)m[3] + c.Z * (double)m[11] + (double)m[15]) : double.NaN);
		bool flag4 = flag2 && double.IsFinite(num) && num > 1E-06;
		Add("homogeneous.w", flag2 ? new bool?(flag4) : null, Finite(num), "> 0.000001");
		double? actualAspect = null;
		if (flag4)
		{
			double num2 = (double)m[0] / num;
			double num3 = (double)m[9] / num;
			actualAspect = Finite(num3 / num2);
			double num4 = Math.Abs((num + c.Y * (double)m[7]) / num);
			bool flag5 = Math.Abs((double)m[7] / num) > 1E-08;
			Add("camera.y_projection", !flag5 || num4 <= 0.05, num4, "abs(m[7]/w) <= 1e-8 or abs((w + camera.Y*m[7])/w) <= 0.05");
			double num5 = Math.Abs((c.X * (double)m[0] + c.Z * (double)m[8] + (double)m[12]) / num);
			double num6 = Math.Abs((c.X * (double)m[1] + c.Z * (double)m[9] + (double)m[13]) / num);
			Add("center.x", num5 < 0.008, num5, "abs(projected camera center X) < 0.008");
			Add("center.y", num6 < 0.008, num6, "abs(projected camera center Y) < 0.008");
			Add("scale.x", num2 > 5E-06 && num2 < 0.02, num2, "0.000005 < m[0]/w < 0.02");
			Add("scale.z", num3 > 5E-06 && num3 < 0.02, num3, "0.000005 < m[9]/w < 0.02");
			double num7 = Math.Abs((double)m[1] / num);
			double num8 = Math.Abs((double)m[8] / num);
			Add("axis.cross_xz", num7 < num2 * 0.02, num7, "abs(m[1]/w) < (m[0]/w)*0.02");
			Add("axis.cross_zx", num8 < num3 * 0.02, num8, "abs(m[8]/w) < (m[9]/w)*0.02");
			double num9 = Math.Abs((double)m[3] / num);
			double num10 = Math.Abs((double)m[11] / num);
			Add("perspective.x", num9 < 1E-08, num9, "abs(m[3]/w) < 1e-8");
			Add("perspective.z", num10 < 1E-08, num10, "abs(m[11]/w) < 1e-8");
			double num11 = Math.Abs(num2 * c.EffectiveAspect / num3 - 1.0);
			Add("projection.aspect", num11 < 0.03, num11, "abs((m[0]/w)*targetAspect/(m[9]/w) - 1) < 0.03");
		}
		else
		{
			string[] array = new string[10] { "camera.y_projection", "center.x", "center.y", "scale.x", "scale.z", "axis.cross_xz", "axis.cross_zx", "perspective.x", "perspective.z", "projection.aspect" };
			for (int i = 0; i < array.Length; i++)
			{
				Add(array[i], null, null, "not evaluated: invalid/nonfinite matrix or unusable W");
			}
		}
		return checked(new Candidate($"0x{at:X}", (long)at - (long)c.Address, (int)(at - start), Geometry.ValidMatrix(m, c), flag3, actualAspect, Finite(c.Width / c.Height), Finite((c.ProjectionAspect == 0.0) ? (c.Width / c.Height) : c.ProjectionAspect), checks.ToArray(), (from x in checks
			where x.passed == false
			select x.reason).ToArray(), m.Select((float x) => (!float.IsFinite(x)) ? null : new float?(x)).ToArray()));
		void Add(string reason, bool? pass, double? value, string constraint)
		{
			List<Check> list = checks;
			double? value2;
			if (value.HasValue)
			{
				double valueOrDefault = value.GetValueOrDefault();
				value2 = Finite(valueOrDefault);
			}
			else
			{
				value2 = null;
			}
			list.Add(new Check(reason, pass, value2, constraint));
		}
	}

	public static Snapshot Capture(byte[] bytes, ulong start, int requested, MapCamera camera, string outcome, int attempts, double now = 0.0)
	{
		byte[] bytes2 = bytes;
		int num = Math.Min(bytes2.Length, 16384);
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		List<Candidate> list = new List<Candidate>();
		HashSet<string> hashSet = new HashSet<string>();
		checked
		{
			int i;
			for (i = (int)unchecked(checked(4 - unchecked(start % 4)) % 4); i <= num - 64; i += 4)
			{
				num2++;
				float num5 = BitConverter.ToSingle(bytes2, i);
				float num6 = BitConverter.ToSingle(bytes2, i + 36);
				if (float.IsFinite(num5) && float.IsFinite(num6) && num5 > 0f && num6 > 0f)
				{
					num4++;
				}
				if (num5 != 0f || num6 != 0f)
				{
					num3++;
					float[] array = (from k in Enumerable.Range(0, 16)
						select BitConverter.ToSingle(bytes2, i + k * 4)).ToArray();
					Candidate candidate = Describe(array, camera, start + (ulong)i, start);
					string[] rejectedReasons = candidate.rejectedReasons;
					foreach (string key in rejectedReasons)
					{
						dictionary[key] = dictionary.GetValueOrDefault(key) + 1;
					}
					string item = string.Join(",", array.Select(BitConverter.SingleToInt32Bits));
					if (hashSet.Add(item))
					{
						list.Add(candidate);
					}
				}
			}
			Candidate[] array2 = (from c in list
				orderby c.checks.Count((Check x) => x.passed == false), c.checks.Count((Check x) => !x.passed.HasValue), Math.Abs(c.offsetFromCamera)
				select c).Take(12).ToArray();
			return new Snapshot(1, $"0x{camera.Address:X}", camera, outcome, attempts, new Window($"0x{start:X}", requested, bytes2.Length, num, (long)camera.Address - (long)start, "sampled_read_window_only"), new Summary(num2, num3, num4, list.Count, array2.Length, 12, Math.Max(0, list.Count - array2.Length), dictionary), "fewest failed checks, then most evaluated checks, then nearest camera; diagnostic only", "(m[9]/W)/(m[0]/W); meaningful only with a coherent axis-aligned matrix", array2, now);
		}
	}

	public static IEnumerable<Snapshot> ForJournal(Snapshot sample)
	{
		Candidate[][] batches = sample.candidates.Chunk(3).ToArray();
		if (batches.Length == 0)
		{
			yield return sample;
			yield break;
		}
		for (int i = 0; i < batches.Length; i = checked(i + 1))
		{
			yield return sample with
			{
				candidates = batches[i],
				batchIndex = i,
				batchCount = batches.Length
			};
		}
	}
}
