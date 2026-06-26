using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using EnterpriseAgentApi.DTOs;
using EnterpriseAgentApi.Models;
using EnterpriseAgentApi.Services;

namespace EnterpriseAgentApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeesController : ControllerBase
    {
        private readonly IHrService _hrService;

        public EmployeesController(IHrService hrService)
        {
            _hrService = hrService;
        }

        /// <summary>
        /// Retrieves a paginated list of employees.
        /// </summary>
        [HttpGet]
        public ActionResult<IEnumerable<EmployeeDto>> GetEmployees([FromQuery] int page = 1, [FromQuery] int pageSize = 50)
        {
            return Ok(_hrService.GetEmployees(page, pageSize));
        }

        /// <summary>
        /// Retrieves a specific employee by ID.
        /// </summary>
        [HttpGet("{id}")]
        public ActionResult<EmployeeDto> GetEmployeeById(int id)
        {
            var emp = _hrService.GetEmployeeById(id);
            if (emp == null) return NotFound($"Employee with ID {id} not found.");
            return Ok(emp);
        }

        /// <summary>
        /// Retrieves employees who belong to a specific department.
        /// </summary>
        [HttpGet("by-department/{departmentId}")]
        public ActionResult<IEnumerable<EmployeeDto>> GetEmployeesByDepartment(int departmentId)
        {
            return Ok(_hrService.GetEmployeesByDepartment(departmentId));
        }

        /// <summary>
        /// Retrieves employees who report to a specific manager.
        /// </summary>
        [HttpGet("by-manager/{managerId}")]
        public ActionResult<IEnumerable<EmployeeDto>> GetEmployeesByManager(int managerId)
        {
            return Ok(_hrService.GetEmployeesByManager(managerId));
        }

        /// <summary>
        /// Retrieves the highest paid employee in the organization.
        /// </summary>
        [HttpGet("highest-paid")]
        public ActionResult<EmployeeDto> GetHighestPaid()
        {
            var emp = _hrService.GetHighestPaidEmployee();
            if (emp == null) return NotFound("No employees found.");
            return Ok(emp);
        }

        /// <summary>
        /// Retrieves the lowest paid employee in the organization.
        /// </summary>
        [HttpGet("lowest-paid")]
        public ActionResult<EmployeeDto> GetLowestPaid()
        {
            var emp = _hrService.GetLowestPaidEmployee();
            if (emp == null) return NotFound("No employees found.");
            return Ok(emp);
        }

        /// <summary>
        /// Searches employees whose name contains the search term.
        /// </summary>
        [HttpGet("search")]
        public ActionResult<IEnumerable<EmployeeDto>> Search([FromQuery] string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return BadRequest("Name parameter is required.");
            return Ok(_hrService.SearchEmployeesByName(name));
        }

        /// <summary>
        /// Retrieves employees who joined after a given date (YYYY-MM-DD).
        /// </summary>
        [HttpGet("joined-after/{date}")]
        public ActionResult<IEnumerable<EmployeeDto>> GetJoinedAfter(string date)
        {
            return Ok(_hrService.GetEmployeesJoinedAfter(date));
        }
    }

    [ApiController]
    [Route("api/[controller]")]
    public class DepartmentsController : ControllerBase
    {
        private readonly IHrService _hrService;

        public DepartmentsController(IHrService hrService)
        {
            _hrService = hrService;
        }

        /// <summary>
        /// Retrieves all departments.
        /// </summary>
        [HttpGet]
        public ActionResult<IEnumerable<Department>> GetDepartments()
        {
            return Ok(_hrService.GetDepartments());
        }

        /// <summary>
        /// Retrieves a specific department by ID.
        /// </summary>
        [HttpGet("{id}")]
        public ActionResult<Department> GetDepartmentById(int id)
        {
            var dept = _hrService.GetDepartmentById(id);
            if (dept == null) return NotFound($"Department with ID {id} not found.");
            return Ok(dept);
        }

        /// <summary>
        /// Retrieves all employees belonging to a specific department.
        /// </summary>
        [HttpGet("{id}/employees")]
        public ActionResult<IEnumerable<EmployeeDto>> GetEmployees(int id)
        {
            return Ok(_hrService.GetDepartmentEmployees(id));
        }

        /// <summary>
        /// Retrieves all projects assigned to a specific department.
        /// </summary>
        [HttpGet("{id}/projects")]
        public ActionResult<IEnumerable<Project>> GetProjects(int id)
        {
            return Ok(_hrService.GetDepartmentProjects(id));
        }

        /// <summary>
        /// Calculates the total salary expense of a specific department.
        /// </summary>
        [HttpGet("{id}/salary-expense")]
        public ActionResult<decimal> GetSalaryExpense(int id)
        {
            return Ok(_hrService.GetDepartmentSalaryExpense(id));
        }

        /// <summary>
        /// Retrieves the department with the highest total salary expense.
        /// </summary>
        [HttpGet("highest-salary-expense")]
        public ActionResult<DepartmentSalaryExpenseDto> GetHighestSalaryExpense()
        {
            var dept = _hrService.GetHighestSalaryExpenseDepartment();
            if (dept == null) return NotFound("No department salary records found.");
            return Ok(dept);
        }
    }

    [ApiController]
    [Route("api/[controller]")]
    public class ManagersController : ControllerBase
    {
        private readonly IHrService _hrService;

        public ManagersController(IHrService hrService)
        {
            _hrService = hrService;
        }

        /// <summary>
        /// Retrieves all managers.
        /// </summary>
        [HttpGet]
        public ActionResult<IEnumerable<Manager>> GetManagers()
        {
            return Ok(_hrService.GetManagers());
        }

        /// <summary>
        /// Retrieves a specific manager by ID.
        /// </summary>
        [HttpGet("{id}")]
        public ActionResult<Manager> GetManagerById(int id)
        {
            var mgr = _hrService.GetManagerById(id);
            if (mgr == null) return NotFound($"Manager with ID {id} not found.");
            return Ok(mgr);
        }

        /// <summary>
        /// Retrieves all employees reporting to a specific manager.
        /// </summary>
        [HttpGet("{id}/employees")]
        public ActionResult<IEnumerable<EmployeeDto>> GetEmployees(int id)
        {
            return Ok(_hrService.GetManagerEmployees(id));
        }
    }

    [ApiController]
    [Route("api/[controller]")]
    public class ProjectsController : ControllerBase
    {
        private readonly IHrService _hrService;

        public ProjectsController(IHrService hrService)
        {
            _hrService = hrService;
        }

        /// <summary>
        /// Retrieves all projects.
        /// </summary>
        [HttpGet]
        public ActionResult<IEnumerable<Project>> GetProjects()
        {
            return Ok(_hrService.GetProjects());
        }

        /// <summary>
        /// Retrieves a specific project by ID.
        /// </summary>
        [HttpGet("{id}")]
        public ActionResult<Project> GetProjectById(int id)
        {
            var proj = _hrService.GetProjectById(id);
            if (proj == null) return NotFound($"Project with ID {id} not found.");
            return Ok(proj);
        }

        /// <summary>
        /// Retrieves timesheets logged for a specific project.
        /// </summary>
        [HttpGet("{id}/timesheets")]
        public ActionResult<IEnumerable<Timesheet>> GetTimesheets(int id)
        {
            return Ok(_hrService.GetProjectTimesheets(id));
        }

        /// <summary>
        /// Retrieves the project with the highest budget.
        /// </summary>
        [HttpGet("highest-budget")]
        public ActionResult<Project> GetHighestBudget()
        {
            var proj = _hrService.GetHighestBudgetProject();
            if (proj == null) return NotFound("No projects found.");
            return Ok(proj);
        }

        /// <summary>
        /// Retrieves the project that has the most hours logged.
        /// </summary>
        [HttpGet("most-hours")]
        public ActionResult<ProjectTimesheetDto> GetMostHours()
        {
            var proj = _hrService.GetProjectWithMostHours();
            if (proj == null) return NotFound("No project timesheet records found.");
            return Ok(proj);
        }
    }

    [ApiController]
    [Route("api/[controller]")]
    public class LeavesController : ControllerBase
    {
        private readonly IHrService _hrService;

        public LeavesController(IHrService hrService)
        {
            _hrService = hrService;
        }

        /// <summary>
        /// Retrieves a paginated list of leaves.
        /// </summary>
        [HttpGet]
        public ActionResult<IEnumerable<Leave>> GetLeaves([FromQuery] int page = 1, [FromQuery] int pageSize = 50)
        {
            return Ok(_hrService.GetLeaves(page, pageSize));
        }

        /// <summary>
        /// Retrieves leaves requested by a specific employee.
        /// </summary>
        [HttpGet("employee/{employeeId}")]
        public ActionResult<IEnumerable<Leave>> GetLeavesByEmployee(int employeeId)
        {
            return Ok(_hrService.GetLeavesByEmployee(employeeId));
        }

        /// <summary>
        /// Retrieves the top leave takers based on total leave days.
        /// </summary>
        [HttpGet("top-leave-takers")]
        public ActionResult<IEnumerable<LeaveTakerDto>> GetTopLeaveTakers([FromQuery] int count = 10)
        {
            return Ok(_hrService.GetTopLeaveTakers(count));
        }

        /// <summary>
        /// Retrieves leaves filtered by type.
        /// </summary>
        [HttpGet("by-type/{leaveType}")]
        public ActionResult<IEnumerable<Leave>> GetLeavesByType(string leaveType)
        {
            return Ok(_hrService.GetLeavesByType(leaveType));
        }

        /// <summary>
        /// Calculates the total leave days taken by a specific employee.
        /// </summary>
        [HttpGet("total-days/{employeeId}")]
        public ActionResult<int> GetTotalDays(int employeeId)
        {
            return Ok(_hrService.GetTotalLeaveDays(employeeId));
        }
    }

    [ApiController]
    [Route("api/[controller]")]
    public class PayrollController : ControllerBase
    {
        private readonly IHrService _hrService;

        public PayrollController(IHrService hrService)
        {
            _hrService = hrService;
        }

        /// <summary>
        /// Retrieves payroll records for a specific employee.
        /// </summary>
        [HttpGet("{employeeId}")]
        public ActionResult<IEnumerable<Payroll>> GetPayroll(int employeeId)
        {
            return Ok(_hrService.GetPayrollByEmployee(employeeId));
        }

        /// <summary>
        /// Calculates the net salary (Base + Bonus - Deductions) for an employee.
        /// </summary>
        [HttpGet("employee/{employeeId}/net")]
        public ActionResult<decimal> GetNetSalary(int employeeId)
        {
            return Ok(_hrService.GetEmployeeNetSalary(employeeId));
        }

        /// <summary>
        /// Retrieves the payroll record with the highest bonus paid.
        /// </summary>
        [HttpGet("highest-bonus")]
        public ActionResult<Payroll> GetHighestBonus()
        {
            var p = _hrService.GetHighestBonusPayroll();
            if (p == null) return NotFound("No payroll records found.");
            return Ok(p);
        }

        /// <summary>
        /// Retrieves payroll records for a specific month (YYYY-MM).
        /// </summary>
        [HttpGet("month/{month}")]
        public ActionResult<IEnumerable<Payroll>> GetPayrollByMonth(string month)
        {
            return Ok(_hrService.GetPayrollByMonth(month));
        }
    }

    [ApiController]
    [Route("api/[controller]")]
    public class TimesheetsController : ControllerBase
    {
        private readonly IHrService _hrService;

        public TimesheetsController(IHrService hrService)
        {
            _hrService = hrService;
        }

        /// <summary>
        /// Retrieves timesheets logged by a specific employee.
        /// </summary>
        [HttpGet("employee/{employeeId}")]
        public ActionResult<IEnumerable<Timesheet>> GetTimesheetsByEmployee(int employeeId)
        {
            return Ok(_hrService.GetTimesheetsByEmployee(employeeId));
        }

        /// <summary>
        /// Retrieves timesheets logged for a specific project.
        /// </summary>
        [HttpGet("project/{projectId}")]
        public ActionResult<IEnumerable<Timesheet>> GetTimesheetsByProject(int projectId)
        {
            return Ok(_hrService.GetTimesheetsByProject(projectId));
        }

        /// <summary>
        /// Retrieves the top workers based on total hours logged.
        /// </summary>
        [HttpGet("top-workers")]
        public ActionResult<IEnumerable<LeaveTakerDto>> GetTopWorkers([FromQuery] int count = 10)
        {
            return Ok(_hrService.GetTopWorkers(count));
        }

        /// <summary>
        /// Calculates the total hours logged by a specific employee.
        /// </summary>
        [HttpGet("total-hours/{employeeId}")]
        public ActionResult<int> GetTotalHours(int employeeId)
        {
            return Ok(_hrService.GetTotalHoursLogged(employeeId));
        }
    }
}
