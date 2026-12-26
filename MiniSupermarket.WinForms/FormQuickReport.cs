using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormQuickReport : Form
    {
        public FormQuickReport()
        {
            InitializeComponent();
        }

        private async void FormQuickReport_Load(object? sender, EventArgs e)
        {
            // Mặc định tải báo cáo tổng hợp toàn bộ đơn hàng hiện có để hiển thị số liệu ngay
            await LoadReportAsync(all: true);
        }

        private async void btnRunReport_Click(object? sender, EventArgs e)
        {
            await LoadReportAsync(all: false);
        }

        private async void btnShowAll_Click(object? sender, EventArgs e)
        {
            await LoadReportAsync(all: true);
        }

        private async Task LoadReportAsync(bool all)
        {
            try
            {
                string dateStr = dtpReportDate.Value.ToString("yyyy-MM-dd");
                string url = all
                    ? "orders/quick-report?all=true"
                    : $"orders/quick-report?date={dateStr}&all=false";

                var report = await ApiClientService.Client.GetFromJsonAsync<QuickReportDto>(url);
                if (report != null)
                {
                    lblTotalOrders.Text = report.TotalOrders.ToString("N0");
                    lblTotalRevenue.Text = $"{report.TotalRevenue:N0} đ";
                    lblBestSeller.Text = report.BestSeller;
                    dgvOrders.DataSource = report.Orders;

                    if (dgvOrders.Columns["FinalAmount"] != null)
                    {
                        dgvOrders.Columns["FinalAmount"].DefaultCellStyle.Format = "N0";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải báo cáo doanh thu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    public class QuickReportDto
    {
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public string BestSeller { get; set; } = string.Empty;
        public List<OrderSummaryDto> Orders { get; set; } = new();
    }

    public class OrderSummaryDto
    {
        public int OrderId { get; set; }
        public string OrderCode { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string CashierUsername { get; set; } = string.Empty;
        public int TotalItems { get; set; }
        public decimal FinalAmount { get; set; }
        public int RewardPoints { get; set; }
    }
}
