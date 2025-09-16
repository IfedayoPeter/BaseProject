namespace BaseClass.Data
{
    public class CoreDbContext : ApplicationDbContext
    {
        public CoreDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        

        protected override void OnModelCreating(ModelBuilder builder)
        {
            

            base.OnModelCreating(builder);
        }

    }
}
