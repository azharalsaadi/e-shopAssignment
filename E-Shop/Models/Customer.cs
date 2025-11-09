using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace e_shopAssignment.E_Shop.Models
{
    public class Customer
    {
        [Key]
        public int CustomerID { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }

        public ICollection<Order> orders { get; set; } = new List<Order>();
        public ICollection<ShippingAddresse> shippingAddresses { get; set; } = new List<ShippingAddresse>();
        public ICollection<Payment> payments { get; set; }= new List<Payment>();
        public ICollection<Review> revieus { get; set; }=   new List<Review>();
        
    }
}
