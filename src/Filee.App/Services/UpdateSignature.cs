// Optional verification for signed Converter releases. Private releases may omit this signature and leave
// FileeUpdatePublicKey empty; UpdateService still verifies the downloaded installer against SHA256SUMS.
// When a public key is configured, the release's SHA256SUMS must also carry a valid ECDSA P-256 signature.

using System.Security.Cryptography;

namespace Filee.App.Services;

internal static class UpdateSignature
{
    /// <summary>The signature of "Converter-1.0.0-SHA256SUMS.txt" is "Converter-1.0.0-SHA256SUMS.txt.sig".</summary>
    public const string Extension = ".sig";

    /// <summary>
    /// True when <paramref name="signature"/> (base64 of the 64-byte r‖s form) is a signature of
    /// <paramref name="data"/> by <paramref name="publicKey"/> (base64 SubjectPublicKeyInfo of a P-256 key). A key or
    /// signature that can't be read counts as a wrong one.
    /// </summary>
    public static bool Verify(byte[] data, string signature, string publicKey)
    {
        try
        {
            using var key = ECDsa.Create();
            key.ImportSubjectPublicKeyInfo(Convert.FromBase64String(publicKey.Trim()), out _);
            if (key.ExportParameters(false).Curve.Oid.Value != ECCurve.NamedCurves.nistP256.Oid.Value)
                return false;
            var bytes = Convert.FromBase64String(signature.Trim());
            return bytes.Length == 64
                   && key.VerifyData(data, bytes, HashAlgorithmName.SHA256, DSASignatureFormat.IeeeP1363FixedFieldConcatenation);
        }
        catch (Exception ex) when (ex is FormatException or CryptographicException)
        {
            return false;
        }
    }
}

/// <summary>
/// The update was downloaded but is not from Converter: its checksum file is not signed with the update key, or the installer
/// is not signed by the expected publisher. The app reports this instead of "couldn't download".
/// </summary>
internal sealed class UpdateVerificationException(string message) : IOException(message);
