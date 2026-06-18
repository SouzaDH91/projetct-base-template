using Microsoft.Extensions.Options;
using ProjectBaseNetCore10.Domain.Entities.Identity;
using ProjectBaseNetCore10.Domain.Interfaces;
using ProjectBaseNetCore10.Domain.Interfaces.Services.Base;
using ProjectBaseNetCore10.Domain.Models;
using ProjectBaseNetCore10.Domain.Models.AppSettings;
using System.Net;
using System.Net.Mail;
using System.Text;

namespace ProjectBaseNetCore10.Service.Service.Base
{
	public class EmailService : BaseService, IEmailService
	{
		private readonly SmtpSettings _smtpSettings;

		public EmailService(IOptions<AppSettings> appSettings, IErrorService erro, INotificationBroadcaster broadcaster) : base(erro, broadcaster)
		{
			_smtpSettings = AppSettings.Smtp;
		}

		public async Task SendEmailAsync(string subject, string body, List<string> to, List<string> cc = null, List<string> bcc = null, List<Attachment> attachments = null, bool isBodyHtml = true)
		{
			try
			{
				string host = _smtpSettings.Server;
				int port = _smtpSettings.Port;
				string fromAddress = _smtpSettings.FromAddress;
				string fromPassword = _smtpSettings.FromPassword;

				MailMessage message = new();
				to?.ForEach(x => message.To.Add(x));
				cc?.ForEach(x => message.CC.Add(x));
				bcc?.ForEach(x => message.Bcc.Add(x));
				attachments?.ForEach(x => message.Attachments.Add(x));
				message.Subject = subject;
				message.Body = body;
				message.IsBodyHtml = isBodyHtml;
				message.From = new MailAddress(fromAddress);

				using SmtpClient smtpClient = new();
				smtpClient.EnableSsl = true;
				smtpClient.Host = host;
				smtpClient.Port = port;
				smtpClient.Credentials = new NetworkCredential(fromAddress, fromPassword);

				smtpClient.EnableSsl = true;
				await smtpClient.SendMailAsync(message);
			}
			catch (Exception ex)
			{
				ErrorService.Add(new Error(ex.Message));
			}
		}

		public async Task Example(ApplicationUser applicationUser)
		{
			List<string> to = new() { applicationUser.Email };

			StringBuilder subject = new();
			subject.Append($"Exemplo - Email");

			StringBuilder body = new();
			body.Append($"<p>Olá {applicationUser.Name}, tudo bem?</p>");

			await SendEmailAsync($"{subject}", $"{body}", to);
		}

		public async Task CodeChangePassword(string email, string code)
		{
			List<string> to = new() { email };
			List<string> cc = null;

			StringBuilder subject = new();
			subject.Append($"Change password");

			StringBuilder body = new();
			body.Append($"<p>Confirmation code: {code}</p>");

			await SendEmailAsync(subject: $"{subject}", body: $"{body}", to: to, cc: cc);
		}
	}
}
