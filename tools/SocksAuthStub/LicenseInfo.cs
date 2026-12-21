using System;
using System.Globalization;
using System.Text.Json;

namespace SocksAuth;

/// <summary>授权信息（与原实现同样的字段与解析规则）。</summary>
public sealed class LicenseInfo : IEquatable<LicenseInfo>
{
	private static readonly TimeSpan _offset = TimeSpan.FromHours(8.0);

	public DateTimeOffset? FirstUsedAt { get; init; }

	public DateTimeOffset? ExpiresAt { get; init; }

	public string ServerType { get; init; }

	public string FirstUseText => Format(FirstUsedAt) ?? "本机尚无记录";

	public string ExpiryText
	{
		get
		{
			string text = Format(ExpiresAt);
			if (text != null)
			{
				return text;
			}
			if (!string.Equals(ServerType, "ci", StringComparison.Ordinal))
			{
				return "平台未提供";
			}
			return "按次数授权，无固定到期时间";
		}
	}

	public LicenseInfo(DateTimeOffset? firstUsedAt, DateTimeOffset? expiresAt, string serverType)
	{
		FirstUsedAt = firstUsedAt;
		ExpiresAt = expiresAt;
		ServerType = serverType;
	}

	public static LicenseInfo Parse(string json)
	{
		if (string.IsNullOrEmpty(json) || json.Length > 4096)
		{
			throw new InvalidOperationException("授权信息响应过长");
		}
		try
		{
			using JsonDocument document = JsonDocument.Parse(json);
			JsonElement root = document.RootElement;
			if (root.ValueKind != JsonValueKind.Object)
			{
				throw new InvalidOperationException("授权信息格式错误");
			}
			DateTimeOffset? expires = ReadTime(root, "serverExpireTime");
			string serverType = ReadString(root, "serverType") ?? "";
			return new LicenseInfo(null, expires, serverType);
		}
		catch (JsonException ex)
		{
			throw new InvalidOperationException("授权信息格式错误", ex);
		}
	}

	private static string ReadString(JsonElement root, string name)
	{
		if (!root.TryGetProperty(name, out JsonElement value) || value.ValueKind == JsonValueKind.Null)
		{
			return null;
		}
		if (value.ValueKind != JsonValueKind.String)
		{
			throw new InvalidOperationException("授权信息字段格式错误");
		}
		string text = value.GetString();
		return string.IsNullOrEmpty(text) ? null : text;
	}

	private static DateTimeOffset? ReadTime(JsonElement root, string name)
	{
		string text = ReadString(root, name);
		if (text == null)
		{
			return null;
		}
		string[] formats = { "yyyy-MM-dd HH:mm:ss", "yyyy-MM-dd'T'HH:mm:ss", "yyyy-MM-dd HH:mm:ss.FFFFFFF", "yyyy-MM-dd'T'HH:mm:ss.FFFFFFF" };
		if (DateTimeOffset.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out DateTimeOffset value))
		{
			return value;
		}
		if (DateTime.TryParseExact(text, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dateTime))
		{
			return new DateTimeOffset(DateTime.SpecifyKind(dateTime, DateTimeKind.Unspecified), _offset);
		}
		throw new InvalidOperationException("平台返回的授权时间格式无法识别");
	}

	private static string Format(DateTimeOffset? value)
	{
		if (!value.HasValue)
		{
			return null;
		}
		DateTimeOffset shifted = value.Value.ToOffset(_offset);
		return shifted.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
	}

	public bool Equals(LicenseInfo other)
	{
		if (other is null)
		{
			return false;
		}
		return Nullable.Equals(FirstUsedAt, other.FirstUsedAt)
			&& Nullable.Equals(ExpiresAt, other.ExpiresAt)
			&& string.Equals(ServerType, other.ServerType, StringComparison.Ordinal);
	}

	public override bool Equals(object obj) => Equals(obj as LicenseInfo);

	public override int GetHashCode() => (FirstUsedAt, ExpiresAt, ServerType).GetHashCode();

	public override string ToString() => $"LicenseInfo {{ FirstUsedAt = {FirstUsedAt}, ExpiresAt = {ExpiresAt}, ServerType = {ServerType} }}";
}
