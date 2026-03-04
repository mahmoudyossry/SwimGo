using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Hosting;
using SwimGo.Application.Services.Interfaces;
using SwimGo.Core;
using Hangfire;

namespace SwimGo.Application.Services
{
    public class EmailService : IEmailService
    {
        private readonly AppSettingsConfiguration settings;

        public EmailService(AppSettingsConfiguration settings)
        {
            this.settings = settings;
        }

        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            if (string.IsNullOrEmpty(email))
                return;
            NetworkCredential basicCredential = new NetworkCredential(settings.EmailSettings.SenderName, settings.EmailSettings.Password);
            var MailServer = settings.EmailSettings.MailServer;
            var Password = settings.EmailSettings.Password;
            var Sender = settings.EmailSettings.Sender;
            var MailPort = settings.EmailSettings.MailPort;
            var SenderName = settings.EmailSettings.SenderName;
            var IsEnableSSL = settings.EmailSettings.IsEnableSSL;

            var fromAddress = new MailAddress(Sender);
            var toAddress = new MailAddress(email);

            var smtp = new SmtpClient
            {
                Host = MailServer,
                Port = MailPort,
                EnableSsl = IsEnableSSL,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = basicCredential
            };

            using (var message = new MailMessage(fromAddress, toAddress)
            {
                Subject = subject,
                Body = htmlMessage,
                IsBodyHtml = true
            })
            {
                try
                {
                    if(!string.IsNullOrEmpty(email))
                        await smtp.SendMailAsync(message);
                }
                catch (Exception)
                {
                    throw;
                }
            }

        }
        public void QueueEmail( string toAddress, string subject, string htmlMessage)
        {
            BackgroundJob.Enqueue(() => SendEmailAsync( toAddress, subject, htmlMessage));
        }
        //public void SendEmailUsingSendGrid(string EmTo, string EmSubj, string EmMsg)
        //{
        //    string emFrom = _configuration["GridEmailInfo:SenderEmail"];
        //    NetworkCredential basicCredential = new NetworkCredential(_configuration["GridEmailInfo:ApiKey"], _configuration["GridEmailInfo:Password"]);

        //    MailAddress from = new MailAddress(emFrom, "AC-Training Center");
        //    MailAddress to = new MailAddress(EmTo);

        //    SmtpClient smtpClient = new SmtpClient();
        //    smtpClient.Host = _configuration["GridEmailInfo:Host"];
        //    smtpClient.Port = int.Parse(_configuration["GridEmailInfo:Port"]);
        //    smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;
        //    smtpClient.UseDefaultCredentials = false;
        //    smtpClient.Credentials = basicCredential;
        //    smtpClient.EnableSsl = true;

        //    MailMessage mailMessage = new MailMessage();
        //    mailMessage.To.Add(to);
        //    mailMessage.From = from;
        //    mailMessage.Subject = EmSubj;
        //    mailMessage.Body = EmMsg;
        //    mailMessage.IsBodyHtml = true;

        //    try
        //    {
        //        smtpClient.Send(mailMessage);
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //}

        //public void SendEmaiWithFilelUsingSendGrid(string EmTo, string EmSubj, string EmMsg, List<string> files)
        //{
        //    string emFrom = _configuration["GridEmailInfo:SenderEmail"];
        //    NetworkCredential basicCredential = new NetworkCredential(_configuration["GridEmailInfo:ApiKey"], _configuration["GridEmailInfo:Password"]);

        //    MailAddress from = new MailAddress(emFrom, "AC-Training Center");
        //    MailAddress to = new MailAddress(EmTo);

        //    SmtpClient smtpClient = new SmtpClient();
        //    smtpClient.Host = _configuration["GridEmailInfo:Host"];
        //    smtpClient.Port = int.Parse(_configuration["GridEmailInfo:Port"]);
        //    smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network;
        //    smtpClient.UseDefaultCredentials = false;
        //    smtpClient.Credentials = basicCredential;
        //    smtpClient.EnableSsl = true;

        //    MailMessage mailMessage = new MailMessage();
        //    mailMessage.To.Add(to);
        //    mailMessage.From = from;
        //    mailMessage.Subject = EmSubj;
        //    mailMessage.Body = EmMsg;
        //    mailMessage.IsBodyHtml = true;
        //    System.Net.Mail.Attachment attachment;
        //    if (files != null)
        //    {
        //        foreach (var file in files)
        //        {
        //            attachment = new System.Net.Mail.Attachment(_env.WebRootPath + file);
        //            mailMessage.Attachments.Add(attachment);
        //        }
        //    }

        //    try
        //    {
        //        smtpClient.Send(mailMessage);
        //    }
        //    catch (Exception)
        //    {
        //        throw;
        //    }
        //}
    }
}
