using LuminaApp.DAL;
using Microsoft.EntityFrameworkCore;

namespace LuminaApp.Common
{
    // Cầu nối: các lớp của Ngo (SupplierRepository) cần IDbContextFactory,
    // còn Program.cs của nhánh Linh đăng ký AddDbContext — dùng options có sẵn để tạo context.
    public class DbContextFactoryTuOptions : IDbContextFactory<AppDbContext>
    {
        private readonly DbContextOptions<AppDbContext> _options;

        public DbContextFactoryTuOptions(DbContextOptions<AppDbContext> options)
        {
            _options = options;
        }

        public AppDbContext CreateDbContext() => new AppDbContext(_options);
    }
}
