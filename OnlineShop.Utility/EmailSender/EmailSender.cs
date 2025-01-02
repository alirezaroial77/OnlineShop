using Microsoft.AspNetCore.Identity.UI.Services;

namespace OnlineShop.Utility.EmailSender;

public class EmailSender:IEmailSender
{
    public async Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        
    }
}