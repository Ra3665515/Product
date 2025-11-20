using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Application.Notifications.Events;

namespace Talabat.Application.Notifications.Interfaces
{
    public interface IProductNotifier
    {
        void Attach(IProductObserver observer);
        void Detach(IProductObserver observer);
        Task NotifyAllAsync(ProductCreatedEvent productEvent);
    }
}
