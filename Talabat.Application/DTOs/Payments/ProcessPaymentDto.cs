using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Talabat.Application.DTOs.Payments
{
    //public class ProcessPaymentDto
    //{
    //    [Required]
    //    public string PaymentMethod { get; set; }
    //    [Required]

    //    public int OrderId { get; set; }


    //    [Required]
    //    public string CustomerEmail { get; set; }

    //    public Dictionary<string, object> PaymentData { get; set; } = new();
    //}
    public class ProcessPaymentDto
    {
        [Required]
        public string PaymentMethod { get; set; }

   

        public int OrderId { get; set; }
        public string CustomerEmail { get; set; }
        public Dictionary<string, object> PaymentData { get; set; } = new();

        public int? OrderEntityId { get; set; }
    }

}
