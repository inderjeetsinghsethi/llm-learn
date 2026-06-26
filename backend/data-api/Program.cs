using System.Text.Json;
using data_api;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title = "Data API",
        Version = "v1",
        Description = "ASP.NET Core Web API exposing E-commerce and Enterprise datasets loaded from JSON files."
    });
});

// Configure JSON serialization options
var jsonOptions = new JsonSerializerOptions
{
    PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
    PropertyNameCaseInsensitive = true,
    WriteIndented = true
};

// Load datasets in-memory at startup
Console.WriteLine("Loading datasets in-memory...");

string ecommercePath = ResolvePath(builder.Configuration["DataSettings:EcommerceJsonPath"] ?? "../../enterprise-react-agent/data/ecommerce_data.json");
string enterprisePath = ResolvePath(builder.Configuration["DataSettings:EnterpriseJsonPath"] ?? "../../enterprise-react-agent/data/enterprise_data.json");

if (!File.Exists(ecommercePath))
{
    throw new FileNotFoundException($"E-commerce data JSON not found at: {ecommercePath}");
}

if (!File.Exists(enterprisePath))
{
    throw new FileNotFoundException($"Enterprise data JSON not found at: {enterprisePath}");
}

Console.WriteLine($"Loading E-commerce data from: {ecommercePath}");
var ecommerceJson = File.ReadAllText(ecommercePath);
var ecommerceData = JsonSerializer.Deserialize<EcommerceDataset>(ecommerceJson, jsonOptions) 
                    ?? throw new InvalidOperationException("Failed to deserialize E-commerce dataset.");

Console.WriteLine($"Loading Enterprise data from: {enterprisePath}");
var enterpriseJson = File.ReadAllText(enterprisePath);
var enterpriseData = JsonSerializer.Deserialize<EnterpriseDataset>(enterpriseJson, jsonOptions)
                    ?? throw new InvalidOperationException("Failed to deserialize Enterprise dataset.");

Console.WriteLine("Datasets loaded successfully!");

// Register datasets as Singletons
builder.Services.AddSingleton(ecommerceData);
builder.Services.AddSingleton(enterpriseData);

var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Data API v1");
    c.RoutePrefix = "swagger";
});

// Redirect root to Swagger
app.MapGet("/", () => Results.Redirect("/swagger"));

// ==========================================
// E-COMMERCE ENDPOINTS
// ==========================================

var ecommerce = app.MapGroup("/api/ecommerce").WithTags("E-commerce");

ecommerce.MapGet("/customers", (EcommerceDataset db, int? page, int? pageSize) => 
    GetPaged(db.Customers, page, pageSize));

ecommerce.MapGet("/customers/{id:int}", (EcommerceDataset db, int id) =>
{
    var customer = db.Customers.FirstOrDefault(c => c.CustomerId == id);
    return customer is not null ? Results.Ok(customer) : Results.NotFound($"Customer with ID {id} not found.");
});

ecommerce.MapGet("/categories", (EcommerceDataset db, int? page, int? pageSize) => 
    GetPaged(db.Categories, page, pageSize));

ecommerce.MapGet("/products", (EcommerceDataset db, int? page, int? pageSize) => 
    GetPaged(db.Products, page, pageSize));

ecommerce.MapGet("/products/{id:int}", (EcommerceDataset db, int id) =>
{
    var product = db.Products.FirstOrDefault(p => p.ProductId == id);
    return product is not null ? Results.Ok(product) : Results.NotFound($"Product with ID {id} not found.");
});

ecommerce.MapGet("/orders", (EcommerceDataset db, int? page, int? pageSize) => 
    GetPaged(db.Orders, page, pageSize));

ecommerce.MapGet("/orders/{id:int}", (EcommerceDataset db, int id) =>
{
    var order = db.Orders.FirstOrDefault(o => o.OrderId == id);
    return order is not null ? Results.Ok(order) : Results.NotFound($"Order with ID {id} not found.");
});

