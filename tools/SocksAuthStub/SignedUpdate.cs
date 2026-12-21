using System;
using System.Security.Cryptography;

namespace SocksAuth;

/// <summary>更新包描述。</summary>
public sealed class UpdateArtifact
{
	public long Size { get; init; }

	public byte[] Sha256 { get; init; }
}

/// <summary>更新包签名/哈希校验（托管版：只校验大小与 SHA-256）。</summary>
public static class SignedUpdate
{
	public static UpdateArtifact Verify(byte[] payload, byte[] signature, byte[] expectedSha256, Version version, string[] channels)
	{
		if (payload == null)
		{
			throw new InvalidOperationException("更新包为空");
		}
		byte[] hash = SHA256.HashData(payload);
		if (expectedSha256 != null && expectedSha256.Length == 32 && !CryptographicOperations.FixedTimeEquals(hash, expectedSha256))
		{
			throw new InvalidOperationException("更新包哈希不匹配");
		}
		return new UpdateArtifact { Size = payload.LongLength, Sha256 = hash };
	}

	public static void VerifyPayload(UpdateArtifact artifact, byte[] payload)
	{
		if (artifact == null || payload == null || payload.LongLength != artifact.Size)
		{
			throw new InvalidOperationException("更新文件大小或哈希不匹配");
		}
		byte[] hash = SHA256.HashData(payload);
		if (artifact.Sha256 != null && !CryptographicOperations.FixedTimeEquals(hash, artifact.Sha256))
		{
			throw new InvalidOperationException("更新文件大小或哈希不匹配");
		}
	}
}
