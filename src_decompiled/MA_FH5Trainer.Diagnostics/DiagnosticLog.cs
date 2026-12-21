using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Threading;

namespace MA_FH5Trainer.Diagnostics;

public sealed class DiagnosticLog
{
	private readonly object _gate = new object();

	private static readonly Stopwatch Clock = Stopwatch.StartNew();

	private static readonly string RunId = Guid.NewGuid().ToString("N");

	private static long _sequence;

	private readonly int _maximumBytes;

	private readonly int _archives;

	public string? FilePath { get; }

	private DiagnosticLog(string? path, int maximumBytes, int archives)
	{
		FilePath = path;
		_maximumBytes = maximumBytes;
		_archives = archives;
	}

	public static DiagnosticLog Open(string[] directories)
	{
		return OpenNamed(directories, "managed-startup.log");
	}

	public static DiagnosticLog OpenNamed(string[] directories, string fileName)
	{
		return OpenBounded(directories, fileName, 4194304, 3);
	}

	public static DiagnosticLog OpenBounded(string[] directories, string fileName, int maximumBytes, int archives)
	{
		maximumBytes = Math.Clamp(maximumBytes, 16384, 16777216);
		archives = Math.Clamp(archives, 1, 5);
		foreach (string text in directories)
		{
			try
			{
				Directory.CreateDirectory(text);
				string path = Path.Combine(text, Path.GetFileName(fileName));
				using (File.Open(path, FileMode.Append, FileAccess.Write, FileShare.ReadWrite))
				{
				}
				return new DiagnosticLog(path, maximumBytes, archives);
			}
			catch (Exception ex) when (((ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException || ex is NotSupportedException) ? 1 : 0) != 0)
			{
			}
		}
		return new DiagnosticLog(null, maximumBytes, archives);
	}

	public void Stage(string stage, string? detail = null)
	{
		Write(new
		{
			timeUtc = DateTimeOffset.UtcNow.ToString("O", CultureInfo.InvariantCulture),
			stage = stage,
			detail = detail
		});
	}

	public void Record(string stage, object detail)
	{
		Write(new
		{
			timeUtc = DateTimeOffset.UtcNow.ToString("O", CultureInfo.InvariantCulture),
			stage = stage,
			detail = detail
		});
	}

	public void Failure(string stage, Exception error)
	{
		List<object> list = new List<object>();
		Exception ex = error;
		while (ex != null && list.Count < 12)
		{
			list.Add(new
			{
				type = ex.GetType().FullName,
				hresult = $"0x{ex.HResult:X8}",
				stack = ex.StackTrace
			});
			ex = ex.InnerException;
		}
		Write(new
		{
			timeUtc = DateTimeOffset.UtcNow.ToString("O", CultureInfo.InvariantCulture),
			stage = stage,
			errors = list
		});
	}

