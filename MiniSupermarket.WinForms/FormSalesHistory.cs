using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormSalesHistory : Form
    {
        private int? _selectedOrderId = null;
        private OrderDetailResponseDto? _selectedOrderDetail = null;

        public FormSalesHistory()
        {
            InitializeComponent();
        }

        private async void FormSalesHistory_Load(object? sender, EventArgs e)
        {
            await LoadSalesAsync(all: true);
        }

        private async Task LoadSalesAsync(bool all)
        {
            try
            {
                string kw = txtSearch.Text.Trim();
                string url = all
                    ? $"orders/my-sales?all=true&keyword={Uri.EscapeDataString(kw)}"
                    : $"orders/my-sales?all=false&date={dtpDate.Value:yyyy-MM-dd}&keyword={Uri.EscapeDataString(kw)}";

                var data = await ApiClientService.Client.GetFromJsonAsync<MySalesResponseDto>(url);
                if (data != null)
                {
                    lblOrderCount.Text = data.TotalOrders.ToString("N0");
                    lblShiftRevenue.Text = $"{data.TotalRevenue:N0} đ";
                    lblItemsSold.Text = data.TotalItemsSold.ToString("N0");

                    dgvOrders.DataSource = null;
                    dgvOrders.DataSource = data.Orders;

                    if (dgvOrders.Columns["FinalAmount"] != null)
                    {
                        dgvOrders.Columns["FinalAmount"].DefaultCellStyle.Format = "N0";
                    }

                    dgvOrderDetails.DataSource = null;
                    _selectedOrderId = null;
                    _selectedOrderDetail = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải lịch sử bán hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void dgvOrders_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && int.TryParse(dgvOrders.Rows[e.RowIndex].Cells["OrderId"].Value?.ToString(), out int orderId))
            {
                _selectedOrderId = orderId;
                await LoadOrderDetailsAsync(orderId);
            }
        }

        private async Task LoadOrderDetailsAsync(int orderId)
        {
            try
            {
                _selectedOrderDetail = await ApiClientService.Client.GetFromJsonAsync<OrderDetailResponseDto>($"orders/{orderId}/details");
                if (_selectedOrderDetail != null)
                {
                    dgvOrderDetails.DataSource = null;
                    dgvOrderDetails.DataSource = _selectedOrderDetail.Items;
                    if (dgvOrderDetails.Columns["UnitPrice"] != null)
                        dgvOrderDetails.Columns["UnitPrice"].DefaultCellStyle.Format = "N0";
                    if (dgvOrderDetails.Columns["LineTotal"] != null)
                        dgvOrderDetails.Columns["LineTotal"].DefaultCellStyle.Format = "N0";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải chi tiết hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnFilterDate_Click(object? sender, EventArgs e)
        {
            await LoadSalesAsync(all: false);
        }

        private async void btnShowAll_Click(object? sender, EventArgs e)
        {
            txtSearch.Clear();
            await LoadSalesAsync(all: true);
        }

        private async void btnSearch_Click(object? sender, EventArgs e)
        {
            await LoadSalesAsync(all: true);
        }

        // In lại phiếu hóa đơn cho khách
        private void btnReprintBill_Click(object? sender, EventArgs e)
        {
            if (_selectedOrderDetail == null)
            {
                MessageBox.Show("Vui lòng chọn một hóa đơn trong bảng để in lại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var items = _selectedOrderDetail.Items.Select(i => new CartItemDto
            {
                ProductId = i.ProductId,
                ProductName = i.ProductName,
                UnitPrice = i.UnitPrice,
                Quantity = i.Quantity
            }).ToList();

            decimal subTotal = items.Sum(i => i.TotalPrice);
            decimal discount = Math.Max(0, subTotal - _selectedOrderDetail.FinalAmount);

            string receipt = FormPOS.BuildReceiptText(
                _selectedOrderDetail.OrderCode,
                _selectedOrderDetail.CashierUsername,
                _selectedOrderDetail.CustomerName,
                _selectedOrderDetail.CustomerPhone,
                "In lại hóa đơn",
                items,
                subTotal,
                discount,
                _selectedOrderDetail.FinalAmount,
                _selectedOrderDetail.FinalAmount,
                0,
                _selectedOrderDetail.RewardPoints);

            var ask = MessageBox.Show(
                receipt + "\n\nBạn có muốn lưu file hóa đơn (.txt) để in không?",
                $"In lại hóa đơn {_selectedOrderDetail.OrderCode}",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Information);

            if (ask == DialogResult.Yes)
            {
                using var sfd = new SaveFileDialog
                {
                    Filter = "Text Receipt (*.txt)|*.txt",
                    FileName = $"{_selectedOrderDetail.OrderCode}_Reprint.txt"
                };
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllText(sfd.FileName, receipt, new UTF8Encoding(true));
                }
            }
        }

        // Hủy đơn hàng & Hoàn trả tồn kho tự động bằng ADO.NET SqlTransaction (DELETE /api/Checkout/cancel/{id})
        private async void btnCancelOrder_Click(object? sender, EventArgs e)
        {
            if (!_selectedOrderId.HasValue)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn cần hủy & hoàn kho!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = _selectedOrderId.Value;
            var confirm = MessageBox.Show(
                $"Xác nhận hủy hóa đơn ID = {id}?\nHệ thống sẽ tự động hoàn trả tồn kho sản phẩm và trừ lại điểm thưởng đã tích.",
                "Xác nhận hủy đơn hàng",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                var res = await ApiClientService.Client.DeleteAsync($"Checkout/cancel/{id}");
                if (res.IsSuccessStatusCode)
                {
                    MessageBox.Show($"Đã hủy hóa đơn #{id} và hoàn trả tồn kho thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadSalesAsync(all: true);
                }
                else
                {
                    string err = "Không thể hủy hóa đơn!";
                    try
                    {
                        var body = await res.Content.ReadAsStringAsync();
                        using var doc = JsonDocument.Parse(body);
                        if (doc.RootElement.TryGetProperty("errorDetail", out var det))
                            err = det.GetString() ?? err;
                        else if (doc.RootElement.TryGetProperty("message", out var msg))
                            err = msg.GetString() ?? err;
                    }
                    catch { }
                    MessageBox.Show(err, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    public class MySalesResponseDto
    {
        public string Cashier { get; set; } = string.Empty;
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalItemsSold { get; set; }
        public List<SalesOrderItemDto> Orders { get; set; } = new();
    }

    public class SalesOrderItemDto
    {
        public int OrderId { get; set; }
        public string OrderCode { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerPhone { get; set; } = string.Empty;
        public string CashierUsername { get; set; } = string.Empty;
        public int TotalItems { get; set; }
        public decimal FinalAmount { get; set; }
        public int RewardPoints { get; set; }
    }

    public class OrderDetailResponseDto
    {
        public int OrderId { get; set; }
        public string OrderCode { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public string CashierUsername { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerPhone { get; set; } = string.Empty;
        public int TotalItems { get; set; }
        public decimal FinalAmount { get; set; }
        public int RewardPoints { get; set; }
        public List<OrderLineDto> Items { get; set; } = new();
    }

    public class OrderLineDto
    {
        public int OrderDetailId { get; set; }
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get; set; }
    }
}
