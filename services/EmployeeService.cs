using EmployeeApi.Data;
using EmployeeApi.DTOs;
using EmployeeApi.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeApi.Services
{
    public class EmployeeService
    {
        private readonly AppDbContext _context;

        public EmployeeService(AppDbContext context)
        {
            _context = context;
        }

        // 1. GET ALL
        public async Task<List<GetEmployeeDto>> GetAllAsync()
        {
            var employees = await _context.Employees
                .Include(e => e.Manager) // Load the Manager details
                .ToListAsync();

            // Convert Database Model -> DTO (clean JSON for frontend)
            return employees.Select(e => new GetEmployeeDto
            {
                Id = e.Id,
                FirstName = e.FirstName,
                LastName = e.LastName,
                Position = e.Position,
                Salary = e.Salary,
                ManagerId = e.ManagerId,
                ManagerName = e.Manager != null ? $"{e.Manager.FirstName} {e.Manager.LastName}" : "None"
            }).ToList();
        }

        // 2. GET BY ID
        public async Task<GetEmployeeDto?> GetByIdAsync(int id)
        {
             var e = await _context.Employees
                .Include(m => m.Manager)
                .FirstOrDefaultAsync(x => x.Id == id);

             if(e == null) return null;

             return new GetEmployeeDto
             {
                Id = e.Id,
                FirstName = e.FirstName,
                LastName = e.LastName,
                Position = e.Position,
                Salary = e.Salary,
                ManagerId = e.ManagerId,
                ManagerName = e.Manager != null ? $"{e.Manager.FirstName} {e.Manager.LastName}" : "None"
             };
        }

        // 3. CREATE (With Duplicate Check)
        public async Task<Employee> CreateAsync(CreateEmployeeDto dto)
        {
            // --- VALIDATION: Check if employee already exists ---
            bool exists = await _context.Employees.AnyAsync(e => 
                e.FirstName == dto.FirstName && 
                e.LastName == dto.LastName && 
                e.Position == dto.Position);

            if (exists)
            {
                throw new Exception($"Employee '{dto.FirstName} {dto.LastName}' already exists with the position '{dto.Position}'.");
            }

            // Optional: Logic to ensure only ONE person has no Manager (The CEO)
if (dto.ManagerId == null)
{
    bool ceoExists = await _context.Employees.AnyAsync(e => e.ManagerId == null);
    if (ceoExists)
    {
        throw new Exception("A CEO (Root node) already exists. New employees must have a Manager.");
    }
}
            // ----------------------------------------------------

            var newEmployee = new Employee
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Position = dto.Position,
                Salary = dto.Salary,
                ManagerId = dto.ManagerId
            };

            _context.Employees.Add(newEmployee);
            await _context.SaveChangesAsync();
            return newEmployee;
        }

        // 4. UPDATE
        public async Task<Employee?> UpdateAsync(int id, CreateEmployeeDto dto)
        {
            var existing = await _context.Employees.FindAsync(id);
            if (existing == null) return null;

            // Update fields
            existing.FirstName = dto.FirstName;
            existing.LastName = dto.LastName;
            existing.Position = dto.Position;
            existing.Salary = dto.Salary;
            existing.ManagerId = dto.ManagerId;

            await _context.SaveChangesAsync();
            return existing;
        }

        // 5. DELETE (With Hierarchy Protection)
        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _context.Employees.FindAsync(id);
            if (existing == null) return false;

            // Safety Check: Is this person a Manager?
            // We cannot delete them if they have people reporting to them.
            bool hasSubordinates = await _context.Employees.AnyAsync(e => e.ManagerId == id);
            
            if (hasSubordinates)
            {
                throw new Exception("Cannot delete this employee because they are a Manager. Please reassign or delete their subordinates first.");
            }

            _context.Employees.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}