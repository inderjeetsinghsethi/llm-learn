using System;
using System.Collections.Generic;
using System.Linq;
using EnterpriseAgentApi.Data;
using EnterpriseAgentApi.DTOs;
using EnterpriseAgentApi.Models;

namespace EnterpriseAgentApi.Services
{
    public interface IHrService
    {
        // Employee
        IEnumerable<EmployeeDto> GetEmployees(int page, int pageSize);
        EmployeeDto? GetEmployeeById(int id);
        IEnumerable<EmployeeDto> GetEmployeesByDepartment(int departmentId);
        IEnumerable<EmployeeDto> GetEmployeesByManager(int managerId);
        EmployeeDto? GetHighestPaidEmployee();
        EmployeeDto? GetLowestPaidEmployee();
        IEnumerable<EmployeeDto> SearchEmployeesByName(string name);
        IEnumerable<EmployeeDto> GetEmployeesJoinedAfter(string date);

        // Department
        IEnumerable<Department> GetDepartments();
        Department? GetDepartmentById(int id);
        IEnumerable<EmployeeDto> GetDepartmentEmployees(int departmentId);
        IEnumerable<Project> GetDepartmentProjects(int departmentId);
        decimal GetDepartmentSalaryExpense(int departmentId);
        DepartmentSalaryExpenseDto? GetHighestSalaryExpenseDepartment();

        // Manager
        IEnumerable<Manager> GetManagers();
        Manager? GetManagerById(int id);
        IEnumerable<EmployeeDto> GetManagerEmployees(int managerId);

        // Project
        IEnumerable<Project> GetProjects();
        Project? GetProjectById(int id);
        IEnumerable<Timesheet> GetProjectTimesheets(int projectId);
        Project? GetHighestBudgetProject();
        ProjectTimesheetDto? GetProjectWithMostHours();

        // Leave
        IEnumerable<Leave> GetLeaves(int page, int pageSize);
        IEnumerable<Leave> GetLeavesByEmployee(int employeeId);
        IEnumerable<LeaveTakerDto> GetTopLeaveTakers(int count);
        IEnumerable<Leave> GetLeavesByType(string leaveType);
        int GetTotalLeaveDays(int employeeId);

        // Payroll
        IEnumerable<Payroll> GetPayrollByEmployee(int employeeId);
        decimal GetEmployeeNetSalary(int employeeId);
        Payroll? GetHighestBonusPayroll();
        IEnumerable<Payroll> GetPayrollByMonth(string month);

        // Timesheet
        IEnumerable<Timesheet> GetTimesheetsByEmployee(int employeeId);
        IEnumerable<Timesheet> GetTimesheetsByProject(int projectId);
        IEnumerable<LeaveTakerDto> GetTopWorkers(int count); // reusing LeaveTakerDto for worker hours
        int GetTotalHoursLogged(int employeeId);

        // Analytics
        DepartmentSalaryExpenseDto? GetHighestDepartmentCostAnalytics();
        ProjectTimesheetDto? GetMostActiveProjectAnalytics();
        DepartmentSalaryExpenseDto? GetTopLeaveDepartmentAnalytics(); // department with most leave days
        Employee360Dto? GetEmployee360(int employeeId);
    }

    public class HrService : IHrService
    {
        private EmployeeDto MapToDto(Employee emp)
        {
            var dept = HrData.Departments.FirstOrDefault(d => d.DepartmentId == emp.DepartmentId);
            var mgr = HrData.Managers.FirstOrDefault(m => m.ManagerId == emp.ManagerId);
            return new EmployeeDto
            {
                EmployeeId = emp.EmployeeId,
                EmployeeName = emp.EmployeeName,
                DepartmentId = emp.DepartmentId,
                DepartmentName = dept?.DepartmentName ?? "Unknown",
                ManagerId = emp.ManagerId,
                ManagerName = mgr?.ManagerName ?? "Unknown",
                Salary = emp.Salary,
                JoiningDate = emp.JoiningDate
            };
        }

        public IEnumerable<EmployeeDto> GetEmployees(int page, int pageSize)
        {
            return HrData.Employees
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(MapToDto);
        }

        public EmployeeDto? GetEmployeeById(int id)
        {
            var emp = HrData.Employees.FirstOrDefault(e => e.EmployeeId == id);
            return emp != null ? MapToDto(emp) : null;
        }

        public IEnumerable<EmployeeDto> GetEmployeesByDepartment(int departmentId)
        {
            return HrData.Employees
                .Where(e => e.DepartmentId == departmentId)
                .Select(MapToDto);
        }

        public IEnumerable<EmployeeDto> GetEmployeesByManager(int managerId)
        {
            return HrData.Employees
                .Where(e => e.ManagerId == managerId)
                .Select(MapToDto);
        }

        public EmployeeDto? GetHighestPaidEmployee()
        {
            var emp = HrData.Employees.OrderByDescending(e => e.Salary).FirstOrDefault();
            return emp != null ? MapToDto(emp) : null;
        }

