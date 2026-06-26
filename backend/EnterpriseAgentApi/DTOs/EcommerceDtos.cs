using System.Collections.Generic;

namespace EnterpriseAgentApi.DTOs
{
    public class CustomerSpenderDto
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public decimal TotalSpent { get; set; }
        public int OrderCount { get; set; }
    }

    public class ProductSalesDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int TotalQuantitySold { get; set; }
        public decimal TotalRevenue { get; set; }
    }

    public class CategorySalesDto
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public decimal TotalSalesAmount { get; set; }
        public int TotalQuantitySold { get; set; }
    }

    public class CustomerLifetimeValueDto
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string SignupDate { get; set; } = string.Empty;
        public int TotalOrders { get; set; }
        public decimal TotalSpent { get; set; }
        public decimal NetRefunds { get; set; }
        public decimal LifetimeValue { get; set; } // TotalSpent - NetRefunds
    }

    public class Product360Dto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public int TotalQuantitySold { get; set; }
        public decimal TotalRevenue { get; set; }
        public double AverageRating { get; set; }
        public int TotalReviews { get; set; }
        public int ReturnCount { get; set; }
    }

    public class CarrierPerformanceDto
    {
        public string Carrier { get; set; } = string.Empty;
        public int TotalShipments { get; set; }
        public double AverageDeliveryDays { get; set; }
        public int DeliveredCount { get; set; }
        public int InTransitCount { get; set; }
    }
}
