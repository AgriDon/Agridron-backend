using Agridron.Backend.API.Shared.Domain.Model;

namespace Agridron.Backend.API.IAM.Domain.Model.Errors;

/// <summary>Catalog of expected domain and application errors for the IAM context.</summary>
public static class IamErrors
{
    public static readonly Error FullNameRequired =
        Error.Validation("UserFullNameRequired", "Full name is required.");

    public static readonly Error FullNameTooLong =
        Error.Validation("UserFullNameTooLong", "Full name cannot exceed 150 characters.");

    public static readonly Error EmailRequired =
        Error.Validation("UserEmailRequired", "Email address is required.");

    public static readonly Error EmailTooLong =
        Error.Validation("UserEmailTooLong", "Email address cannot exceed 255 characters.");

    public static readonly Error EmailInvalid =
        Error.Validation("UserEmailInvalid", "Email address format is invalid.");

    public static readonly Error PasswordRequired =
        Error.Validation("UserPasswordRequired", "Password is required.");

    public static readonly Error PasswordTooShort =
        Error.Validation("UserPasswordTooShort", "Password must be at least 8 characters long.");

    public static readonly Error PasswordTooLong =
        Error.Validation("UserPasswordTooLong", "Password cannot exceed 128 characters.");

    public static readonly Error PasswordTooWeak =
        Error.Validation(
            "UserPasswordTooWeak",
            "Password must be at least 8 characters and include uppercase, lowercase, a digit, and a special character.");

    public static readonly Error PasswordHashRequired =
        Error.Validation("UserPasswordHashRequired", "Password hash is required.");

    public static readonly Error PhoneNumberTooLong =
        Error.Validation("UserPhoneNumberTooLong", "Phone number cannot exceed 30 characters.");

    public static readonly Error UserIdInvalid =
        Error.Validation("UserIdInvalid", "User identifier must be greater than zero.");

    public static readonly Error InvalidVerificationToken =
        Error.Validation("InvalidVerificationToken", "The verification link is invalid or has expired.");

    public static readonly Error InvalidCredentials =
        Error.Unauthorized("InvalidCredentials", "Invalid email or password.");

    public static readonly Error UserInactive =
        Error.Forbidden("UserInactive", "The user account is inactive.");

    public static readonly Error EmailNotVerified =
        Error.Forbidden(
            "EmailNotVerified",
            "You must verify your email address before signing in. Please check your inbox.");

    public static readonly Error JwtSecretNotConfigured =
        Error.Unexpected("JwtSecretNotConfigured", "JWT signing key is not configured.");

    public static Error InvalidRole(string role) =>
        Error.Validation("UserRoleInvalid", $"Role '{role}' is not valid.");

    public static Error EmailAlreadyExists(string email) =>
        Error.Conflict("EmailAlreadyExists", $"An account with email '{email}' already exists.");

    public static Error UserNotFound(long id) =>
        Error.NotFound("UserNotFound", $"User with id {id} was not found.");

    public static Error UserNotFoundByEmail(string email) =>
        Error.NotFound("UserNotFound", $"No user registered with email '{email}' was found.");

    public static Error ForbiddenProfileAccess(long targetUserId) =>
        Error.Forbidden(
            "ForbiddenProfileAccess",
            $"You do not have permission to modify user with id {targetUserId}.");
}
