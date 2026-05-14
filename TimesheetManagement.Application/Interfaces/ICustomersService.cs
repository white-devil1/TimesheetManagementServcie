using System.Collections.Generic;
using System.Threading.Tasks;
using TimesheetManagement.Domain.Entities;

namespace TimesheetManagement.Application.Interfaces
{
    public interface ICustomersService
    {
        Task<List<Customer>> GetAllAsync();
        Task<Customer?> GetByIdAsync(int id);
        Task<Customer> CreateAsync(Customer customer);
        Task<Customer?> UpdateAsync(Customer customer);
        Task<bool> DeleteAsync(int id);
    }
}
