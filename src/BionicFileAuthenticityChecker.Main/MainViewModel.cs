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
using System.Security.Authentication;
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

            if (string.IsNullOrWhiteSpace(value))
            {
                ResetState();
            }
            else
            {
                _ = IsValidProperty(value, ValidateFilePath, nameof(FilePath));
            }

            OnPropertyChanged();
        }
    }

    private void ResetState()
    {
        ComputedFileChecksumEntry = ChecksumEntry.Empty;
        StatusId = StatusId.AwaitInput;
        StatusMessage = StatusMessages.AwaitInput;
        UpdateCanAuthenticate();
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
            UpdateCanAuthenticate();
        }
    }

    public ReadOnlyObservableCollection<string> HashAlgorithmNames { get; } = new([.. Main.HashAlgorithmNames.DisplayNames]);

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
            UpdateCanAuthenticate();
        }
    }

    private void ClearRefereceneFileHash()
    {
        _referenceChecksumEntry = ChecksumEntry.Empty;
        OnPropertyChanged(nameof(ReferenceFileHash));
        UpdateCanAuthenticate();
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

    private bool _isBusy;
    public bool IsBusy
    {
        get => _isBusy;
        set
        {
            _isBusy = value;
            OnPropertyChanged();
        }
    }

    private readonly Dictionary<string, List<string>> _errors = new Dictionary<string, List<string>>();
    public bool HasErrors => _errors.Count > 0;

    public event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged;
    public event PropertyChangedEventHandler? PropertyChanged;

    public MainViewModel()
    {
        _fileAuthenticator = new FileAuthenticator();
        HashAlgorithm = HashAlgorithmName.SHA256;
        _statusId = StatusId.AwaitInput;
        _statusMessage = StatusMessages.AwaitInput;
        _filePath = string.Empty;
        _referenceChecksumEntry = ChecksumEntry.Empty;
        _computedFileChecksumEntry = ChecksumEntry.Empty;
    }

    public async ValueTask ComputeFileHashAsync()
    {
        if (string.IsNullOrWhiteSpace(FilePath))
        {
            return;
        }

        SetIsBusy(StatusId.Computing);

        if (HasPropertyErrors(nameof(FilePath)))
        {
            throw new InvalidOperationException("File path is not valid.");
        }

        string? resultMessage = null;
        StatusId resultStatusId = StatusId.Undefined;

        try
        {
            ComputedFileChecksumEntry = await _fileAuthenticator.ComputeFileHashAsync(FilePath, HashAlgorithm);
        }
        catch (Exception ex) when (
            ex is IOException 
            || ex is UnauthorizedAccessException 
            || ex is NotSupportedException 
            || ex is ArgumentException 
            || ex is ArgumentNullException 
            || ex is CryptographicException 
            || ex is PlatformNotSupportedException
            || ex is OperationCanceledException)
        {
            resultStatusId = StatusId.Error;
            resultMessage = $"Error computing file hash: {ex.Message}";
        }
        finally
        {
            resultStatusId = resultStatusId is StatusId.Undefined
                ? ComputedFileChecksumEntry.IsValid 
                    ? StatusId.Computed 
                    : StatusId.Error
                : resultStatusId;
            ClearIsBusy(resultStatusId, resultMessage);
            if (CanAuthenticate)
            {
                AuthenticateFile();
            }
        }
    }

    public void AuthenticateFile()
    {
        if (!CanAuthenticate)
        {
            return;
        }
        
        bool isAuthentic = false;
        StatusId resultStatusId = StatusId.Undefined;

        try
        {
            SetIsBusy(StatusId.Authenticating);

            isAuthentic = _fileAuthenticator.IsAuthentic(ComputedFileChecksumEntry, _referenceChecksumEntry);
            resultStatusId = isAuthentic
                ? StatusId.AuthenticationPassed
                : StatusId.AuthenticationFailed;
        }
        finally
        {
            ClearIsBusy(resultStatusId);
            if (isAuthentic)
            {
                ClearRefereceneFileHash();
            }
        }
    }

    private void SetIsBusy(StatusId statusId, string? message = null)
    {
        IsBusy = true;
        StatusId = statusId;
        StatusMessage = string.IsNullOrWhiteSpace(message)
            ? GetStatusMessageFromStausId(statusId)
            : message;
    }

    private void ClearIsBusy(StatusId statusId, string? message = null)
    {
        IsBusy = false;
        StatusId = statusId;
        StatusMessage = string.IsNullOrWhiteSpace(message) 
            ? GetStatusMessageFromStausId(statusId)
            : message;
    }

    private static string GetStatusMessageFromStausId(StatusId statusId) => statusId switch
    {
        StatusId.Computing => StatusMessages.ComputingHash,
        StatusId.Authenticating => StatusMessages.Authenticating,
        StatusId.AwaitInput => StatusMessages.AwaitInput,
        StatusId.AuthenticationPassed => StatusMessages.FileIsAuthentic,
        StatusId.AuthenticationFailed => StatusMessages.FileIsNotAuthentic,
        StatusId.Error => StatusMessages.ErrorOccurred,
        StatusId.Computed => StatusMessages.ComputedHash,
        _ => throw new NotSupportedException()
    };

    private void UpdateCanAuthenticate()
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
