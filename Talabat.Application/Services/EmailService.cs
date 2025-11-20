using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Application.Interfaces;

namespace Talabat.Application.Services
{
    public class EmailService : IEmailService
    {
        private readonly ILogger<EmailService> _logger;

        public EmailService(ILogger<EmailService> logger)
        {
            _logger = logger;
        }

        public async Task SendToAllUsersAsync(string subject, string body)
        {
            _logger.LogInformation($" Sending email to all users: {subject}");
            await Task.Delay(100);
        }
    }
}
