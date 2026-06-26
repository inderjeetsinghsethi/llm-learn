using System;
using System.Collections.Generic;
using System.Linq;
using EnterpriseAgentApi.Data;
using EnterpriseAgentApi.DTOs;
using EnterpriseAgentApi.Models;

namespace EnterpriseAgentApi.Services
{
    public interface IEcommerceService
    {
        // Customer
        IEnumerable<Customer> GetCustomers(int page, int pageSize);
        Customer? GetCustomerById(int id);
        IEnumerable<CustomerSpenderDto> GetTopSpenders(int count);
        IEnumerable<Customer> GetCustomersByCity(string city);
        IEnumerable<Order> GetCustomerOrders(int customerId);

        // Product
        IEnumerable<Product> GetProducts(int page, int pageSize);
        Product? GetProductById(int id);
        IEnumerable<Product> GetProductsByCategory(int categoryId);
        IEnumerable<ProductSalesDto> GetTopSellingProducts(int count);
        IEnumerable<Product> GetHighestRatedProducts(int count);
        IEnumerable<Product> GetOutOfStockProducts();

        // Category
        IEnumerable<Category> GetCategories();
        Category? GetCategoryById(int id);
        IEnumerable<CategorySalesDto> GetTopSalesCategories(int count);

        // Order
        IEnumerable<Order> GetOrders(int page, int pageSize);
        Order? GetOrderById(int id);
        IEnumerable<Order> GetOrdersByCustomer(int customerId);
        IEnumerable<Order> GetOrdersByStatus(string status);
        IEnumerable<Order> GetHighValueOrders(decimal minimumAmount);

        // OrderItem
        IEnumerable<OrderItem> GetOrderItemsByOrder(int orderId);
        IEnumerable<ProductSalesDto> GetTopProductsByQuantity(int count);

        // Payment
        IEnumerable<Payment> GetPayments(int page, int pageSize);
        Payment? GetPaymentById(int id);
        IEnumerable<Payment> GetFailedPayments();
        IEnumerable<Payment> GetRefundedPayments();
        decimal GetTotalRevenue();

        // Shipment
        IEnumerable<Shipment> GetShipments(int page, int pageSize);
        Shipment? GetShipmentById(int id);
        IEnumerable<Shipment> GetDelayedShipments();
        IEnumerable<Shipment> GetShipmentsByCarrier(string carrier);
        string GetFastestCarrier();

        // Return
        IEnumerable<Return> GetReturns(int page, int pageSize);
        Return? GetReturnById(int id);
        IEnumerable<object> GetTopReturnReasons(int count);
        IEnumerable<Return> GetHighestRefunds(int count);

        // Review
        IEnumerable<Review> GetReviewsByProduct(int productId);
        IEnumerable<object> GetTopRatedProducts(int count);
        IEnumerable<object> GetLowestRatedProducts(int count);
        IEnumerable<object> GetTopNegativeReviewers(int count);

        // Analytics
        IEnumerable<CategorySalesDto> GetTopCategorySalesAnalytics();
        CustomerLifetimeValueDto? GetCustomerLifetimeValue(int customerId);
        IEnumerable<ProductSalesDto> GetMostReturnedProductsAnalytics(int count);
        IEnumerable<CarrierPerformanceDto> GetCarrierPerformanceAnalytics();
        Product360Dto? GetProduct360(int productId);
    }

    public class EcommerceService : IEcommerceService
    {
        public IEnumerable<Customer> GetCustomers(int page, int pageSize)
        {
            return EcommerceData.Customers
                .Skip((page - 1) * pageSize)
                .Take(pageSize);
        }

        public Customer? GetCustomerById(int id) => EcommerceData.Customers.FirstOrDefault(c => c.CustomerId == id);

        public IEnumerable<CustomerSpenderDto> GetTopSpenders(int count)
        {
            return EcommerceData.Payments
                .Where(p => p.PaymentStatus == "Success")
                .Join(EcommerceData.Orders, p => p.OrderId, o => o.OrderId, (p, o) => new { p.Amount, o.CustomerId })
                .GroupBy(x => x.CustomerId)
                .Select(g => new CustomerSpenderDto
                {
                    CustomerId = g.Key,
                    CustomerName = EcommerceData.Customers.FirstOrDefault(c => c.CustomerId == g.Key)?.CustomerName ?? "Unknown",
                    TotalSpent = g.Sum(x => x.Amount),
                    OrderCount = g.Count()
                })
                .OrderByDescending(s => s.TotalSpent)
                .Take(count);
        }

