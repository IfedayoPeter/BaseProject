

namespace BaseClassLibrary.Repositories.DatabaseSeeder
{
    internal class DatabaseSeeder
    {
        private readonly ApplicationDbContext _context;

        public DatabaseSeeder(ApplicationDbContext context)
        {
            _context = context;
        }
        public void Intialize()
        {
            var superAdmin = SuperAdminSeedData.GetSuperAdmins();

            if (!_context.Users.Any())
            {
                _context.Users.AddRange(superAdmin);
            }
            _context.SaveChanges();

        }
    }
}
