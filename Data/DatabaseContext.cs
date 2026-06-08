using Microsoft.EntityFrameworkCore;

namespace HospitalManagment.API.Data
{
    public class DatabaseContext: DbContext
    {
        public DatabaseContext(DbContextOptions option) : base(option) { }

    }
}