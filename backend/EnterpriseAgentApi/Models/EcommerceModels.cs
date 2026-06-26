using System;

namespace EnterpriseAgentApi.Models
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string SignupDate { get; set; } = string.Empty; // Format: YYYY-MM-DD
    }

    public class Category
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
    }

    public class Product
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
    }

    public class Order
    {
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public string OrderDate { get; set; } = string.Empty; // Format: YYYY-MM-DD
        public string Status { get; set; } = string.Empty; // Pending, Shipped, Delivered, Cancelled
    }

    public class OrderItem
    {
        public int OrderItemId { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
    }

    public class Payment
    {
        public int PaymentId { get; set; }
        public int OrderId { get; set; }
        public string PaymentMethod { get; set; } = string.Empty; // Card, UPI, NetBanking, Wallet
        public string PaymentStatus { get; set; } = string.Empty; // Success, Failed, Refunded
        public decimal Amount { get; set; }
    }

    public class Shipment
    {
        public int ShipmentId { get; set; }
        public int OrderId { get; set; }
        public string Carrier { get; set; } = string.Empty; // FedEx, DHL, UPS, BlueDart
        public string ShipmentStatus { get; set; } = string.Empty; // Packed, In Transit, Delivered
        public int DeliveryDays { get; set; }
    }

    public class Return
    {
        public int ReturnId { get; set; }
        public int OrderId { get; set; }
        public string Reason { get; set; } = string.Empty; // Damaged, Wrong Item, Late Delivery, No Need
        public decimal RefundAmount { get; set; }
    }

    public class Review
    {
        public int ReviewId { get; set; }
        public int CustomerId { get; set; }
        public int ProductId { get; set; }
        public int Rating { get; set; }
        public string ReviewDate { get; set; } = string.Empty; // Format: YYYY-MM-DD
    }
}
