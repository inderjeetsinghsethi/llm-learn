namespace data_api;

// ==========================================
// E-COMMERCE MODELS
// ==========================================

public record Customer(
    int CustomerId,
    string CustomerName,
    string Email,
    string City,
    string SignupDate
);

public record Category(
    int CategoryId,
    string CategoryName
);

public record Product(
    int ProductId,
    string ProductName,
    int CategoryId,
    decimal Price,
    int Stock
);

public record Order(
    int OrderId,
    int CustomerId,
    string OrderDate,
    string Status
);

public record OrderItem(
    int OrderItemId,
    int OrderId,
    int ProductId,
    int Quantity
);

public record Payment(
    int PaymentId,
    int OrderId,
    string PaymentMethod,
    string PaymentStatus,
    decimal Amount
);

public record Shipment(
    int ShipmentId,
    int OrderId,
    string Carrier,
    string ShipmentStatus,
    int DeliveryDays
);

public record Return(
    int ReturnId,
    int OrderId,
    string Reason,
    decimal RefundAmount
);

public record Review(
    int ReviewId,
    int CustomerId,
    int ProductId,
    int Rating,
    string ReviewDate
);

// Container for ecommerce_data.json
public record EcommerceDataset(
    List<Customer> Customers,
    List<Category> Categories,
    List<Product> Products,
    List<Order> Orders,
    List<OrderItem> OrderItems,
    List<Payment> Payments,
    List<Shipment> Shipments,
    List<Return> Returns,
    List<Review> Reviews
);


// ==========================================
// ENTERPRISE MODELS
// ==========================================

public record Employee(
    int EmployeeId,
    string EmployeeName,
    int DepartmentId,
    int ManagerId,
    decimal Salary,
    string JoiningDate
);

public record Department(
    int DepartmentId,
    string DepartmentName
);

public record Manager(
    int ManagerId,
    string ManagerName
);

public record Project(
    int ProjectId,
    string ProjectName,
    int DepartmentId,
    decimal Budget
);

public record Leave(
    int LeaveId,
    int EmployeeId,
    string LeaveType,
    int Days,
    string LeaveDate
);

public record Payroll(
    int PayrollId,
    int EmployeeId,
    string Month,
    decimal BaseSalary,
    decimal Bonus,
    decimal Deductions
);

public record Timesheet(
    int TimesheetId,
    int EmployeeId,
    int ProjectId,
    int HoursLogged,
    string WorkDate
);

// Container for enterprise_data.json
public record EnterpriseDataset(
    List<Employee> Employees,
    List<Department> Departments,
    List<Manager> Managers,
    List<Project> Projects,
    List<Leave> Leaves,
    List<Payroll> Payroll,
    List<Timesheet> Timesheets
);
