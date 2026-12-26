namespace BionicFileAuthenticityChecker.Main;

using System.Collections.Immutable;
using System.Reflection;
using System.Security.Cryptography;

public static class HashAlgorithmNames
{
    public static ImmutableList<HashAlgorithmName> All { get; } = [.. typeof(HashAlgorithmName).GetProperties(BindingFlags.Public | BindingFlags.Static)
        .Select(p => p.GetValue(null))
        .Cast<HashAlgorithmName>()];

    public static ImmutableDictionary<HashAlgorithmName, string> DisplayNameTable { get; } = All.ToImmutableDictionary(
        h=> h,
        CreateDisplayName,
        EqualityComparer<HashAlgorithmName>.Create(
            equals: (x, y) => x.Equals(y),
            getHashCode: h => h.GetHashCode()));

    public static ImmutableDictionary<string, HashAlgorithmName> ReverseDisplayNameTable { get; } = All.ToImmutableDictionary(
        CreateDisplayName,
        StringComparer.OrdinalIgnoreCase);

    public static ImmutableList<string> DisplayNames { get; } = [.. ReverseDisplayNameTable.Keys.Order(StringComparer.OrdinalIgnoreCase)];

    private static string CreateDisplayName(HashAlgorithmName hashAlgorithmName)
    {
        string displayName = hashAlgorithmName switch
        {
            _ when hashAlgorithmName.Equals(HashAlgorithmName.MD5) => "MD5 (DEPRECATED)",
            _ when hashAlgorithmName.Equals(HashAlgorithmName.SHA1) => "SHA-1 (DEPRECATED)",
            _ when hashAlgorithmName.Equals(HashAlgorithmName.SHA256) => "SHA-256",
            _ when hashAlgorithmName.Equals(HashAlgorithmName.SHA384) => "SHA-384",
            _ when hashAlgorithmName.Equals(HashAlgorithmName.SHA512) => "SHA-512",
            _ when hashAlgorithmName.Equals(HashAlgorithmName.SHA3_256) => "SHA3-256",
            _ when hashAlgorithmName.Equals(HashAlgorithmName.SHA3_384) => "SHA3-384",
            _ when hashAlgorithmName.Equals(HashAlgorithmName.SHA3_512) => "SHA3-512",
            _ => throw new NotImplementedException($"Cannot create display name for hash algorithm '{hashAlgorithmName.Name}'.")
        };

        return displayName;
    }
}

