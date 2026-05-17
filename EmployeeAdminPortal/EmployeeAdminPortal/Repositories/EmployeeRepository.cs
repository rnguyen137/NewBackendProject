using EmployeeAdminPortal.Data;
using EmployeeAdminPortal.Models.Entities;

namespace EmployeeAdminPortal.Repositories
{
    public class EmployeeRepository
    {
        private readonly AppDbContext dbContext;

        public EmployeeRepository(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public List<Employee> GetEmployeeByName(string name)
        {
            List<Employee> employee = new List<Employee>();

            try
            {
                employee = dbContext.Employees.Where(e => e.Name == name).ToList();
            }
            catch (Exception ex)
            {
                // Log the exception (not implemented here)
                throw new Exception("An error occurred while retrieving employees by name.", ex);
                employee = null;
            }

            return employee;
        }
    }
}
