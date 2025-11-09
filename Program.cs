using e_shopAssignment.E_Shop.Context;
using e_shopAssignment.E_Shop.Models;
using Microsoft.EntityFrameworkCore;

namespace e_shopAssignment
{
    public class Program
    {
        private static object product;

        static void Main(string[] args)
        {
            EShopDbContext _context = new EShopDbContext();

            // = Categorie =
            var cat = new Categorie()
            {
                CategoryName = "Electronics"
            };
            _context.Categories.Add(cat);
            _context.SaveChanges();

            // = Customer =
            var cust = new Customer()
            {
                Name = "Ahmed Ali",
                Email = "ahmed@gmail.com",
                Phone = "90000000"
            };
            _context.Customers.Add(cust);
            _context.SaveChanges();

            // = Product =
            var prod = new Product()
            {
                Name = "Laptop Dell",
                Description = "Laptop Dell Inspiron 16GB RAM, 512GB SSD",
                Price = 1200.50m,
                CategoryID = cat.CategoryID // ربط بالـ Categorie
            };
            _context.Products.Add(prod);
            _context.SaveChanges();

            // = Order =
            var ord = new Order()
            {
                OrderDate = DateTime.Now,
                TotalPrice = 150.75m,
                CustomerID = cust.CustomerID // ربط بالـ Customer
            };
            _context.Orders.Add(ord);
            _context.SaveChanges();

            // = OrderItem =
            var item = new OrderItem()
            {
                Quantity = 2,
                Price = 50m,
                OrderID = ord.OrderID,     // ربط بالـ Order
                ProductID = prod.ProductID // ربط بالـ Product
            };
            _context.OrderItems.Add(item);
            _context.SaveChanges();

            // = Payment =
            var pay = new Payment()
            {
                PaymentMethod = "Visa",
                CardNumber = "4111111111111111",
                ExpirationDate = "12/2026",
                CVV = "123",
                CustomerID = cust.CustomerID // ربط بالـ Customer
            };
            _context.Payments.Add(pay);
            _context.SaveChanges();

            // = Review =
            var rev = new Review()
            {
                Rating = 5,
                Comments = "Excellent product, very satisfied!",
                CustomerID = cust.CustomerID,  // ربط بالـ Customer
                ProductID = prod.ProductID     // ربط بالـ Product
            };
            _context.Reviews.Add(rev);
            _context.SaveChanges();

            // = ShippingAddresse =
            var address = new ShippingAddresse()
            {
                Street = "123 Main Street",
                City = "Muscat",
                State = "Muscat Governorate",
                Country = "Oman",
                PostalCode = "12345",
                CustomerID = cust.CustomerID // ربط بالـ Customer
            };
            _context.ShippingAddresses.Add(address);
            _context.SaveChanges();

            Console.WriteLine("All inserts completed successfully!");






        }
    }
    
}
