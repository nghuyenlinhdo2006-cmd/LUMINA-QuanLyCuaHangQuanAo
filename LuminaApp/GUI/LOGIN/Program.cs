//namespace LuminaApp
//{
//    internal static class Program
//    {
//        /// <summary>
//        ///  The main entry point for the application.
//        /// </summary>
//        [STAThread]
//        static void Main()
//        {
//            // To customize application configuration such as set high DPI settings or default font,
//            // see https://aka.ms/applicationconfiguration.
//            ApplicationConfiguration.Initialize();
//            Application.Run(new Form1());
//        }
//    }
//}

using LuminaApp.DAL;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using LuminaApp.GUI.LOGIN;
using LuminaApp.GUI.Main;
using LuminaApp.BLL;
using LuminaApp.DAL.Repositories;
namespace LuminaApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            using IHost host = Host.CreateDefaultBuilder()
                .ConfigureServices((context, services) =>
                {
                    // Đọc chuỗi kết nối từ appsettings.json
                    string connectionString =
                        context.Configuration.GetConnectionString("DefaultConnection")
                        ?? throw new InvalidOperationException(
                            "Không tìm thấy chuỗi kết nối DefaultConnection.");

                    // Đăng ký AppDbContext vào hệ thống DI
                    services.AddDbContext<AppDbContext>(options =>
                        options.UseSqlServer(connectionString));

                    // Đăng ký DatabaseChecker
                    services.AddScoped<DatabaseChecker>();


                    // Đăng nhập và phân quyền
                    services.AddScoped<TaiKhoanRepository>();
                    services.AddScoped<AuthService>();
                    services.AddTransient<FrmLogin>();
                    services.AddTransient<FrmMain>();
                })
                .Build();

            // Tạo phạm vi sử dụng dịch vụ
            using IServiceScope scope = host.Services.CreateScope();
            IServiceProvider provider = scope.ServiceProvider;

            // Gán mật khẩu mặc định cho tài khoản mẫu còn mật khẩu giữ chỗ
            try
            {
                provider.GetRequiredService<AuthService>()
                        .ThietLapMatKhauMacDinhAsync()
                        .GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể kết nối database LuminaDB:\n" + ex.Message,
                    "Lumina", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Bước 1: đăng nhập. Đóng form hoặc đăng nhập sai thì thoát app.
            using (FrmLogin login = provider.GetRequiredService<FrmLogin>())
            {
                if (login.ShowDialog() != DialogResult.OK)
                {
                    return;
                }
            }

            // Bước 2: mở form chính, menu hiện theo vai trò đã đăng nhập
            Application.Run(provider.GetRequiredService<FrmMain>());
        }
    }
}