        public IEnumerable<Customer> GetCustomersByCity(string city)
        {
            return EcommerceData.Customers.Where(c => c.City.Equals(city, StringComparison.OrdinalIgnoreCase));
        }

        public IEnumerable<Order> GetCustomerOrders(int customerId)
        {
            return EcommerceData.Orders.Where(o => o.CustomerId == customerId);
        }

        public IEnumerable<Product> GetProducts(int page, int pageSize)
        {
            return EcommerceData.Products
                .Skip((page - 1) * pageSize)
                .Take(pageSize);
        }

        public Product? GetProductById(int id) => EcommerceData.Products.FirstOrDefault(p => p.ProductId == id);

        public IEnumerable<Product> GetProductsByCategory(int categoryId)
        {
            return EcommerceData.Products.Where(p => p.CategoryId == categoryId);
        }

        public IEnumerable<ProductSalesDto> GetTopSellingProducts(int count)
        {
            return EcommerceData.OrderItems
                .GroupBy(oi => oi.ProductId)
                .Select(g => new ProductSalesDto
                {
                    ProductId = g.Key,
                    ProductName = EcommerceData.Products.FirstOrDefault(p => p.ProductId == g.Key)?.ProductName ?? "Unknown",
                    TotalQuantitySold = g.Sum(oi => oi.Quantity),
                    TotalRevenue = g.Sum(oi => oi.Quantity * (EcommerceData.Products.FirstOrDefault(p => p.ProductId == g.Key)?.Price ?? 0))
                })
                .OrderByDescending(p => p.TotalQuantitySold)
                .Take(count);
        }

        public IEnumerable<Product> GetHighestRatedProducts(int count)
        {
            var topRatedIds = EcommerceData.Reviews
                .GroupBy(r => r.ProductId)
                .Select(g => new { ProductId = g.Key, AvgRating = g.Average(r => r.Rating) })
                .OrderByDescending(x => x.AvgRating)
                .Take(count)
                .Select(x => x.ProductId);

            return EcommerceData.Products.Where(p => topRatedIds.Contains(p.ProductId));
        }

        public IEnumerable<Product> GetOutOfStockProducts() => EcommerceData.Products.Where(p => p.Stock == 0);

        public IEnumerable<Category> GetCategories() => EcommerceData.Categories;

        public Category? GetCategoryById(int id) => EcommerceData.Categories.FirstOrDefault(c => c.CategoryId == id);

        public IEnumerable<CategorySalesDto> GetTopSalesCategories(int count)
        {
            return EcommerceData.OrderItems
                .Join(EcommerceData.Products, oi => oi.ProductId, p => p.ProductId, (oi, p) => new { oi.Quantity, p.CategoryId, p.Price })
                .GroupBy(x => x.CategoryId)
                .Select(g => new CategorySalesDto
                {
                    CategoryId = g.Key,
                    CategoryName = EcommerceData.Categories.FirstOrDefault(c => c.CategoryId == g.Key)?.CategoryName ?? "Unknown",
                    TotalSalesAmount = g.Sum(x => x.Quantity * x.Price),
                    TotalQuantitySold = g.Sum(x => x.Quantity)
                })
                .OrderByDescending(c => c.TotalSalesAmount)
                .Take(count);
        }

        public IEnumerable<Order> GetOrders(int page, int pageSize)
        {
            return EcommerceData.Orders
                .Skip((page - 1) * pageSize)
                .Take(pageSize);
        }

        public Order? GetOrderById(int id) => EcommerceData.Orders.FirstOrDefault(o => o.OrderId == id);

        public IEnumerable<Order> GetOrdersByCustomer(int customerId) => GetCustomerOrders(customerId);

        public IEnumerable<Order> GetOrdersByStatus(string status)
        {
            return EcommerceData.Orders.Where(o => o.Status.Equals(status, StringComparison.OrdinalIgnoreCase));
        }

        public IEnumerable<Order> GetHighValueOrders(decimal minimumAmount)
        {
            var highValueOrderIds = EcommerceData.OrderItems
                .Join(EcommerceData.Products, oi => oi.ProductId, p => p.ProductId, (oi, p) => new { oi.OrderId, ItemTotal = oi.Quantity * p.Price })
                .GroupBy(x => x.OrderId)
                .Select(g => new { OrderId = g.Key, Total = g.Sum(x => x.ItemTotal) })
                .Where(x => x.Total >= minimumAmount)
                .Select(x => x.OrderId);

            return EcommerceData.Orders.Where(o => highValueOrderIds.Contains(o.OrderId));
        }

