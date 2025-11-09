using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace e_shopAssignment.E_Shop.Models
{
    public class Payment
    {
        [Key]
        public int PaymentID { get; set; }
        public string PaymentMethod { get; set; }
        public string CardNumber { get; set; }
        public string ExpirationDate { get; set; }
        public string CVV { get; set; }

        //Customer
        [ForeignKey(nameof(Customer))]
        public int CustomerID { get; set; }
        public Customer Customer { get; set; }

        
    }
}
