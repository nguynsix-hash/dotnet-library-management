using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Domain.Entities;
using Domain.Interfaces;
using System.Windows.Forms;
using Application.Interfaces;
using Application.Services;
using System.IO;

namespace UI
{
    static class Program
    {
        public static IServiceProvider? ServiceProvider;

        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Cấu hình License cho EPPlus (Free)
            OfficeOpenXml.ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;

            var configuration = new ConfigurationBuilder()
                .SetBasePath(System.Windows.Forms.Application.StartupPath)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            var services = new ServiceCollection();

            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            // ============================================================

            services.AddScoped<IUnitOfWork, UnitOfWork>();
            // ============================================================

            services.AddScoped<IBookService, BookService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IAuthorService, AuthorService>();
            services.AddScoped<IMemberService, MemberService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IBorrowService, BorrowService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IReportService, ReportService>();
            services.AddScoped<IExcelService, ExcelService>();
            //////tự động hóa việc khởi tạo Form và đảm bảo Form luôn mới 
            services.AddTransient<FormAuthor>();
            services.AddTransient<FormBook>();
            services.AddTransient<FormCategory>();
            services.AddTransient<FormMember>();
            services.AddTransient<FormUser>();
            services.AddTransient<FormBorrow>();
            services.AddTransient<FormLogin>();
            services.AddTransient<FormDashboard>();
            services.AddTransient<MainForm>(); 

            ServiceProvider = services.BuildServiceProvider();

            try
            {
                // Vòng lặp: Login → MainForm → Logout → Login
                while (true)
                {
                    // 1. Chạy Form Login trước
                    var loginForm = ServiceProvider.GetRequiredService<FormLogin>();
                    var loginResult = loginForm.ShowDialog();

                    if (loginResult != DialogResult.OK)
                    {
                        // Người dùng tắt form Login → Thoát app
                        break;
                    }

                    // 2. Nếu Login OK -> Lấy User đã đăng nhập
                    var user = loginForm.LoggedInUser;

                    // 3. Khởi tạo MainForm và truyền User vào
                    var mainForm = new MainForm(ServiceProvider, user);
                    var mainResult = mainForm.ShowDialog();

                    // 4. Kiểm tra có phải Logout không
                    if (mainResult != DialogResult.Retry)
                    {
                        // Không phải Logout → Thoát app hoàn toàn
                        break;
                    }
                    // Nếu là Logout (DialogResult.Retry) → Tiếp tục vòng lặp, quay lại Login
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khởi động: {ex.Message}");
            }
        }
    }
}