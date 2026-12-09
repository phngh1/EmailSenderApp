using MailKit.Net.Smtp;
using MailKit.Security;

namespace EmailSenderApp.EmailSenderApp
{
    internal static class Authentication
    {
        private const string SmtpHost = "smtp.gmail.com";
        private const int SmtpPort = 587;

        public static async Task<(bool Success, string ErrorMessage)> VerifyGmailAsync(string email, string appPassword)
        {
            string normalizedPassword = appPassword.Replace(" ", string.Empty);

            using var client = new SmtpClient();
            try
            {
                await client.ConnectAsync(SmtpHost, SmtpPort, SecureSocketOptions.StartTls);
                await client.AuthenticateAsync(email.Trim(), normalizedPassword);
                await client.DisconnectAsync(true);
                return (true, string.Empty);
            }
            catch (AuthenticationException)
            {
                return (false, "Invalid email or app password.");
            }
            catch (Exception ex)
            {
                return (false, $"Failed to connect: {ex.Message}");
            }
        }
    }
}