	private void Write(object entry)
	{
		if (FilePath == null)
		{
			return;
		}
		checked
		{
			try
			{
				lock (_gate)
				{
					JsonObject jsonObject;
					try
					{
						jsonObject = (JsonObject)JsonSerializer.SerializeToNode(entry, new JsonSerializerOptions
						{
							MaxDepth = 16
						});
						Clean(jsonObject, 0);
					}
					catch (Exception ex)
					{
						jsonObject = new JsonObject
						{
							["stage"] = "diagnostics.serialization_failed",
							["detailUnavailable"] = true,
							["type"] = ex.GetType().Name
						};
					}
					jsonObject["schema"] = 2;
					jsonObject["runId"] = RunId;
					jsonObject["sequence"] = Interlocked.Increment(ref _sequence);
					jsonObject["elapsedMs"] = Clock.Elapsed.TotalMilliseconds;
					jsonObject["pid"] = Environment.ProcessId;
					jsonObject["thread"] = Environment.CurrentManagedThreadId;
					jsonObject["timeUtc"] = DateTimeOffset.UtcNow.ToString("O", CultureInfo.InvariantCulture);
					jsonObject["timeLocal"] = DateTimeOffset.Now.ToString("O", CultureInfo.InvariantCulture);
					string text = jsonObject.ToJsonString();
					if (Encoding.UTF8.GetByteCount(text) > 15000)
					{
						jsonObject.Remove("detail");
						jsonObject.Remove("errors");
						jsonObject["detailUnavailable"] = true;
						text = jsonObject.ToJsonString();
					}
					text += Environment.NewLine;
					if (new FileInfo(FilePath).Length + Encoding.UTF8.GetByteCount(text) > _maximumBytes)
					{
						for (int num = _archives; num >= 1; num--)
						{
							string text2 = FilePath + "." + num;
							string text3 = ((num == 1) ? FilePath : (FilePath + "." + (num - 1)));
							if (File.Exists(text2))
							{
								File.Delete(text2);
							}
							if (File.Exists(text3))
							{
								File.Move(text3, text2);
							}
						}
					}
					File.AppendAllText(FilePath, text, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
				}
			}
			catch (Exception)
			{
			}
		}
	}

	private static bool Private(string key)
	{
		string text = key.Replace("_", "").Replace("-", "").ToLowerInvariant();
		bool flag = text.Contains("token") || text.Contains("password") || text.Contains("secret");
		if (!flag)
		{
			bool flag2;
			switch (text)
			{
			case "cardcode":
			case "deviceid":
			case "privatekey":
			case "programkey":
			case "card":
			case "kapwd":
			case "cardkey":
			case "machineguid":
			case "authorization":
			case "cookie":
				flag2 = true;
				break;
			default:
				flag2 = false;
				break;
			}
			flag = flag2;
		}
		return flag;
	}

	private static void Clean(JsonNode node, int depth)
	{
		checked
		{
			if (node is JsonObject jsonObject)
			{
				KeyValuePair<string, JsonNode>[] array = jsonObject.ToArray();
				for (int i = 0; i < array.Length; i = unchecked(i + 1))
				{
					KeyValuePair<string, JsonNode> keyValuePair = array[i];
					string value;
					if (Private(keyValuePair.Key))
					{
						jsonObject[keyValuePair.Key] = "[REDACTED]";
					}
					else if (depth >= 8)
					{
						jsonObject[keyValuePair.Key] = "[DEPTH_LIMIT]";
					}
					else if (keyValuePair.Value is JsonValue jsonValue && jsonValue.TryGetValue<string>(out value))
					{
						jsonObject[keyValuePair.Key] = Text(value);
					}
					else if (keyValuePair.Value != null)
					{
						Clean(keyValuePair.Value, depth + 1);
					}
				}
			}
			else
			{
				if (!(node is JsonArray jsonArray))
				{
					return;
				}
				while (jsonArray.Count > 128)
				{
					jsonArray.RemoveAt(jsonArray.Count - 1);
				}
				for (int j = 0; j < jsonArray.Count; j++)
				{
					string value2;
					if (depth >= 8)
					{
						jsonArray[j] = "[DEPTH_LIMIT]";
					}
					else if (jsonArray[j] is JsonValue jsonValue2 && jsonValue2.TryGetValue<string>(out value2))
					{
						jsonArray[j] = Text(value2);
					}
					else if (jsonArray[j] != null)
					{
						Clean(jsonArray[j], depth + 1);
					}
				}
			}
		}
	}

	private static string Text(string text)
	{
		if (text.Length > 2048)
		{
			text = text.Substring(0, 2048) + "[TRUNCATED]";
		}
		return Regex.Replace(text, "(?i)(token|password|secret|kaPwd|authorization|card(?:key|code)?|deviceId)\\s*[:=]\\s*(?:Bearer\\s+)?[^\\s;,]+", "$1=[REDACTED]", RegexOptions.None, TimeSpan.FromMilliseconds(30.0));
	}
}
