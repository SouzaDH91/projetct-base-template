using ProjectBaseNetCore10.Domain.Entities.Identity;
using System.Collections.Generic;
using System.Net.Mail;
using System.Threading.Tasks;

namespace ProjectBaseNetCore10.Domain.Interfaces.Services.Base
{
	public interface IEmailService
	{
		Task SendEmailAsync(string subject, string body, List<string> to, List<string> cc = null, List<string> bcc = null, List<Attachment> attachments = null, bool isBodyHtml = true);
		Task Example(ApplicationUser applicationUser);
		Task CodeChangePassword(string email, string code);
	}
}