ecommerce.MapGet("/order-items", (EcommerceDataset db, int? page, int? pageSize) => 
    GetPaged(db.OrderItems, page, pageSize));

ecommerce.MapGet("/payments", (EcommerceDataset db, int? page, int? pageSize) => 
    GetPaged(db.Payments, page, pageSize));

ecommerce.MapGet("/shipments", (EcommerceDataset db, int? page, int? pageSize) => 
    GetPaged(db.Shipments, page, pageSize));

ecommerce.MapGet("/returns", (EcommerceDataset db, int? page, int? pageSize) => 
    GetPaged(db.Returns, page, pageSize));

ecommerce.MapGet("/reviews", (EcommerceDataset db, int? page, int? pageSize) => 
    GetPaged(db.Reviews, page, pageSize));


// ==========================================
// ENTERPRISE ENDPOINTS
// ==========================================

var enterprise = app.MapGroup("/api/enterprise").WithTags("Enterprise");

enterprise.MapGet("/employees", (EnterpriseDataset db, int? page, int? pageSize) => 
    GetPaged(db.Employees, page, pageSize));

enterprise.MapGet("/employees/{id:int}", (EnterpriseDataset db, int id) =>
{
    var employee = db.Employees.FirstOrDefault(e => e.EmployeeId == id);
    return employee is not null ? Results.Ok(employee) : Results.NotFound($"Employee with ID {id} not found.");
});

enterprise.MapGet("/departments", (EnterpriseDataset db, int? page, int? pageSize) => 
    GetPaged(db.Departments, page, pageSize));

enterprise.MapGet("/managers", (EnterpriseDataset db, int? page, int? pageSize) => 
    GetPaged(db.Managers, page, pageSize));

enterprise.MapGet("/projects", (EnterpriseDataset db, int? page, int? pageSize) => 
    GetPaged(db.Projects, page, pageSize));

enterprise.MapGet("/leaves", (EnterpriseDataset db, int? page, int? pageSize) => 
    GetPaged(db.Leaves, page, pageSize));

enterprise.MapGet("/payroll", (EnterpriseDataset db, int? page, int? pageSize) => 
    GetPaged(db.Payroll, page, pageSize));

enterprise.MapGet("/timesheets", (EnterpriseDataset db, int? page, int? pageSize) => 
    GetPaged(db.Timesheets, page, pageSize));

app.Run();

// ==========================================
// HELPERS
// ==========================================

static IResult GetPaged<T>(IEnumerable<T> source, int? page, int? pageSize)
{
    int actualPage = page ?? 1;
    int actualPageSize = pageSize ?? 50;
    
    if (actualPage < 1) actualPage = 1;
    if (actualPageSize < 1) actualPageSize = 50;
    if (actualPageSize > 1000) actualPageSize = 1000; // Cap to prevent memory/response overload

    var items = source.Skip((actualPage - 1) * actualPageSize).Take(actualPageSize).ToList();
    var totalItems = source.Count();
    var totalPages = (int)Math.Ceiling((double)totalItems / actualPageSize);

    return Results.Ok(new
    {
        Page = actualPage,
        PageSize = actualPageSize,
        TotalItems = totalItems,
        TotalPages = totalPages,
        Data = items
    });
}

static string ResolvePath(string relativePath)
{
    if (Path.IsPathRooted(relativePath))
        return relativePath;

    // Search common paths relative to current execution context
    var candidates = new[]
    {
        Path.Combine(Directory.GetCurrentDirectory(), relativePath),
        Path.Combine(AppContext.BaseDirectory, relativePath),
        Path.Combine(AppContext.BaseDirectory, "..", "..", "..", relativePath),
        Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", relativePath)
    };

    foreach (var candidate in candidates)
    {
        var fullPath = Path.GetFullPath(candidate);
        if (File.Exists(fullPath))
        {
            return fullPath;
        }
    }

    return Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), relativePath));
}
