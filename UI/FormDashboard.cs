using Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace UI
{
    public partial class FormDashboard : Form
    {
        private readonly IServiceProvider _serviceProvider;

        public FormDashboard(IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _serviceProvider = serviceProvider;
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            await LoadDashboardStats();
        }

        private async System.Threading.Tasks.Task LoadDashboardStats()
        {
            try
            {
                using (var scope = _serviceProvider.CreateScope())
                {
                    var reportService = scope.ServiceProvider.GetRequiredService<IReportService>();
                    var stats = await reportService.GetDashboardStatisticsAsync();

                    lblTotalBooksValue.Text = stats.TotalBooks.ToString();
                    lblTotalMembersValue.Text = stats.TotalMembers.ToString();
                    lblBorrowedValue.Text = stats.BooksBorrowed.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải thống kê: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            await LoadDashboardStats();
        }
    }
}
