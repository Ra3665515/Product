using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Talabat.Core.Entities.Application.Orders
{
    public class PaymentMethod : BaseEntity<int>
    {
        public PaymentMethod()
        {
        }

        public PaymentMethod(string name, string description, bool isActive = true)
        {
            Name = name;
            Description = description;
            IsActive = isActive;
        }

        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; } = true;

        public virtual ICollection<Order> Orders { get; set; } = new HashSet<Order>();

    }
}