        public IEnumerable<OrderItem> GetOrderItemsByOrder(int orderId)
        {
            return EcommerceData.OrderItems.Where(oi => oi.OrderId == orderId);
        }

        public IEnumerable<ProductSalesDto> GetTopProductsByQuantity(int count) => GetTopSellingProducts(count);

        public IEnumerable<Payment> GetPayments(int page, int pageSize)
        {
            return EcommerceData.Payments
                .Skip((page - 1) * pageSize)
                .Take(pageSize);
        }

        public Payment? GetPaymentById(int id) => EcommerceData.Payments.FirstOrDefault(p => p.PaymentId == id);

        public IEnumerable<Payment> GetFailedPayments() => EcommerceData.Payments.Where(p => p.PaymentStatus == "Failed");

        public IEnumerable<Payment> GetRefundedPayments() => EcommerceData.Payments.Where(p => p.PaymentStatus == "Refunded");

        public decimal GetTotalRevenue()
        {
            return EcommerceData.Payments
                .Where(p => p.PaymentStatus == "Success")
                .Sum(p => p.Amount);
        }

        public IEnumerable<Shipment> GetShipments(int page, int pageSize)
        {
            return EcommerceData.Shipments
                .Skip((page - 1) * pageSize)
                .Take(pageSize);
        }

        public FileSystemInfo? GetShip(int id) => null;

        public Shipment? GetShipmentById(int id) => EcommerceData.Shipments.FirstOrDefault(s => s.ShipmentId == id);

        public IEnumerable<Shipment> GetDelayedShipments()
        {
            // Shipments that take longer than 7 days to deliver (or delivered/transit with high delivery days)
            return EcommerceData.Shipments.Where(s => s.DeliveryDays > 7);
        }

        public IEnumerable<Shipment> GetShipmentsByCarrier(string carrier)
        {
            return EcommerceData.Shipments.Where(s => s.Carrier.Equals(carrier, StringComparison.OrdinalIgnoreCase));
        }

        public string GetFastestCarrier()
        {
            return EcommerceData.Shipments
                .GroupBy(s => s.Carrier)
                .Select(g => new { Carrier = g.Key, AvgDays = g.Average(s => s.DeliveryDays) })
                .OrderBy(x => x.AvgDays)
                .Select(x => x.Carrier)
                .FirstOrDefault() ?? "Unknown";
        }

        public IEnumerable<Return> GetReturns(int page, int pageSize)
        {
            return EcommerceData.Returns
                .Skip((page - 1) * pageSize)
                .Take(pageSize);
        }

        public Return? GetReturnById(int id) => EcommerceData.Returns.FirstOrDefault(r => r.ReturnId == id);

