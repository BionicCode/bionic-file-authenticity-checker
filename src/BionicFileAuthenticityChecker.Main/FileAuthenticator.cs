namespace BionicFileAuthenticityChecker.Main;

using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;

public class FileAuthenticator
{
    public async ValueTask<bool> IsAuthenticAsync(string filePath, string referenceHash, HashAlgorithmName hashAlgorithm, CancellationToken cancellationToken = default, [CallerArgumentExpression(nameof(filePath))] string? filePathExpression = null)
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace(filePath);
        ArgumentNullException.ThrowIfNullOrWhiteSpace(referenceHash);
        if (!File.Exists(filePath))
        {
            throw new ArgumentException("Invalid file path. File not found.", filePathExpression);
        }

        ChecksumEntry computedChecksum = await ComputeFileHashAsync(filePath, hashAlgorithm);
        ChecksumEntry referenceChecksumEntry = ConvertToChecksumEntry(referenceHash, hashAlgorithm);

        return IsAuthentic(computedChecksum, referenceChecksumEntry);
    }

    public bool IsAuthentic(
        ChecksumEntry computedChecksum, 
        ChecksumEntry referenceChecksumEntry, 
        [CallerArgumentExpression(nameof(computedChecksum))] string? computedChecksumEntryParam = null,
        [CallerArgumentExpression(nameof(referenceChecksumEntry))] string? referenceChecksumEntryParam = null)
    {
        if (!computedChecksum.IsValid)
        {
            throw new ArgumentException($"Invalid computed checksum for file '{computedChecksum.FileName}'.", computedChecksumEntryParam);
        }

        if (!referenceChecksumEntry.IsValid)
        {
            string  message =referenceChecksumEntry.HasFileName 
                ? $"Invalid reference checksum of file '{referenceChecksumEntry.FileName}'." 
                : "Invalid reference checksum.";
            throw new ArgumentException(message, referenceChecksumEntryParam);
        }

        return StringComparer.OrdinalIgnoreCase.Equals(computedChecksum.Hash, referenceChecksumEntry.Hash)
            && (!referenceChecksumEntry.HasFileName || StringComparer.OrdinalIgnoreCase.Equals(computedChecksum.FileName, referenceChecksumEntry.FileName));
    }

    public async ValueTask<ChecksumEntry> ComputeFileHashAsync(
    string filePath,
    HashAlgorithmName hashAlgorithm,
    CancellationToken cancellationToken = default,
    [CallerArgumentExpression(nameof(filePath))] string? filePathExpression = null)
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace(filePath);
        if (!File.Exists(filePath))
        {
            throw new ArgumentException("Invalid file path. File not found.", filePathExpression);
        }

        await using FileStream fileStream = File.Open(
        filePath,
        new FileStreamOptions
        {
            Mode = FileMode.Open,
            Access = FileAccess.Read,
            Share = FileShare.Read,
            Options = FileOptions.Asynchronous
                    | FileOptions.SequentialScan
        });

        byte[] hash = await CryptographicOperations.HashDataAsync(
            hashAlgorithm,
            fileStream,
            cancellationToken);

        string hashString = Convert.ToHexString(hash);
        return new ChecksumEntry(hashString, Path.GetFileName(filePath), hashAlgorithm);
    }

    public bool IsValidHash(ChecksumEntry checksumEntry, HashAlgorithmName hashAlgorithm)
    {
        if (string.IsNullOrWhiteSpace(checksumEntry.Hash))
        {
            return false;
        }

        int expectedLength = HashLengths.GetHexLength(hashAlgorithm);
        return checksumEntry.Hash.Length == expectedLength
            && !checksumEntry.Hash.Contains('\n') && !checksumEntry.Hash.Contains('\r')
            && checksumEntry.Hash.All(char.IsAsciiHexDigit);
    }

    public ChecksumEntry ConvertToChecksumEntry(string checksumEntry, HashAlgorithmName hashAlgorithm)
    {
        if (string.IsNullOrWhiteSpace(checksumEntry))
        {
            return ChecksumEntry.Empty;
        }   

        checksumEntry = checksumEntry.Trim();
        if (checksumEntry.Contains('\n') || checksumEntry.Contains('\r'))
        {
            return ChecksumEntry.Empty;
        }

        string[] parts = checksumEntry
            .Split(
                ' ',
                2,
                StringSplitOptions.RemoveEmptyEntries);
        string hash = parts[0];
        string fileName = parts.Length > 1 
            ? parts[1] 
            : string.Empty;
        
        return new ChecksumEntry(hash, fileName, hashAlgorithm);
    }
}
