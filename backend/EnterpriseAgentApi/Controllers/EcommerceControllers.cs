using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using EnterpriseAgentApi.DTOs;
using EnterpriseAgentApi.Models;
using EnterpriseAgentApi.Services;

namespace EnterpriseAgentApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomersController : ControllerBase
    {
        private readonly IEcommerceService _ecommerceService;

        public CustomersController(IEcommerceService ecommerceService)
        {
            _ecommerceService = ecommerceService;
        }

        /// <summary>
        /// Retrieves a paginated list of customers.
        /// </summary>
        [HttpGet]
        public ActionResult<IEnumerable<Customer>> GetCustomers([FromQuery] int page = 1, [FromQuery] int pageSize = 50)
        {
            return Ok(_ecommerceService.GetCustomers(page, pageSize));
        }

        /// <summary>
        /// Retrieves a specific customer by ID.
        /// </summary>
        [HttpGet("{id}")]
        public ActionResult<Customer> GetCustomerById(int id)
        {
            var cust = _ecommerceService.GetCustomerById(id);
            if (cust == null) return NotFound($"Customer with ID {id} not found.");
            return Ok(cust);
        }

        /// <summary>
        /// Retrieves top spenders based on total successful payments.
        /// </summary>
        [HttpGet("top-spenders")]
        public ActionResult<IEnumerable<CustomerSpenderDto>> GetTopSpenders([FromQuery] int count = 10)
        {
            return Ok(_ecommerceService.GetTopSpenders(count));
        }

        /// <summary>
        /// Retrieves customers located in a specific city.
        /// </summary>
        [HttpGet("by-city/{city}")]
        public ActionResult<IEnumerable<Customer>> GetCustomersByCity(string city)
        {
            return Ok(_ecommerceService.GetCustomersByCity(city));
        }

        /// <summary>
        /// Retrieves all orders made by a specific customer.
        /// </summary>
        [HttpGet("{id}/orders")]
        public ActionResult<IEnumerable<Order>> GetCustomerOrders(int id)
        {
            return Ok(_ecommerceService.GetCustomerOrders(id));
        }
    }

    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly IEcommerceService _ecommerceService;

        public ProductsController(IEcommerceService ecommerceService)
        {
            _ecommerceService = ecommerceService;
        }

        /// <summary>
        /// Retrieves a paginated list of products.
        /// </summary>
        [HttpGet]
        public ActionResult<IEnumerable<Product>> GetProducts([FromQuery] int page = 1, [FromQuery] int pageSize = 50)
        {
            return Ok(_ecommerceService.GetProducts(page, pageSize));
        }

        /// <summary>
        /// Retrieves a specific product by ID.
        /// </summary>
        [HttpGet("{id}")]
        public ActionResult<Product> GetProductById(int id)
        {
            var prod = _ecommerceService.GetProductById(id);
            if (prod == null) return NotFound($"Product with ID {id} not found.");
            return Ok(prod);
        }

        /// <summary>
        /// Retrieves products belonging to a specific category.
        /// </summary>
        [HttpGet("by-category/{categoryId}")]
        public ActionResult<IEnumerable<Product>> GetProductsByCategory(int categoryId)
        {
            return Ok(_ecommerceService.GetProductsByCategory(categoryId));
        }

        /// <summary>
        /// Retrieves top-selling products based on quantity sold.
        /// </summary>
        [HttpGet("top-selling")]
        public ActionResult<IEnumerable<ProductSalesDto>> GetTopSelling([FromQuery] int count = 10)
        {
            return Ok(_ecommerceService.GetTopSellingProducts(count));
        }

        /// <summary>
        /// Retrieves highest rated products based on reviews.
        /// </summary>
        [HttpGet("highest-rated")]
        public ActionResult<IEnumerable<Product>> GetHighestRated([FromQuery] int count = 10)
        {
            return Ok(_ecommerceService.GetHighestRatedProducts(count));
        }

        /// <summary>
        /// Retrieves products that are out of stock.
        /// </summary>
        [HttpGet("out-of-stock")]
        public ActionResult<IEnumerable<Product>> GetOutOfStock()
        {
            return Ok(_ecommerceService.GetOutOfStockProducts());
        }
    }

    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly IEcommerceService _ecommerceService;

        public CategoriesController(IEcommerceService ecommerceService)
        {
            _ecommerceService = ecommerceService;
        }

        /// <summary>
        /// Retrieves all categories.
        /// </summary>
        [HttpGet]
        public ActionResult<IEnumerable<Category>> GetCategories()
        {
            return Ok(_ecommerceService.GetCategories());
        }

        /// <summary>
        /// Retrieves a specific category by ID.
        /// </summary>
        [HttpGet("{id}")]
        public ActionResult<Category> GetCategoryById(int id)
        {
            var cat = _ecommerceService.GetCategoryById(id);
            if (cat == null) return NotFound($"Category with ID {id} not found.");
            return Ok(cat);
        }

        /// <summary>
        /// Retrieves categories ordered by total sales.
        /// </summary>
        [HttpGet("top-sales")]
        public ActionResult<IEnumerable<CategorySalesDto>> GetTopSales([FromQuery] int count = 5)
        {
            return Ok(_ecommerceService.GetTopSalesCategories(count));
        }
    }

    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IEcommerceService _ecommerceService;

        public OrdersController(IEcommerceService ecommerceService)
        {
            _ecommerceService = ecommerceService;
        }

        /// <summary>
        /// Retrieves a paginated list of orders.
        /// </summary>
        [HttpGet]
        public ActionResult<IEnumerable<Order>> GetOrders([FromQuery] int page = 1, [FromQuery] int pageSize = 50)
        {
            return Ok(_ecommerceService.GetOrders(page, pageSize));
        }

        /// <summary>
        /// Retrieves a specific order by ID.
        /// </summary>
        [HttpGet("{id}")]
        public ActionResult<Order> GetOrderById(int id)
        {
            var o = _ecommerceService.GetOrderById(id);
            if (o == null) return NotFound($"Order with ID {id} not found.");
            return Ok(o);
        }

        /// <summary>
        /// Retrieves orders made by a specific customer.
        /// </summary>
        [HttpGet("customer/{customerId}")]
        public ActionResult<IEnumerable<Order>> GetOrdersByCustomer(int customerId)
        {
            return Ok(_ecommerceService.GetOrdersByCustomer(customerId));
        }

        /// <summary>
        /// Retrieves orders with a specific status.
        /// </summary>
        [HttpGet("status/{status}")]
        public ActionResult<IEnumerable<Order>> GetOrdersByStatus(string status)
        {
            return Ok(_ecommerceService.GetOrdersByStatus(status));
        }

        /// <summary>
        /// Retrieves high-value orders above a specified threshold.
        /// </summary>
        [HttpGet("high-value")]
        public ActionResult<IEnumerable<Order>> GetHighValue([FromQuery] decimal minAmount = 1000)
        {
            return Ok(_ecommerceService.GetHighValueOrders(minAmount));
        }
    }

    [ApiController]
    [Route("api/order-items")]
    public class OrderItemsController : ControllerBase
    {
        private readonly IEcommerceService _ecommerceService;

        public OrderItemsController(IEcommerceService ecommerceService)
        {
            _ecommerceService = ecommerceService;
        }

        /// <summary>
        /// Retrieves items belonging to a specific order.
        /// </summary>
        [HttpGet("order/{orderId}")]
        public ActionResult<IEnumerable<OrderItem>> GetOrderItems(int orderId)
        {
            return Ok(_ecommerceService.GetOrderItemsByOrder(orderId));
        }

        /// <summary>
        /// Retrieves top products based on ordered items quantity.
        /// </summary>
        [HttpGet("top-products")]
        public ActionResult<IEnumerable<ProductSalesDto>> GetTopProducts([FromQuery] int count = 10)
        {
            return Ok(_ecommerceService.GetTopProductsByQuantity(count));
        }
    }

    [ApiController]
    [Route("api/[controller]")]
    public class PaymentsController : ControllerBase
    {
        private readonly IEcommerceService _ecommerceService;

        public PaymentsController(IEcommerceService ecommerceService)
        {
            _ecommerceService = ecommerceService;
        }

        /// <summary>
        /// Retrieves a paginated list of payments.
        /// </summary>
        [HttpGet]
        public ActionResult<IEnumerable<Payment>> GetPayments([FromQuery] int page = 1, [FromQuery] int pageSize = 50)
        {
            return Ok(_ecommerceService.GetPayments(page, pageSize));
        }

        /// <summary>
        /// Retrieves a specific payment by ID.
        /// </summary>
        [HttpGet("{id}")]
        public ActionResult<Payment> GetPaymentById(int id)
        {
            var p = _ecommerceService.GetPaymentById(id);
            if (p == null) return NotFound($"Payment with ID {id} not found.");
            return Ok(p);
        }

        /// <summary>
        /// Retrieves all failed payments.
        /// </summary>
        [HttpGet("failed")]
        public ActionResult<IEnumerable<Payment>> GetFailed()
        {
            return Ok(_ecommerceService.GetFailedPayments());
        }

        /// <summary>
        /// Retrieves all refunded payments.
        /// </summary>
        [HttpGet("refunded")]
        public ActionResult<IEnumerable<Payment>> GetRefunded()
        {
            return Ok(_ecommerceService.GetRefundedPayments());
        }

        /// <summary>
        /// Calculates the total successful revenue.
        /// </summary>
        [HttpGet("total-revenue")]
        public ActionResult<decimal> GetTotalRevenue()
        {
            return Ok(_ecommerceService.GetTotalRevenue());
        }
    }

    [ApiController]
    [Route("api/[controller]")]
    public class ShipmentsController : ControllerBase
    {
        private readonly IEcommerceService _ecommerceService;

        public ShipmentsController(IEcommerceService ecommerceService)
        {
            _ecommerceService = ecommerceService;
        }

        /// <summary>
        /// Retrieves a paginated list of shipments.
        /// </summary>
        [HttpGet]
        public ActionResult<IEnumerable<Shipment>> GetShipments([FromQuery] int page = 1, [FromQuery] int pageSize = 50)
        {
            return Ok(_ecommerceService.GetShipments(page, pageSize));
        }

        /// <summary>
        /// Retrieves a specific shipment by ID.
        /// </summary>
        [HttpGet("{id}")]
        public ActionResult<Shipment> GetShipmentById(int id)
        {
            var s = _ecommerceService.GetShipmentById(id);
            if (s == null) return NotFound($"Shipment with ID {id} not found.");
            return Ok(s);
        }

        /// <summary>
        /// Retrieves delayed shipments taking more than 7 days to deliver.
        /// </summary>
        [HttpGet("delayed")]
        public ActionResult<IEnumerable<Shipment>> GetDelayed()
        {
            return Ok(_ecommerceService.GetDelayedShipments());
        }

        /// <summary>
        /// Retrieves shipments handled by a specific carrier.
        /// </summary>
        [HttpGet("carrier/{carrier}")]
        public ActionResult<IEnumerable<Shipment>> GetByCarrier(string carrier)
        {
            return Ok(_ecommerceService.GetShipmentsByCarrier(carrier));
        }

        /// <summary>
        /// Retrieves the carrier name that delivers the fastest on average.
        /// </summary>
        [HttpGet("fastest-carrier")]
        public ActionResult<string> GetFastest()
        {
            return Ok(new { Carrier = _ecommerceService.GetFastestCarrier() });
        }
    }

    [ApiController]
    [Route("api/[controller]")]
    public class ReturnsController : ControllerBase
    {
        private readonly IEcommerceService _ecommerceService;

        public ReturnsController(IEcommerceService ecommerceService)
        {
            _ecommerceService = ecommerceService;
        }

        /// <summary>
        /// Retrieves a paginated list of returns.
        /// </summary>
        [HttpGet]
        public ActionResult<IEnumerable<Return>> GetReturns([FromQuery] int page = 1, [FromQuery] int pageSize = 50)
        {
            return Ok(_ecommerceService.GetReturns(page, pageSize));
        }

        /// <summary>
        /// Retrieves a specific return by ID.
        /// </summary>
        [HttpGet("{id}")]
        public ActionResult<Return> GetReturnById(int id)
        {
            var r = _ecommerceService.GetReturnById(id);
            if (r == null) return NotFound($"Return with ID {id} not found.");
            return Ok(r);
        }

        /// <summary>
        /// Retrieves the top reasons why items are returned.
        /// </summary>
        [HttpGet("top-reasons")]
        public ActionResult<IEnumerable<object>> GetTopReasons([FromQuery] int count = 5)
        {
            return Ok(_ecommerceService.GetTopReturnReasons(count));
        }

        /// <summary>
        /// Retrieves the returns with the highest refund amounts.
        /// </summary>
        [HttpGet("highest-refunds")]
        public ActionResult<IEnumerable<Return>> GetHighestRefunds([FromQuery] int count = 10)
        {
            return Ok(_ecommerceService.GetHighestRefunds(count));
        }
    }

    [ApiController]
    [Route("api/[controller]")]
    public class ReviewsController : ControllerBase
    {
        private readonly IEcommerceService _ecommerceService;

        public ReviewsController(IEcommerceService ecommerceService)
        {
            _ecommerceService = ecommerceService;
        }

        /// <summary>
        /// Retrieves reviews for a specific product.
        /// </summary>
        [HttpGet("product/{productId}")]
        public ActionResult<IEnumerable<Review>> GetReviewsByProduct(int productId)
        {
            return Ok(_ecommerceService.GetReviewsByProduct(productId));
        }

        /// <summary>
        /// Retrieves products ordered by their average rating.
        /// </summary>
        [HttpGet("top-rated-products")]
        public ActionResult<IEnumerable<object>> GetTopRated([FromQuery] int count = 10)
        {
            return Ok(_ecommerceService.GetTopRatedProducts(count));
        }

        /// <summary>
        /// Retrieves products ordered lowest average rating first.
        /// </summary>
        [HttpGet("lowest-rated-products")]
        public ActionResult<IEnumerable<object>> GetLowestRated([FromQuery] int count = 10)
        {
            return Ok(_ecommerceService.GetLowestRatedProducts(count));
        }

        /// <summary>
        /// Retrieves customer profiles who post the most negative reviews (ratings less than or equal to 2).
        /// </summary>
        [HttpGet("top-negative-reviewers")]
        public ActionResult<IEnumerable<object>> GetTopNegative([FromQuery] int count = 10)
        {
            return Ok(_ecommerceService.GetTopNegativeReviewers(count));
        }
    }
}