        public IEnumerable<object> GetTopReturnReasons(int count)
        {
            return EcommerceData.Returns
                .GroupBy(r => r.Reason)
                .Select(g => new { Reason = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(count);
        }

        public IEnumerable<Return> GetHighestRefunds(int count)
        {
            return EcommerceData.Returns
                .OrderByDescending(r => r.RefundAmount)
                .Take(count);
        }

        public IEnumerable<Review> GetReviewsByProduct(int productId)
        {
            return EcommerceData.Reviews.Where(r => r.ProductId == productId);
        }

        public IEnumerable<object> GetTopRatedProducts(int count)
        {
            return EcommerceData.Reviews
                .GroupBy(r => r.ProductId)
                .Select(g => new
                {
                    ProductId = g.Key,
                    ProductName = EcommerceData.Products.FirstOrDefault(p => p.ProductId == g.Key)?.ProductName ?? "Unknown",
                    AverageRating = Math.Round(g.Average(r => r.Rating), 2),
                    ReviewCount = g.Count()
                })
                .OrderByDescending(x => x.AverageRating)
                .ThenByDescending(x => x.ReviewCount)
                .Take(count);
        }

        public IEnumerable<object> GetLowestRatedProducts(int count)
        {
            return EcommerceData.Reviews
                .GroupBy(r => r.ProductId)
                .Select(g => new
                {
                    ProductId = g.Key,
                    ProductName = EcommerceData.Products.FirstOrDefault(p => p.ProductId == g.Key)?.ProductName ?? "Unknown",
                    AverageRating = Math.Round(g.Average(r => r.Rating), 2),
                    ReviewCount = g.Count()
                })
                .OrderBy(x => x.AverageRating)
                .Take(count);
        }

        public IEnumerable<object> GetTopNegativeReviewers(int count)
        {
            // Reviewers with rating <= 2, grouped by customer
            return EcommerceData.Reviews
                .Where(r => r.Rating <= 2)
                .GroupBy(r => r.CustomerId)
                .Select(g => new
                {
                    CustomerId = g.Key,
                    CustomerName = EcommerceData.Customers.FirstOrDefault(c => c.CustomerId == g.Key)?.CustomerName ?? "Unknown",
                    NegativeReviewCount = g.Count(),
                    AverageNegativeRating = Math.Round(g.Average(r => r.Rating), 2)
                })
                .OrderByDescending(x => x.NegativeReviewCount)
                .Take(count);
        }

        public IEnumerable<CategorySalesDto> GetTopCategorySalesAnalytics() => GetTopSalesCategories(10);

        public CustomerLifetimeValueDto? GetCustomerLifetimeValue(int customerId)
        {
            var cust = EcommerceData.Customers.FirstOrDefault(c => c.CustomerId == customerId);
            if (cust == null) return null;

            var orders = EcommerceData.Orders.Where(o => o.CustomerId == customerId).ToList();
            var orderIds = orders.Select(o => o.OrderId).ToList();

            var payments = EcommerceData.Payments
                .Where(p => orderIds.Contains(p.OrderId) && p.PaymentStatus == "Success")
                .Sum(p => p.Amount);

            var refunds = EcommerceData.Returns
                .Where(r => orderIds.Contains(r.OrderId))
                .Sum(r => r.RefundAmount);

            return new CustomerLifetimeValueDto
            {
                CustomerId = cust.CustomerId,
                CustomerName = cust.CustomerName,
                City = cust.City,
                SignupDate = cust.SignupDate,
                TotalOrders = orders.Count,
                TotalSpent = payments,
                NetRefunds = refunds,
                LifetimeValue = payments - refunds
            };
        }

        public IEnumerable<ProductSalesDto> GetMostReturnedProductsAnalytics(int count)
        {
            return EcommerceData.Returns
                .Join(EcommerceData.OrderItems, r => r.OrderId, oi => oi.OrderId, (r, oi) => new { oi.ProductId, oi.Quantity })
                .GroupBy(x => x.ProductId)
                .Select(g => new ProductSalesDto
                {
                    ProductId = g.Key,
                    ProductName = EcommerceData.Products.FirstOrDefault(p => p.ProductId == g.Key)?.ProductName ?? "Unknown",
                    TotalQuantitySold = g.Sum(x => x.Quantity), // reusing property for returned quantity
                    TotalRevenue = g.Sum(x => x.Quantity * (EcommerceData.Products.FirstOrDefault(p => p.ProductId == g.Key)?.Price ?? 0)) // estimated value of returns
                })
                .OrderByDescending(x => x.TotalQuantitySold)
                .Take(count);
        }

        public IEnumerable<CarrierPerformanceDto> GetCarrierPerformanceAnalytics()
        {
            return EcommerceData.Shipments
                .GroupBy(s => s.Carrier)
                .Select(g => new CarrierPerformanceDto
                {
                    Carrier = g.Key,
                    TotalShipments = g.Count(),
                    AverageDeliveryDays = Math.Round(g.Average(s => s.DeliveryDays), 2),
                    DeliveredCount = g.Count(s => s.ShipmentStatus == "Delivered"),
                    InTransitCount = g.Count(s => s.ShipmentStatus == "In Transit")
                });
        }

        public Product360Dto? GetProduct360(int productId)
        {
            var prod = EcommerceData.Products.FirstOrDefault(p => p.ProductId == productId);
            if (prod == null) return null;

            var catName = EcommerceData.Categories.FirstOrDefault(c => c.CategoryId == prod.CategoryId)?.CategoryName ?? "Unknown";

            var orderItems = EcommerceData.OrderItems.Where(oi => oi.ProductId == productId).ToList();
            var soldQty = orderItems.Sum(oi => oi.Quantity);
            var revenue = soldQty * prod.Price;

            var reviews = EcommerceData.Reviews.Where(r => r.ProductId == productId).ToList();
            var avgRating = reviews.Any() ? Math.Round(reviews.Average(r => r.Rating), 2) : 0;

            var orderIds = orderItems.Select(oi => oi.OrderId).Distinct();
            var returnCount = EcommerceData.Returns.Count(r => orderIds.Contains(r.OrderId));

            return new Product360Dto
            {
                ProductId = prod.ProductId,
                ProductName = prod.ProductName,
                CategoryName = catName,
                Price = prod.Price,
                Stock = prod.Stock,
                TotalQuantitySold = soldQty,
                TotalRevenue = revenue,
                AverageRating = avgRating,
                TotalReviews = reviews.Count,
                ReturnCount = returnCount
            };
        }
    }
}
