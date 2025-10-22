namespace EMC.Application.Common.Requests
{
    public record UserRequest
        (
        string? UserId,
        int? CompanyId,
         string? UserName
        );
}
