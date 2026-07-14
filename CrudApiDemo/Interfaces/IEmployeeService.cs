using System.Collections.Generic;
using System.Threading.Tasks;
using CrudApiDemo.Models;

namespace CrudApiDemo.Interfaces
{
    public interface IEmployeeService
    {
        Task<IEnumerable<Employee>> GetAllAsync();

        Task<Employee?> GetByIdAsync(int id);

        Task<Employee> CreateAsync(Employee employee);

        Task<Employee?> UpdateAsync(int id, Employee updatedEmployee);

        Task<bool> DeleteAsync(int id);
    }
}
