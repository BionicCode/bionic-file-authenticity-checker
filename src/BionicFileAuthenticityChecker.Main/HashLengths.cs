namespace BionicFileAuthenticityChecker.Main;

using System.Security.Cryptography;

public static class HashLengths
{
    public const int MD5HexLength = 32;
    public const int SHA1HexLength = 40;
    public const int SHA256HexLength = 64;
    public const int SHA384HexLength = 96;
    public const int SHA512HexLength = 128;
    public const int MD5Length = MD5HexLength * 4;
    public const int SHA1Length = SHA1HexLength * 4;
    public const int SHA256Length = SHA256HexLength * 4;
    public const int SHA384Length = SHA384HexLength * 4;
    public const int SHA512Length = SHA512HexLength * 4;

    public static int GetHexLength(HashAlgorithmName hashAlgorithm) => hashAlgorithm switch
    {
        var algorithm when algorithm == HashAlgorithmName.MD5 => MD5HexLength,
        var algorithm when algorithm == HashAlgorithmName.SHA1 => HashLengths.SHA1HexLength,
        var algorithm when algorithm == HashAlgorithmName.SHA256 || algorithm == HashAlgorithmName.SHA3_256 => SHA256HexLength,
        var algorithm when algorithm == HashAlgorithmName.SHA384 || algorithm == HashAlgorithmName.SHA3_384 => HashLengths.SHA384HexLength,
        var algorithm when algorithm == HashAlgorithmName.SHA512 || algorithm == HashAlgorithmName.SHA3_512 => HashLengths.SHA512HexLength,
        _ => throw new NotSupportedException($"Hash algorithm '{hashAlgorithm.Name}' is not supported.")
    };

    public static int GetLength(HashAlgorithmName hashAlgorithm) => hashAlgorithm switch
    {
        var algorithm when algorithm == HashAlgorithmName.MD5 => MD5Length,
        var algorithm when algorithm == HashAlgorithmName.SHA1 => HashLengths.SHA1Length,
        var algorithm when algorithm == HashAlgorithmName.SHA256 || algorithm == HashAlgorithmName.SHA3_256 => SHA256Length,
        var algorithm when algorithm == HashAlgorithmName.SHA384 || algorithm == HashAlgorithmName.SHA3_384 => HashLengths.SHA384Length,
        var algorithm when algorithm == HashAlgorithmName.SHA512 || algorithm == HashAlgorithmName.SHA3_512 => HashLengths.SHA512Length,
        _ => throw new NotSupportedException($"Hash algorithm '{hashAlgorithm.Name}' is not supported.")
    };
}
