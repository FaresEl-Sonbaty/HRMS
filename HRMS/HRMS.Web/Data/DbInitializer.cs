using HRMS.Web.Data;
using Microsoft.EntityFrameworkCore;

namespace HRMS.Web
{
    public static class DbInitializer
    {
        public static async Task Initialize(ApplicationDbContext context)
        {
            // Ensure database is created
            await context.Database.EnsureCreatedAsync();

            // Check if data already exists
            if (context.Users.Any())
            {
                return;
            }

            // Create default admin user (password: Admin@123)
            var adminUser = new User
            {
                Username = "admin",
                Email = "admin@hrms.com",
                PasswordHash = "$2a$11$Kc6O9C7W8X9Y0Z1A2B3C4D5E6F7G8H9I0J1K2L3M4N5O6P7Q8R9S0T1U2V3",
                Role = "SystemAdmin",
                IsActive = true,
                ProfileImage = "/images/default-avatar.png"
            };

            context.Users.Add(adminUser);
            await context.SaveChangesAsync();

            // Create default departments
            var departments = new[]
            {
                new Department { Name = "Human Resources", Description = "HR Department" },
                new Department { Name = "Information Technology", Description = "IT Department" },
                new Department { Name = "Finance", Description = "Finance Department" },
                new Department { Name = "Operations", Description = "Operations Department" },
                new Department { Name = "Sales", Description = "Sales Department" }
            };

            await context.Departments.AddRangeAsync(departments);
            await context.SaveChangesAsync();

            // Create admin employee
            var adminEmployee = new Employee
            {
                FirstName = "System",
                LastName = "Administrator",
                Phone = "1234567890",
                Address = "Corporate HQ",
                HireDate = DateTime.UtcNow,
                EmploymentStatus = "Active",
                UserId = adminUser.UserId,
                DepartmentId = departments[0].DepartmentId
            };

            context.Employees.Add(adminEmployee);
            await context.SaveChangesAsync();

            // Set HR department manager
            departments[0].ManagerId = adminEmployee.EmployeeId;
            await context.SaveChangesAsync();

            Console.WriteLine("Database seeded successfully!");
        }
    }
}