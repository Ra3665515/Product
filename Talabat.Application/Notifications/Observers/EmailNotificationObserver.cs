using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Application.Interfaces;
using Talabat.Application.Notifications.Events;
using Talabat.Application.Notifications.Interfaces;

namespace Talabat.Application.Notifications.Observers
{
    public class EmailNotificationObserver : IProductObserver
    {
        private readonly ILogger<EmailNotificationObserver> _logger;
        private readonly IEmailService _emailService;

        public EmailNotificationObserver(ILogger<EmailNotificationObserver> logger, IEmailService emailService)
        {
            _logger = logger;
            _emailService = emailService;
        }

        public async Task NotifyAsync(ProductCreatedEvent productEvent)
        {
            try
            {
                var subject = $"New Product: {productEvent.ProductName}";
                var body = $"New product {productEvent.ProductName} added with price ${productEvent.Price}";

                await _emailService.SendToAllUsersAsync(subject, body);
                _logger.LogInformation($"Email notification sent for product: {productEvent.ProductName}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Failed to send email notification for product: {productEvent.ProductName}");
            }
        }
    }
}