        public EmployeeDto? GetLowestPaidEmployee()
        {
            var emp = HrData.Employees.OrderBy(e => e.Salary).FirstOrDefault();
            return emp != null ? MapToDto(emp) : null;
        }

        public IEnumerable<EmployeeDto> SearchEmployeesByName(string name)
        {
            return HrData.Employees
                .Where(e => e.EmployeeName.Contains(name, StringComparison.OrdinalIgnoreCase))
                .Select(MapToDto);
        }

        public IEnumerable<EmployeeDto> GetEmployeesJoinedAfter(string date)
        {
            return HrData.Employees
                .Where(e => string.Compare(e.JoiningDate, date) > 0)
                .Select(MapToDto);
        }

        public IEnumerable<Department> GetDepartments() => HrData.Departments;

        public Department? GetDepartmentById(int id) => HrData.Departments.FirstOrDefault(d => d.DepartmentId == id);

        public IEnumerable<EmployeeDto> GetDepartmentEmployees(int departmentId) => GetEmployeesByDepartment(departmentId);

        public IEnumerable<Project> GetDepartmentProjects(int departmentId)
        {
            return HrData.Projects.Where(p => p.DepartmentId == departmentId);
        }

        public decimal GetDepartmentSalaryExpense(int departmentId)
        {
            return HrData.Employees
                .Where(e => e.DepartmentId == departmentId)
                .Sum(e => e.Salary);
        }

        public DepartmentSalaryExpenseDto? GetHighestSalaryExpenseDepartment()
        {
            return HrData.Employees
                .GroupBy(e => e.DepartmentId)
                .Select(g => new DepartmentSalaryExpenseDto
                {
                    DepartmentId = g.Key,
                    DepartmentName = HrData.Departments.FirstOrDefault(d => d.DepartmentId == g.Key)?.DepartmentName ?? "Unknown",
                    TotalSalaryExpense = g.Sum(e => e.Salary),
                    EmployeeCount = g.Count()
                })
                .OrderByDescending(d => d.TotalSalaryExpense)
                .FirstOrDefault();
        }

        public IEnumerable<Manager> GetManagers() => HrData.Managers;

        public Manager? GetManagerById(int id) => HrData.Managers.FirstOrDefault(m => m.ManagerId == id);

        public IEnumerable<EmployeeDto> GetManagerEmployees(int managerId) => GetEmployeesByManager(managerId);

        public IEnumerable<Project> GetProjects() => HrData.Projects;

        public Project? GetProjectById(int id) => HrData.Projects.FirstOrDefault(p => p.ProjectId == id);

        public IEnumerable<Timesheet> GetProjectTimesheets(int projectId)
        {
            return HrData.Timesheets.Where(t => t.ProjectId == projectId);
        }

        public Project? GetHighestBudgetProject() => HrData.Projects.OrderByDescending(p => p.Budget).FirstOrDefault();

        public ProjectTimesheetDto? GetProjectWithMostHours()
        {
            return HrData.Timesheets
                .GroupBy(t => t.ProjectId)
                .Select(g => new ProjectTimesheetDto
                {
                    ProjectId = g.Key,
                    ProjectName = HrData.Projects.FirstOrDefault(p => p.ProjectId == g.Key)?.ProjectName ?? "Unknown",
                    TotalHoursLogged = g.Sum(t => t.HoursLogged),
                    WorkerCount = g.Select(t => t.EmployeeId).Distinct().Count()
                })
                .OrderByDescending(p => p.TotalHoursLogged)
                .FirstOrDefault();
        }

        public IEnumerable<Leave> GetLeaves(int page, int pageSize)
        {
            return HrData.Leaves
                .Skip((page - 1) * pageSize)
                .Take(pageSize);
        }

        public IEnumerable<Leave> GetLeavesByEmployee(int employeeId)
        {
            return HrData.Leaves.Where(l => l.EmployeeId == employeeId);
        }

        public IEnumerable<LeaveTakerDto> GetTopLeaveTakers(int count)
        {
            return HrData.Leaves
                .GroupBy(l => l.EmployeeId)
                .Select(g => new LeaveTakerDto
                {
                    EmployeeId = g.Key,
                    EmployeeName = HrData.Employees.FirstOrDefault(e => e.EmployeeId == g.Key)?.EmployeeName ?? "Unknown",
                    TotalLeaveDays = g.Sum(l => l.Days),
                    LeaveCount = g.Count()
                })
                .OrderByDescending(lt => lt.TotalLeaveDays)
                .Take(count);
        }

        public IEnumerable<Leave> GetLeavesByType(string leaveType)
        {
            return HrData.Leaves.Where(l => l.LeaveType.Equals(leaveType, StringComparison.OrdinalIgnoreCase));
        }

        public int GetTotalLeaveDays(int employeeId)
        {
            return HrData.Leaves
                .Where(l => l.EmployeeId == employeeId)
                .Sum(l => l.Days);
        }

