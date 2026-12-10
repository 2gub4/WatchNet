namespace WatchNet.Features.Auth;

public static class AuthEndpointsNames
{
    public const string ConfirmEmail = nameof(ConfirmEmail);
    public const string ResendEmailConfirmation = nameof(ResendEmailConfirmation);
    public const string ForgotPassword = nameof(ForgotPassword);
    public const string VerifyPasswordReset = nameof(VerifyPasswordReset);
    public const string ResetPassword = nameof(ResetPassword);
    public const string ChangePassword = nameof(ChangePassword);
    public const string GoogleLoginCallback = nameof(GoogleLoginCallback);
    public const string FacebookLoginCallback = nameof(FacebookLoginCallback);
}
