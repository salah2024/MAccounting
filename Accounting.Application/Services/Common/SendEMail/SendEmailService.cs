using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Accounting.Application.Services.Common.SendEMail;

public class SendEmailService()
{
    public static async Task SendEmailAsync(string receiver, string subject, string message)
    {
        string smtpServer = "ghaffari-iq.com";
        const int smtpPort = 587; // یا 465 برای SSL
        const string smtpUsername = "do-not-reply@ghaffari-iq.com";
        const string smtpPassword = "fje@gj*fLUl22";

        const string fromEmail = smtpUsername;

        try
        {
            var smtpClient = new SmtpClient(smtpServer, smtpPort)
            {
                Credentials = new NetworkCredential(smtpUsername, smtpPassword),
                EnableSsl = true
            };

            var mail = new MailMessage
            {
                From = new MailAddress(fromEmail),
                Subject = subject,
                Body = message,
                IsBodyHtml = true // ✅ فعال کردن HTML در ایمیل
            };
            mail.To.Add(receiver);
            await smtpClient.SendMailAsync(mail);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            if (ex.InnerException != null)
            {
                Console.WriteLine($"Inner Exception: {ex.InnerException.Message}");
            }
        }
    }
}
