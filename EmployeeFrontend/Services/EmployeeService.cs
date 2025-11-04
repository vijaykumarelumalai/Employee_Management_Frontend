using EmployeeFrontend.Models;

namespace EmployeeFrontend.Services;

public class EmployeeService
{
    // In-memory list (mock data)
    private readonly List<Employee> _employees = new()
    {
        new Employee { Id = 1, Name = "Alice", Email = "alice@company.com", Department = "HR" },
        new Employee { Id = 2, Name = "Bob", Email = "bob@company.com", Department = "IT" }
    };

    // Get all employees
    public List<Employee> GetAll()
    {
        return _employees;
    }

    // Add new employee
    public Employee Add(Employee emp)
    {
        emp.Id = _employees.Count + 1;
        _employees.Add(emp);
        return emp;
    }
}
