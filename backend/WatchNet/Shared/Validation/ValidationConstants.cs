namespace WatchNet.Shared.Validation;

public static class UserConstraints
{
    public const int IdMaxLength = 64;
    public const int UserNameMinLength = 3;
    public const int UserNameMaxLength = 64;
    public const int EmailMaxLength = 256;
    public const int FullNameMaxLength = 128;
    public const int ProfilePicturePathMaxLength = 256;
    public const int PhoneNumberMaxLength = 32;

    public const int PasswordMinLength = 8;
    public const int PasswordMaxLength = 128;
    public const int AuthTokenMaxLength = 1024;

    public const int MinBirthYear = 1900;
}

public static class UserListConstraints
{
    public const int NameMinLength = 2;
    public const int NameMaxLength = 100;
    public const int DescriptionMaxLength = 256;
    public const int ColorLength = 10;
    public const string ColorPattern = @"^0x[0-9A-Fa-f]{8}$";
}

public static class MediaItemConstraints
{
    public const int ImdbIdMaxLength = 16;
    public const int TitleMaxLength = 512;
    public const int OriginalTitleMaxLength = 512;
    public const int ImagePathMaxLength = 256;
}

public static class RatingConstraints
{
    public const double MinOverallScore = 1.0;
    public const double MaxOverallScore = 10.0;
    public const int OverallScorePrecision = 3;
    public const int OverallScoreScale = 1;

    public const int CommentMaxLength = 2000;

    public const int MinSubscoreValue = 1;
    public const int MaxSubscoreValue = 10;
}

