using EMC.BuildingBlocks.Dtos;
using EMC.BuildingBlocks.Interfaces;
using MailKit.Net.Smtp;
using MimeKit;

namespace EMC.Infrastructure.Helpers
{
    public class MailHelper : IMailHelper
    {
        public async Task<TResponse> SendMailAsync(string toName, string toEmail, string subject, string body, Dictionary<string, string> smtpConfig)
        {
            try
            {
                var from = smtpConfig.GetValueOrDefault("Mail:From");
                var name = smtpConfig.GetValueOrDefault("Mail:Name");
                var smtp = smtpConfig.GetValueOrDefault("Mail:Smtp");
                var port = smtpConfig.GetValueOrDefault("Mail:Port");
                var password = smtpConfig.GetValueOrDefault("Mail:Password");

                var message = new MimeMessage();
                message.From.Add(new MailboxAddress(name, from));
                message.To.Add(new MailboxAddress(toName, toEmail));
                message.Subject = subject;

                var bodyBuilder = new BodyBuilder { HtmlBody = body };
                message.Body = bodyBuilder.ToMessageBody();

                using var client = new SmtpClient();
                await client.ConnectAsync(smtp, int.Parse(port), false);
                await client.AuthenticateAsync(from, password);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);

                return new TResponse { IsSuccess = true };
            }
            catch (Exception ex)
            {
                return new TResponse
                {
                    IsSuccess = false,
                    Message = ex.Message,
                    Result = ex
                };
            }
        }
    }

}
