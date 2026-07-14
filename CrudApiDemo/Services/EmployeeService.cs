
using CrudApiDemo.Interfaces;
using CrudApiDemo.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace CrudApiDemo.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly List<Employee> _employees = new()
        {
            new Employee
            {
                Id = 1,
                Name = "Mohseen",
                Department = ".NET",
                Salary = 80000
            },
            new Employee
            {
                Id = 2,
                Name = "John",
                Department = "Angular",
                Salary = 70000
            }
        };

        public Task<IEnumerable<Employee>> GetAllAsync() => Task.FromResult<IEnumerable<Employee>>(_employees);

        public Task<Employee?> GetByIdAsync(int id) => Task.FromResult(_employees.FirstOrDefault(x => x.Id == id));

        public Task<Employee> CreateAsync(Employee employee)
        {
            // Ensure unique Id if not provided
            if (employee.Id == 0)
            {
                employee.Id = _employees.Any() ? _employees.Max(e => e.Id) + 1 : 1;
            }

            _employees.Add(employee);
            return Task.FromResult(employee);
        }

        public Task<Employee?> UpdateAsync(int id, Employee updatedEmployee)
        {
            var employee = _employees.FirstOrDefault(x => x.Id == id);

            if (employee == null)
                return Task.FromResult<Employee?>(null);

            employee.Name = updatedEmployee.Name;
            employee.Department = updatedEmployee.Department;
            employee.Salary = updatedEmployee.Salary;

            return Task.FromResult<Employee?>(employee);
        }

        public Task<bool> DeleteAsync(int id)
        {
            var employee = _employees.FirstOrDefault(x => x.Id == id);

            if (employee == null)
                return Task.FromResult(false);

            _employees.Remove(employee);
            return Task.FromResult(true);
        }
    }
}
