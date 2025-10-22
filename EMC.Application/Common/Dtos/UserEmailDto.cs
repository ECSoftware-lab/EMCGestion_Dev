using EMC.Application.Common.Mappings;
using EMC.Application.Feature.User.Commands.CommandEmailConfirm;
using EMC.Application.Feature.User.Commands.CommandEmailResend;
using EMC.Application.Feature.User.Commands.CommandPasswordRecover;

namespace EMC.Application.Common.Dtos
{
    public class UserEmailDto : IMapFrom<EmailConfirmCommand>, IMapFrom<EmailResendCommand>, IMapFrom<PasswordRecoverCommand>
    {
        public string? UserId { get; set; }
        public string Email { get; set; }
        public Guid CompanyId { get; set; }
        public string? Token { get; set; }
    }
}
