namespace BionicFileAuthenticityChecker.Main;

public enum StatusId
{
    Undefined = 0,
    AwaitInput,
    AuthenticationPassed,
    AuthenticationFailed,
    Error,
    Computing,
    Computed,
    Authenticating
}