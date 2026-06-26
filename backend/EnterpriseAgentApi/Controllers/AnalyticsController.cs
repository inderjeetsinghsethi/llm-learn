using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using EnterpriseAgentApi.DTOs;
using EnterpriseAgentApi.Services;

namespace EnterpriseAgentApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AnalyticsController : ControllerBase
    {
        private readonly IHrService _hrService;
        private readonly IEcommerceService _ecommerceService;

        public AnalyticsController(IHrService hrService, IEcommerceService ecommerceService)
        {
            _hrService = hrService;
            _ecommerceService = ecommerceService;
        }

        /// <summary>
        /// Retrieves the HR department with the highest total salary cost.
        /// </summary>
        [HttpGet("hr/highest-department-cost")]
        public ActionResult<DepartmentSalaryExpenseDto> GetHighestDepartmentCost()
        {
            var res = _hrService.GetHighestDepartmentCostAnalytics();
            if (res == null) return NotFound("No data found.");
            return Ok(res);
        }

        /// <summary>
        /// Retrieves the project with the most hours logged by employees.
        /// </summary>
        [HttpGet("hr/most-active-project")]
        public ActionResult<ProjectTimesheetDto> GetMostActiveProject()
        {
            var res = _hrService.GetMostActiveProjectAnalytics();
            if (res == null) return NotFound("No data found.");
            return Ok(res);
        }

        /// <summary>
        /// Retrieves the department whose employees have taken the most total leave days.
        /// </summary>
        [HttpGet("hr/top-leave-department")]
        public ActionResult<DepartmentSalaryExpenseDto> GetTopLeaveDepartment()
        {
            var res = _hrService.GetTopLeaveDepartmentAnalytics();
            if (res == null) return NotFound("No data found.");
            return Ok(new
            {
                res.DepartmentId,
                res.DepartmentName,
                TotalLeaveDays = (int)res.TotalSalaryExpense, // totalSalaryExpense contains leave days
                EmployeeCount = res.EmployeeCount
            });
        }

        /// <summary>
        /// Provides a 360-degree aggregated profile of an employee (leaves, timesheets, payroll, projects).
        /// </summary>
        [HttpGet("hr/employee-360/{employeeId}")]
        public ActionResult<Employee360Dto> GetEmployee360(int employeeId)
        {
            var res = _hrService.GetEmployee360(employeeId);
            if (res == null) return NotFound($"Employee with ID {employeeId} not found.");
            return Ok(res);
        }

        /// <summary>
        /// Retrieves e-commerce product categories ranked by total sales revenue.
        /// </summary>
        [HttpGet("ecommerce/top-category-sales")]
        public ActionResult<IEnumerable<CategorySalesDto>> GetTopCategorySales()
        {
            return Ok(_ecommerceService.GetTopCategorySalesAnalytics());
        }

        /// <summary>
        /// Calculates the Customer Lifetime Value (CLV) based on total spending and returns/refunds.
        /// </summary>
        [HttpGet("ecommerce/customer-lifetime-value/{customerId}")]
        public ActionResult<CustomerLifetimeValueDto> GetCustomerLifetimeValue(int customerId)
        {
            var res = _ecommerceService.GetCustomerLifetimeValue(customerId);
            if (res == null) return NotFound($"Customer with ID {customerId} not found.");
            return Ok(res);
        }

        /// <summary>
        /// Retrieves the product names that have been returned the most times.
        /// </summary>
        [HttpGet("ecommerce/most-returned-products")]
        public ActionResult<IEnumerable<ProductSalesDto>> GetMostReturnedProducts([FromQuery] int count = 10)
        {
            var res = _ecommerceService.GetMostReturnedProductsAnalytics(count);
            return Ok(res.Select(p => new
            {
                p.ProductId,
                p.ProductName,
                ReturnCount = p.TotalQuantitySold, // TotalQuantitySold contains return qty
                EstimatedReturnCostValue = p.TotalRevenue // TotalRevenue contains return cost value
            }));
        }

        /// <summary>
        /// Exposes carrier delivery speeds, shipment volumes, and transit success metrics.
        /// </summary>
        [HttpGet("ecommerce/carrier-performance")]
        public ActionResult<IEnumerable<CarrierPerformanceDto>> GetCarrierPerformance()
        {
            return Ok(_ecommerceService.GetCarrierPerformanceAnalytics());
        }

        /// <summary>
        /// Provides a 360-degree profile of a product including category, sales, reviews, ratings, and returns.
        /// </summary>
        [HttpGet("ecommerce/product-360/{productId}")]
        public ActionResult<Product360Dto> GetProduct360(int productId)
        {
            var res = _ecommerceService.GetProduct360(productId);
            if (res == null) return NotFound($"Product with ID {productId} not found.");
            return Ok(res);
        }
    }
}
