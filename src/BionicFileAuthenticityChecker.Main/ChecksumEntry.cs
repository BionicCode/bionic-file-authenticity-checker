namespace BionicFileAuthenticityChecker.Main;

using System.Security.Cryptography;

public record struct ChecksumEntry(string Hash, string FileName, HashAlgorithmName HashAlgorithm)
{
    public static ChecksumEntry Empty => new ChecksumEntry(string.Empty, string.Empty, HashAlgorithmName.SHA256);
    private bool? _isValid; 
    public bool IsValid => _isValid ??= new FileAuthenticator().IsValidHash(this, HashAlgorithm);
    public bool HasFileName => !string.IsNullOrWhiteSpace(FileName);
    public override string ToString() => $"{Hash} ({HashAlgorithm.Name})";
}