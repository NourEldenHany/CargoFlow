using CargoFlow.Api.Common.Results;

namespace CargoFlow.Api.Features.Users;

public static class UserErrors
{
    public static readonly Error EmailTaken = new(
        "Users.EmailTaken",
        "Email is already registered.",
        ErrorType.Conflict);

    public static readonly Error RoleNotAllowed = new(
        "Users.RoleNotAllowed",
        "This role cannot be assigned.",
        ErrorType.Validation);
}
