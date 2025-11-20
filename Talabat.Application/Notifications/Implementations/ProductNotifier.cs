using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Application.Notifications.Events;
using Talabat.Application.Notifications.Interfaces;

namespace Talabat.Application.Notifications.Implementations
{
    public class ProductNotifier : IProductNotifier
    {
        private readonly List<IProductObserver> _observers = new();
        private readonly ILogger<ProductNotifier> _logger;

        public ProductNotifier(
            ILogger<ProductNotifier> logger,
            IEnumerable<IProductObserver> observers) 
        {
            _logger = logger;

            //  observers أوتوماتيك
            foreach (var observer in observers)
            {
                if (!_observers.Contains(observer))
                {
                    _observers.Add(observer);
                    _logger.LogInformation($" Observer attached: {observer.GetType().Name}");
                }
            }

            _logger.LogInformation($" ProductNotifier initialized with {_observers.Count} observers");
        }

        public void Attach(IProductObserver observer)
        {
            if (!_observers.Contains(observer))
            {
                _observers.Add(observer);
                _logger.LogInformation($"Observer attached: {observer.GetType().Name}");
            }
        }

        public void Detach(IProductObserver observer)
        {
            _observers.Remove(observer);
            _logger.LogInformation($"❌ Observer detached: {observer.GetType().Name}");
        }

        public async Task NotifyAllAsync(ProductCreatedEvent productEvent)
        {
            _logger.LogInformation($"Notifying {_observers.Count} observers about product: {productEvent.ProductName}");

            if (_observers.Count == 0)
            {
                _logger.LogWarning("No observers to notify!");
                return;
            }

            var tasks = _observers.Select(observer =>
            {
                return Task.Run(async () =>
                {
                    try
                    {
                        await observer.NotifyAsync(productEvent);
                        _logger.LogInformation($" {observer.GetType().Name} completed successfully");
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $" Error in observer {observer.GetType().Name}");
                    }
                });
            });

            await Task.WhenAll(tasks);

            _logger.LogInformation($"All notifications sent for product: {productEvent.ProductName}");
        }
    }
}
