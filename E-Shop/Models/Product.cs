using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace e_shopAssignment.E_Shop.Models
{
    public class Product
    {
        [Key]
        public int ProductID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public ICollection<OrderItem> orderItems { get; set; }= new List<OrderItem>();
        public ICollection<Review> revieus { get; set; }= new List<Review>();

        //Categorie
        [ForeignKey(nameof(Categorie))]
        public int CategoryID { get; set; }
        public Categorie Categorie { get; set; }
    }
}
