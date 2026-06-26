using System;
using System.Collections.Generic;
using EnterpriseAgentApi.Models;

namespace EnterpriseAgentApi.Data
{
    public static class EcommerceData
    {
        public static List<Category> Categories { get; } = new();
        public static List<Customer> Customers { get; } = new();
        public static List<Product> Products { get; } = new();
        public static List<Order> Orders { get; } = new();
        public static List<OrderItem> OrderItems { get; } = new();
        public static List<Payment> Payments { get; } = new();
        public static List<Shipment> Shipments { get; } = new();
        public static List<Return> Returns { get; } = new();
        public static List<Review> Reviews { get; } = new();

        static EcommerceData()
        {
            var random = new Random(99);
            var refDate = new DateTime(2026, 6, 26);

            // Categories
            for (int i = 1; i <= 30; i++)
            {
                Categories.Add(new Category { CategoryId = i, CategoryName = $"Category_{i}" });
            }

            // Customers
            string[] cities = { "New York", "Chicago", "Dallas", "Miami", "Seattle" };
            for (int i = 1; i <= 3000; i++)
            {
                Customers.Add(new Customer
                {
                    CustomerId = i,
                    CustomerName = $"Customer_{i}",
                    Email = $"customer{i}@mail.com",
                    City = cities[random.Next(cities.Length)],
                    SignupDate = refDate.AddDays(-random.Next(30, 1500)).ToString("yyyy-MM-dd")
                });
            }

            // Products
            for (int i = 1; i <= 1000; i++)
            {
                Products.Add(new Product
                {
                    ProductId = i,
                    ProductName = $"Product_{i}",
                    CategoryId = random.Next(1, 31),
                    Price = random.Next(20, 2001),
                    Stock = random.Next(0, 501)
                });
            }

            // Orders
            string[] orderStatuses = { "Pending", "Shipped", "Delivered", "Cancelled" };
            for (int i = 1; i <= 20000; i++)
            {
                Orders.Add(new Order
                {
                    OrderId = i,
                    CustomerId = random.Next(1, 3001),
                    OrderDate = refDate.AddDays(-random.Next(1, 366)).ToString("yyyy-MM-dd"),
                    Status = orderStatuses[random.Next(orderStatuses.Length)]
                });
            }

            // Order Items
            for (int i = 1; i <= 60000; i++)
            {
                OrderItems.Add(new OrderItem
                {
                    OrderItemId = i,
                    OrderId = random.Next(1, 20001),
                    ProductId = random.Next(1, 1001),
                    Quantity = random.Next(1, 6)
                });
            }

            // Payments
            string[] paymentMethods = { "Card", "UPI", "NetBanking", "Wallet" };
            string[] paymentStatuses = { "Success", "Failed", "Refunded" };
            for (int i = 1; i <= 20000; i++)
            {
                Payments.Add(new Payment
                {
                    PaymentId = i,
                    OrderId = i,
                    PaymentMethod = paymentMethods[random.Next(paymentMethods.Length)],
                    PaymentStatus = paymentStatuses[random.Next(paymentStatuses.Length)],
                    Amount = random.Next(50, 5001)
                });
            }

            // Shipments
            string[] carriers = { "FedEx", "DHL", "UPS", "BlueDart" };
            string[] shipmentStatuses = { "Packed", "In Transit", "Delivered" };
            for (int i = 1; i <= 20000; i++)
            {
                Shipments.Add(new Shipment
                {
                    ShipmentId = i,
                    OrderId = i,
                    Carrier = carriers[random.Next(carriers.Length)],
                    ShipmentStatus = shipmentStatuses[random.Next(shipmentStatuses.Length)],
                    DeliveryDays = random.Next(1, 11)
                });
            }

            // Returns
            string[] returnReasons = { "Damaged", "Wrong Item", "Late Delivery", "No Need" };
            for (int i = 1; i <= 5000; i++)
            {
                Returns.Add(new Return
                {
                    ReturnId = i,
                    OrderId = random.Next(1, 20001),
                    Reason = returnReasons[random.Next(returnReasons.Length)],
                    RefundAmount = random.Next(20, 3001)
                });
            }

            // Reviews
            for (int i = 1; i <= 15000; i++)
            {
                Reviews.Add(new Review
                {
                    ReviewId = i,
                    CustomerId = random.Next(1, 3001),
                    ProductId = random.Next(1, 1001),
                    Rating = random.Next(1, 6),
                    ReviewDate = refDate.AddDays(-random.Next(1, 366)).ToString("yyyy-MM-dd")
                });
            }
        }
    }
}
