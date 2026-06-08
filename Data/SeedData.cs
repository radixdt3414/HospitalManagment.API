using HospitalManagment.API.Models;
using HospitalManagment.API.Models.Enums;

namespace HospitalManagment.API.Data
{
    public class SeedData
    {

        public static List<User> lstUser = new List<User>()
        {
            new User
            {
                Id = 1,
                FirstName = "System",
                LastName = "Admin",
                Email = "admin@hospital.com",
                Password = "Password",
                Role = Roles.Admin,
                CreatedDate = DateTime.UtcNow,
                UpdatedDate = DateTime.UtcNow,
                CreatedBy = 1,
                UpdatedBy = 1,
                IsActive = true
            },

            new User
            {
                Id = 2,
                FirstName = "John",
                LastName = "Smith",
                Email = "doctor1@hospital.com",
                Role = Roles.Doctor,
                Password = "Password",
                CreatedDate = DateTime.UtcNow,
                UpdatedDate = DateTime.UtcNow,
                CreatedBy = 1,
                UpdatedBy = 1,
                IsActive = true
            },

            new User
            {
                Id = 3,
                FirstName = "Sarah",
                LastName = "Wilson",
                Email = "doctor2@hospital.com",
                Role = Roles.Doctor,
                Password = "Password",
                CreatedDate = DateTime.UtcNow,
                UpdatedDate = DateTime.UtcNow,
                CreatedBy = 1,
                UpdatedBy = 1,
                IsActive = true
            },

            new User
            {
                Id = 4,
                FirstName = "Emily",
                LastName = "Johnson",
                Email = "receptionist@hospital.com",
                Role = Roles.Receptionist,
                Password = "Password",
                CreatedDate = DateTime.UtcNow,
                UpdatedDate = DateTime.UtcNow,
                CreatedBy = 1,
                UpdatedBy = 1,
                IsActive = true
            },

            new User
            {
                Id = 5,
                FirstName = "Michael",
                LastName = "Brown",
                Email = "patient1@gmail.com",
                Role = Roles.Patient,
                Password = "Password",
                CreatedDate = DateTime.UtcNow,
                UpdatedDate = DateTime.UtcNow,
                CreatedBy = 1,
                UpdatedBy = 1,
                IsActive = true
            },

            new User
            {
                Id = 6,
                FirstName = "Sophia",
                LastName = "Taylor",
                Email = "patient2@gmail.com",
                Role = Roles.Patient,
                Password = "Password",
                CreatedDate = DateTime.UtcNow,
                UpdatedDate = DateTime.UtcNow,
                CreatedBy = 1,
                UpdatedBy = 1,
                IsActive = true
            }
        };

    }
}
