namespace BionicFileAuthenticityChecker.Main;

using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Text;

public class MainViewModel : INotifyPropertyChanged, INotifyDataErrorInfo
{
    private readonly FileAuthenticator _fileAuthenticator;
    private ChecksumEntry _referenceChecksumEntry;

    private string _filePath;
    public string FilePath
    {
        get => _filePath;
        set
        {
            if (StringComparer.OrdinalIgnoreCase.Equals(_filePath, value))
            {
                return;
            }

            _filePath = value;

            static ValidationResult ValidateFilePath(string path)
            {
                return File.Exists(path) 
                    ? ValidationResult.ValidResult 
                    : new ValidationResult(false, ["File does not exist."]);
            }

            _ = IsValidProperty(value, ValidateFilePath, nameof(FilePath));

            OnPropertyChanged();
        }
    }

    private ChecksumEntry _computedFileChecksumEntry;
    public ChecksumEntry ComputedFileChecksumEntry
    {
        get => _computedFileChecksumEntry;
        set
        {
            if (_computedFileChecksumEntry.Equals(value))
            {
                return;
            }

            _computedFileChecksumEntry = value;
            OnPropertyChanged();
        }
    }

    public ObservableCollection<string> HashAlgorithmNames { get; } = new ObservableCollection<string>(typeof(HashAlgorithmName).GetProperties(BindingFlags.Public | BindingFlags.Static).Select(p => p.GetValue(null)).Cast<HashAlgorithmName>().Select(h => StringComparer.OrdinalIgnoreCase.Equals(h.Name!, HashAlgorithmName.MD5.Name) || StringComparer.OrdinalIgnoreCase.Equals(h.Name!, HashAlgorithmName.SHA1.Name) || StringComparer.OrdinalIgnoreCase.Equals(h.Name!, HashAlgorithmName.SHA1.Name) ? $"{h.Name} (DEPRECATED)" : h.Name!));

    private HashAlgorithmName _hashAlgorithm;
    public HashAlgorithmName HashAlgorithm
    {
        get => _hashAlgorithm;
        set
        {
            if (StringComparer.OrdinalIgnoreCase.Equals(_hashAlgorithm, value))
            {
                return;
            }

            _hashAlgorithm = value;
            OnPropertyChanged();
        }
    }

    public string ReferenceFileHash
    {
        get => _referenceChecksumEntry.Hash;
        set
        {
            if (StringComparer.OrdinalIgnoreCase.Equals(_referenceChecksumEntry.Hash, value))
            {
                return;
            }

            _referenceChecksumEntry = _fileAuthenticator.ConvertToChecksumEntry(value, HashAlgorithm);

            ValidationResult ValidateReferenceHash(string path)
            {
                return _fileAuthenticator.IsValidHash(_referenceChecksumEntry, HashAlgorithm)
                    ? ValidationResult.ValidResult 
                    : new ValidationResult(false, ["Invalid hash format."]);
            }

            _ = IsValidProperty(value, ValidateReferenceHash, nameof(ReferenceFileHash));
            OnPropertyChanged();
            CheckCanAuthenticate();
        }
    }

    private string _statusMessage;
    public string StatusMessage
    {
        get => _statusMessage;
        private set 
        { 
            _statusMessage = value; 
            OnPropertyChanged();
        }
    }

    private StatusId _statusId;
    public StatusId StatusId
    {
        get => _statusId;
        private set 
        { 
            _statusId = value; 
            OnPropertyChanged();
        }
    }

    private bool _canAuthenticate;
    public bool CanAuthenticate
    {
        get => _canAuthenticate;
        set 
        { 
            _canAuthenticate = value; 
            OnPropertyChanged();
        }
    }

    private readonly Dictionary<string, List<string>> _errors = new Dictionary<string, List<string>>();
    public bool HasErrors => _errors.Count > 0;

    public event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged;
    public event PropertyChangedEventHandler? PropertyChanged;

    public MainViewModel()
    {
        HashAlgorithm = HashAlgorithmName.SHA256;
        StatusId = StatusId.AwaitInput;
        StatusMessage = StatusMessages.AwaitInput;
        FilePath = string.Empty;
        ReferenceFileHash = string.Empty;
        ComputedFileChecksumEntry = ChecksumEntry.Empty;
    }

    public async ValueTask ComputeFileHashAsync()
    {
        if (HasPropertyErrors(nameof(FilePath)))
        {
            throw new InvalidOperationException("File path is not valid.");
        }

        if (string.IsNullOrWhiteSpace(FilePath))
        {
            throw new InvalidOperationException("File path is not set.");
        }

        ComputedFileChecksumEntry = await _fileAuthenticator.ComputeFileHashAsync(FilePath, HashAlgorithm);
        CheckCanAuthenticate();
    }

    public async Task AuthenticateFile()
    {
        if (!CanAuthenticate)
        {
            return;
        }

        bool isAuthentic = _fileAuthenticator.IsAuthentic(ComputedFileChecksumEntry, _referenceChecksumEntry);
        StatusId = isAuthentic ? StatusId.Passed : StatusId.Failed;
        StatusMessage = isAuthentic ? StatusMessages.FileIsAuthentic : StatusMessages.FileIsNotAuthentic;
    }

    private void CheckCanAuthenticate()
    {
        CanAuthenticate = !HasErrors 
            && _referenceChecksumEntry.IsValid
            && _computedFileChecksumEntry.IsValid;
    }

    protected bool IsValidProperty<T>(T value, Func<T, ValidationResult> isValidFunction, [CallerMemberName] string? propertyName = null)
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace(propertyName);
        ArgumentNullException.ThrowIfNull(isValidFunction);

        ValidationResult validationResult = isValidFunction.Invoke(value);
        if (!validationResult.IsValid)
        {
            foreach (string errorMessage in validationResult.ErrorMessages ?? ImmutableList<string>.Empty)
            {
                AddError(propertyName, errorMessage);
            }
            
            return false;
        }

        ClearErrors(propertyName);
        OnErrorsChanged(propertyName);

        StatusId = HasErrors ? StatusId.Error : StatusId.AwaitInput;
        StatusMessage = HasErrors 
            ? GetErrors(null).Cast<string>().FirstOrDefault() ?? StatusMessages.ErrorOccurred 
            : StatusMessages.AwaitInput;

        return true;
    }

    private bool HasPropertyErrors(string propertyName) => _errors.ContainsKey(propertyName);
    private void ClearErrors(string propertyName) => _errors.Remove(propertyName);
    private void AddError(string propertyName, string errorMessage) => _errors[propertyName].Add(errorMessage);

    protected virtual void OnErrorsChanged([CallerMemberName] string? propertyName = null) => ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(propertyName));
    protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    public IEnumerable GetErrors(string? propertyName) => propertyName is null 
        ? _errors.Values.SelectMany(x => x) ?? Enumerable.Empty<string>()
        : _errors.GetValueOrDefault(propertyName) ?? Enumerable.Empty<string>();
}

public readonly record struct ValidationResult(bool IsValid, IImmutableList<string>? ErrorMessages = null)
{
    public static ValidationResult ValidResult => new ValidationResult(true);
}
