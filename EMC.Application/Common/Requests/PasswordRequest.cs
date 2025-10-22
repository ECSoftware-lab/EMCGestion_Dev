namespace EMC.Application.Common.Requests
{
    public record PasswordRequest
        (
        string Password,
        string ConfirmPassword
        );
}