        public IEnumerable<Payroll> GetPayrollByEmployee(int employeeId)
        {
            return HrData.Payrolls.Where(p => p.EmployeeId == employeeId);
        }

        public decimal GetEmployeeNetSalary(int employeeId)
        {
            var payroll = HrData.Payrolls.Where(p => p.EmployeeId == employeeId);
            if (!payroll.Any()) return 0;
            return payroll.Sum(p => p.BaseSalary + p.Bonus - p.Deductions);
        }

        public Payroll? GetHighestBonusPayroll() => HrData.Payrolls.OrderByDescending(p => p.Bonus).FirstOrDefault();

        public IEnumerable<Payroll> GetPayrollByMonth(string month)
        {
            return HrData.Payrolls.Where(p => p.Month == month);
        }

        public IEnumerable<Timesheet> GetTimesheetsByEmployee(int employeeId)
        {
            return HrData.Timesheets.Where(t => t.EmployeeId == employeeId);
        }

        public IEnumerable<Timesheet> GetTimesheetsByProject(int projectId) => GetProjectTimesheets(projectId);

        public IEnumerable<LeaveTakerDto> GetTopWorkers(int count)
        {
            return HrData.Timesheets
                .GroupBy(t => t.EmployeeId)
                .Select(g => new LeaveTakerDto
                {
                    EmployeeId = g.Key,
                    EmployeeName = HrData.Employees.FirstOrDefault(e => e.EmployeeId == g.Key)?.EmployeeName ?? "Unknown",
                    TotalLeaveDays = g.Sum(t => t.HoursLogged), // borrowing leave days property for hours
                    LeaveCount = g.Count() // borrowing for timesheet count
                })
                .OrderByDescending(w => w.TotalLeaveDays)
                .Take(count);
        }

        public int GetTotalHoursLogged(int employeeId)
        {
            return HrData.Timesheets
                .Where(t => t.EmployeeId == employeeId)
                .Sum(t => t.HoursLogged);
        }

        public DepartmentSalaryExpenseDto? GetHighestDepartmentCostAnalytics() => GetHighestSalaryExpenseDepartment();

        public ProjectTimesheetDto? GetMostActiveProjectAnalytics() => GetProjectWithMostHours();

        public DepartmentSalaryExpenseDto? GetTopLeaveDepartmentAnalytics()
        {
            var deptLeaves = HrData.Leaves
                .Join(HrData.Employees, l => l.EmployeeId, e => e.EmployeeId, (l, e) => new { l.Days, e.DepartmentId })
                .GroupBy(le => le.DepartmentId)
                .Select(g => new DepartmentSalaryExpenseDto
                {
                    DepartmentId = g.Key,
                    DepartmentName = HrData.Departments.FirstOrDefault(d => d.DepartmentId == g.Key)?.DepartmentName ?? "Unknown",
                    TotalSalaryExpense = g.Sum(x => x.Days), // reusing totalSalaryExpense for total leave days
                    EmployeeCount = g.Select(x => x.DepartmentId).Count()
                })
                .OrderByDescending(d => d.TotalSalaryExpense)
                .FirstOrDefault();

            return deptLeaves;
        }

        public Employee360Dto? GetEmployee360(int employeeId)
        {
            var emp = HrData.Employees.FirstOrDefault(e => e.EmployeeId == employeeId);
            if (emp == null) return null;

            var dept = HrData.Departments.FirstOrDefault(d => d.DepartmentId == emp.DepartmentId);
            var mgr = HrData.Managers.FirstOrDefault(m => m.ManagerId == emp.ManagerId);
            var leaves = HrData.Leaves.Where(l => l.EmployeeId == employeeId).ToList();
            var payrolls = HrData.Payrolls.Where(p => p.EmployeeId == employeeId).ToList();
            var timesheets = HrData.Timesheets.Where(t => t.EmployeeId == employeeId).ToList();

            var projectIds = timesheets.Select(t => t.ProjectId).Distinct();
            var projectNames = HrData.Projects
                .Where(p => projectIds.Contains(p.ProjectId))
                .Select(p => p.ProjectName)
                .ToList();

            return new Employee360Dto
            {
                EmployeeId = emp.EmployeeId,
                EmployeeName = emp.EmployeeName,
                DepartmentName = dept?.DepartmentName ?? "Unknown",
                ManagerName = mgr?.ManagerName ?? "Unknown",
                Salary = emp.Salary,
                JoiningDate = emp.JoiningDate,
                TotalLeavesTaken = leaves.Sum(l => l.Days),
                TotalEarnings = payrolls.Sum(p => p.BaseSalary + p.Bonus - p.Deductions),
                TotalHoursLogged = timesheets.Sum(t => t.HoursLogged),
                LeaveTypes = leaves.Select(l => l.LeaveType).Distinct().ToList(),
                ProjectNames = projectNames
            };
        }
    }
}
