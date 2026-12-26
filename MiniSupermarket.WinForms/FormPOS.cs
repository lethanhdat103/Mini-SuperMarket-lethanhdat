using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms
{
    public partial class FormPOS : Form
    {
        private readonly List<CartItemDto> _cart = new();
        private List<ProductDto> _allProducts = new();
        private string _matchedCustomerName = "Khách vãng lai";

        public bool HasPendingCartItems => _cart.Count > 0;

        public FormPOS()
        {
            InitializeComponent();
            SetupGrids();
            cboPaymentMethod.Items.AddRange(new object[] { "Tiền mặt", "Chuyển khoản / QR", "Thẻ ngân hàng" });
            cboPaymentMethod.SelectedIndex = 0;
        }

        private void SetupGrids()
        {
            // Bảng chọn nhanh sản phẩm
            dgvQuickProducts.AutoGenerateColumns = false;
            dgvQuickProducts.Columns.Clear();
            dgvQuickProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Barcode", HeaderText = "Mã vạch", Width = 115 });
            dgvQuickProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductName", HeaderText = "Tên Sản Phẩm (Click đúp để thêm)", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvQuickProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Price", HeaderText = "Giá bán", Width = 95, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" } });
            dgvQuickProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "StockQuantity", HeaderText = "Tồn", Width = 55 });

            // Bảng giỏ hàng thanh toán
            dgvCart.AutoGenerateColumns = false;
            dgvCart.Columns.Clear();
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductId", HeaderText = "Mã SP", Width = 65 });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductName", HeaderText = "Tên Sản Phẩm Trong Giỏ", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "UnitPrice", HeaderText = "Đơn Giá", Width = 100, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" } });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Quantity", HeaderText = "SL", Width = 55 });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TotalPrice", HeaderText = "Thành Tiền", Width = 115, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" } });
        }

        private async void FormPOS_Load(object? sender, EventArgs e)
        {
            await LoadQuickProductsAsync();
            txtBarcode.Focus();
        }

        private async Task LoadQuickProductsAsync()
        {
            try
            {
                _allProducts = await ApiClientService.Client.GetFromJsonAsync<List<ProductDto>>("products") ?? new List<ProductDto>();
                BindQuickProducts(txtQuickSearch.Text.Trim());

                // Đổ danh sách vào ComboBox chọn sản phẩm thủ công
                var manualItems = _allProducts.Select(p => new ManualProductItem
                {
                    Product = p,
                    DisplayText = $"{p.ProductName} — {p.Price:N0}đ (Tồn: {p.StockQuantity})"
                }).ToList();

                cboManualProduct.DisplayMember = "DisplayText";
                cboManualProduct.DataSource = manualItems;
            }
            catch
            {
                // Không làm gián đoạn nếu API tạm chưa phản hồi
            }
        }

        private void BindQuickProducts(string keyword)
        {
            var filtered = string.IsNullOrWhiteSpace(keyword)
                ? _allProducts
                : _allProducts.Where(p =>
                    p.ProductName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                    p.Barcode.Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList();

            dgvQuickProducts.DataSource = null;
            dgvQuickProducts.DataSource = filtered;
        }

        private void txtQuickSearch_TextChanged(object? sender, EventArgs e)
        {
            BindQuickProducts(txtQuickSearch.Text.Trim());
        }

        // Click đúp sản phẩm ở bảng chọn nhanh -> thêm ngay vào giỏ hàng
        private void dgvQuickProducts_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvQuickProducts.Rows[e.RowIndex].DataBoundItem is ProductDto prod)
            {
                AddProductToCart(prod, 1);
            }
        }

        // Thêm sản phẩm đã chọn thủ công từ ComboBox + Số lượng
        private void btnAddManual_Click(object? sender, EventArgs e)
        {
            if (cboManualProduct.SelectedItem is ManualProductItem selected)
            {
                int qty = (int)nudManualQty.Value;
                AddProductToCart(selected.Product, qty);
                nudManualQty.Value = 1;
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Bắt sự kiện quét mã Barcode (nhấn Enter)
        private async void txtBarcode_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !string.IsNullOrWhiteSpace(txtBarcode.Text))
            {
                e.SuppressKeyPress = true;
                string barcode = txtBarcode.Text.Trim();
                txtBarcode.Clear();
                await AddProductToCartByBarcodeAsync(barcode);
                txtBarcode.Focus();
            }
        }

        private async void btnAddBarcode_Click(object? sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtBarcode.Text))
            {
                string barcode = txtBarcode.Text.Trim();
                txtBarcode.Clear();
                await AddProductToCartByBarcodeAsync(barcode);
                txtBarcode.Focus();
            }
        }

        private async Task AddProductToCartByBarcodeAsync(string barcode)
        {
            try
            {
                var response = await ApiClientService.Client.GetAsync($"products/barcode/{Uri.EscapeDataString(barcode)}");
                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show($"Không tìm thấy sản phẩm có mã vạch '{barcode}'!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var product = await response.Content.ReadFromJsonAsync<ProductDto>();
                if (product == null)
                {
                    MessageBox.Show("Không tìm thấy sản phẩm có mã vạch này!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                AddProductToCart(product);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddProductToCart(ProductDto product, int quantityToAdd = 1)
        {
            var existingItem = _cart.FirstOrDefault(c => c.ProductId == product.ProductId);
            int desiredQty = (existingItem?.Quantity ?? 0) + quantityToAdd;
            if (desiredQty > product.StockQuantity)
            {
                MessageBox.Show($"Sản phẩm '{product.ProductName}' chỉ còn {product.StockQuantity} trong kho!", "Cảnh báo tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (existingItem != null)
            {
                existingItem.Quantity += quantityToAdd;
            }
            else
            {
                _cart.Add(new CartItemDto
                {
                    ProductId = product.ProductId,
                    ProductName = product.ProductName,
                    UnitPrice = product.Price,
                    Quantity = quantityToAdd,
                    MaxStock = product.StockQuantity
                });
            }

            UpdateCartDisplay();
        }

        // Tăng số lượng món đang chọn trong giỏ
        private void btnIncQty_Click(object? sender, EventArgs e)
        {
            if (dgvCart.CurrentRow?.DataBoundItem is CartItemDto item)
            {
                if (item.MaxStock > 0 && item.Quantity + 1 > item.MaxStock)
                {
                    MessageBox.Show($"Sản phẩm '{item.ProductName}' chỉ còn {item.MaxStock} trong kho!", "Cảnh báo tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                item.Quantity++;
                UpdateCartDisplay();
            }
        }

        // Giảm số lượng món đang chọn trong giỏ
        private void btnDecQty_Click(object? sender, EventArgs e)
        {
            if (dgvCart.CurrentRow?.DataBoundItem is CartItemDto item)
            {
                if (item.Quantity > 1)
                {
                    item.Quantity--;
                }
                else
                {
                    _cart.Remove(item);
                }
                UpdateCartDisplay();
            }
        }

        // Xóa món đang chọn khỏi giỏ
        private void btnRemoveItem_Click(object? sender, EventArgs e)
        {
            if (dgvCart.CurrentRow?.DataBoundItem is CartItemDto item)
            {
                _cart.Remove(item);
                UpdateCartDisplay();
            }
        }

        // Tra cứu khách hàng thân thiết theo SĐT & tự áp ưu đãi hạng thẻ
        private async void txtCustomerPhone_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await LookupCustomerByPhoneAsync();
            }
        }

        private async void txtCustomerPhone_Leave(object? sender, EventArgs e)
        {
            await LookupCustomerByPhoneAsync();
        }

        private async Task LookupCustomerByPhoneAsync()
        {
            string phone = txtCustomerPhone.Text.Trim();
            if (string.IsNullOrEmpty(phone))
            {
                _matchedCustomerName = "Khách vãng lai";
                lblCustomerName.Text = "Khách vãng lai (Giảm 0%)";
                lblCustomerName.ForeColor = Color.DimGray;
                nudDiscountPercent.Value = 0;
                return;
            }

            try
            {
                var list = await ApiClientService.Client.GetFromJsonAsync<List<CustomerDto>>($"customers/search?keyword={Uri.EscapeDataString(phone)}");
                var matched = list?.FirstOrDefault(c => c.PhoneNumber == phone) ?? list?.FirstOrDefault();
                if (matched != null)
                {
                    _matchedCustomerName = matched.CustomerName;
                    decimal autoDiscount = matched.MembershipRank switch
                    {
                        "Bạch Kim" => 10,
                        "Vàng" => 5,
                        "Bạc" => 2,
                        _ => 0
                    };
                    nudDiscountPercent.Value = autoDiscount;
                    lblCustomerName.Text = $"{matched.CustomerName} — Hạng: {matched.MembershipRank} ({matched.RewardPoints}đ | -{autoDiscount}%)";
                    lblCustomerName.ForeColor = Color.FromArgb(22, 163, 74);
                }
                else
                {
                    _matchedCustomerName = "Khách vãng lai";
                    lblCustomerName.Text = "Không tìm thấy thành viên (Tính khách vãng lai)";
                    lblCustomerName.ForeColor = Color.DarkOrange;
                    nudDiscountPercent.Value = 0;
                }
            }
            catch
            {
                _matchedCustomerName = "Khách vãng lai";
                lblCustomerName.Text = "Khách vãng lai";
            }
        }

        private decimal GetSubTotal() => _cart.Sum(x => x.TotalPrice);
        private decimal GetDiscountAmount() => Math.Round(GetSubTotal() * (nudDiscountPercent.Value / 100m), 0);
        private decimal GetFinalTotal() => Math.Max(0m, GetSubTotal() - GetDiscountAmount());

        private void UpdateCartDisplay()
        {
            dgvCart.DataSource = null;
            dgvCart.DataSource = _cart;

            decimal subTotal = GetSubTotal();
            decimal discount = GetDiscountAmount();
            decimal finalTotal = GetFinalTotal();

            lblSubTotal.Text = $"Tạm tính: {subTotal:N0} đ   |   Giảm: -{discount:N0} đ";
            lblTotalAmount.Text = $"{finalTotal:N0} đ";

            if (cboPaymentMethod.SelectedIndex > 0)
            {
                txtCashReceived.Text = finalTotal.ToString("0");
            }
            CalculateChange();
        }

        private void nudDiscountPercent_ValueChanged(object? sender, EventArgs e)
        {
            UpdateCartDisplay();
        }

        private void cboPaymentMethod_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cboPaymentMethod.SelectedIndex > 0)
            {
                // Chuyển khoản / Thẻ -> tự điền đúng số tiền phải thu
                txtCashReceived.Text = GetFinalTotal().ToString("0");
                txtCashReceived.ReadOnly = true;
            }
            else
            {
                txtCashReceived.ReadOnly = false;
            }
            CalculateChange();
        }

        private void txtCashReceived_TextChanged(object? sender, EventArgs e)
        {
            CalculateChange();
        }

        private void QuickCash_Click(object? sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag != null)
            {
                cboPaymentMethod.SelectedIndex = 0;
                if (btn.Tag.ToString() == "EXACT")
                {
                    txtCashReceived.Text = GetFinalTotal().ToString("0");
                }
                else
                {
                    txtCashReceived.Text = btn.Tag.ToString();
                }
            }
        }

        private void CalculateChange()
        {
            decimal total = GetFinalTotal();
            if (decimal.TryParse(txtCashReceived.Text.Replace(",", "").Trim(), out decimal cashReceived))
            {
                decimal change = cashReceived - total;
                lblChange.Text = change >= 0 ? $"{change:N0} đ" : "Chưa đủ tiền!";
                lblChange.ForeColor = change >= 0 ? Color.FromArgb(22, 163, 74) : Color.Red;
            }
            else
            {
                lblChange.Text = "0 đ";
                lblChange.ForeColor = Color.Black;
            }
        }

        private async void btnCheckout_Click(object? sender, EventArgs e)
        {
            if (_cart.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal subTotal = GetSubTotal();
            decimal discount = GetDiscountAmount();
            decimal finalTotal = GetFinalTotal();
            string paymentMethod = cboPaymentMethod.SelectedItem?.ToString() ?? "Tiền mặt";

            decimal cashGiven = finalTotal;
            if (paymentMethod == "Tiền mặt" && !string.IsNullOrWhiteSpace(txtCashReceived.Text))
            {
                if (!decimal.TryParse(txtCashReceived.Text.Replace(",", "").Trim(), out cashGiven) || cashGiven < finalTotal)
                {
                    MessageBox.Show("Số tiền khách đưa chưa đủ để thanh toán!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            var cartSnapshot = _cart.Select(i => new CartItemDto
            {
                ProductId = i.ProductId,
                ProductName = i.ProductName,
                UnitPrice = i.UnitPrice,
                Quantity = i.Quantity
            }).ToList();

            var orderRequest = new
            {
                CashierUsername = SessionManager.CurrentUsername,
                CustomerPhone = txtCustomerPhone.Text.Trim(),
                DiscountAmount = discount,
                PaymentMethod = paymentMethod,
                Items = _cart.Select(i => new { i.ProductId, i.Quantity, i.UnitPrice }).ToList()
            };

            btnCheckout.Enabled = false;
            try
            {
                var response = await ApiClientService.Client.PostAsJsonAsync("orders/checkout", orderRequest);
                if (response.IsSuccessStatusCode)
                {
                    string orderCode = $"HD{DateTime.Now:yyyyMMdd-HHmmss}";
                    int rewardPoints = (int)(finalTotal / 10000m);

                    try
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        using var doc = JsonDocument.Parse(json);
                        orderCode = doc.RootElement.GetProperty("orderCode").GetString() ?? orderCode;
                        rewardPoints = doc.RootElement.GetProperty("rewardPoints").GetInt32();
                    }
                    catch { }

                    string receiptText = BuildReceiptText(
                        orderCode,
                        SessionManager.CurrentUsername,
                        _matchedCustomerName,
                        txtCustomerPhone.Text.Trim(),
                        paymentMethod,
                        cartSnapshot,
                        subTotal,
                        discount,
                        finalTotal,
                        cashGiven,
                        Math.Max(0, cashGiven - finalTotal),
                        rewardPoints);

                    var printPrompt = MessageBox.Show(
                        receiptText + "\n\nBạn có muốn lưu file hóa đơn (.txt) để in cho khách không?",
                        "Thanh toán thành công — Phiếu tính tiền",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Information);

                    if (printPrompt == DialogResult.Yes)
                    {
                        using var sfd = new SaveFileDialog
                        {
                            Filter = "Text Receipt (*.txt)|*.txt",
                            FileName = $"{orderCode}.txt"
                        };
                        if (sfd.ShowDialog() == DialogResult.OK)
                        {
                            File.WriteAllText(sfd.FileName, receiptText, new UTF8Encoding(true));
                        }
                    }

                    // Dọn giỏ & cập nhật lại tồn kho trên bảng chọn nhanh
                    _cart.Clear();
                    nudDiscountPercent.Value = 0;
                    cboPaymentMethod.SelectedIndex = 0;
                    UpdateCartDisplay();
                    txtCashReceived.Clear();
                    txtCustomerPhone.Clear();
                    _matchedCustomerName = "Khách vãng lai";
                    lblCustomerName.Text = "Khách vãng lai (Giảm 0%)";
                    lblCustomerName.ForeColor = Color.DimGray;
                    await LoadQuickProductsAsync();
                    txtBarcode.Focus();
                }
                else
                {
                    string err = "Thanh toán thất bại từ máy chủ!";
                    try
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        using var doc = JsonDocument.Parse(json);
                        if (doc.RootElement.TryGetProperty("message", out var msg))
                        {
                            err = msg.GetString() ?? err;
                        }
                    }
                    catch { }
                    MessageBox.Show(err, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnCheckout.Enabled = true;
            }
        }

        public static string BuildReceiptText(
            string orderCode,
            string cashier,
            string customerName,
            string customerPhone,
            string paymentMethod,
            List<CartItemDto> items,
            decimal subTotal,
            decimal discount,
            decimal finalTotal,
            decimal cashGiven,
            decimal change,
            int rewardPoints)
        {
            var sb = new StringBuilder();
            sb.AppendLine("==========================================");
            sb.AppendLine("      CỬA HÀNG BÁCH HÓA XANH AN PHƯỚC     ");
            sb.AppendLine("           PHIẾU THANH TOÁN POS           ");
            sb.AppendLine("==========================================");
            sb.AppendLine($"Mã HĐ      : {orderCode}");
            sb.AppendLine($"Ngày giờ   : {DateTime.Now:dd/MM/yyyy HH:mm:ss}");
            sb.AppendLine($"Thu ngân   : {cashier}");
            sb.AppendLine($"Khách hàng : {customerName}" + (string.IsNullOrWhiteSpace(customerPhone) ? "" : $" ({customerPhone})"));
            sb.AppendLine($"Thanh toán : {paymentMethod}");
            sb.AppendLine("------------------------------------------");
            foreach (var it in items)
            {
                sb.AppendLine($"{it.ProductName}");
                sb.AppendLine($"   {it.Quantity} x {it.UnitPrice:N0}đ = {it.TotalPrice:N0}đ");
            }
            sb.AppendLine("------------------------------------------");
            sb.AppendLine($"Tạm tính   : {subTotal:N0} đ");
            if (discount > 0)
            {
                sb.AppendLine($"Giảm giá   : -{discount:N0} đ");
            }
            sb.AppendLine($"TỔNG CỘNG  : {finalTotal:N0} đ");
            sb.AppendLine($"Khách đưa  : {cashGiven:N0} đ");
            sb.AppendLine($"Tiền thừa  : {change:N0} đ");
            sb.AppendLine($"Điểm cộng  : +{rewardPoints} điểm");
            sb.AppendLine("==========================================");
            sb.AppendLine("   Cảm ơn quý khách & hẹn gặp lại!        ");
            return sb.ToString();
        }

        private void btnClearCart_Click(object? sender, EventArgs e)
        {
            if (_cart.Count == 0)
            {
                return;
            }

            var confirm = MessageBox.Show("Bạn có chắc muốn hủy toàn bộ giỏ hàng hiện tại?", "Xác nhận hủy", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                _cart.Clear();
                UpdateCartDisplay();
                txtCashReceived.Clear();
                txtBarcode.Focus();
            }
        }

        private void FormPOS_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F2)
            {
                txtBarcode.Focus();
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.F3)
            {
                txtCustomerPhone.Focus();
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.F9)
            {
                btnCheckout_Click(btnCheckout, EventArgs.Empty);
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Escape)
            {
                btnClearCart_Click(btnClearCart, EventArgs.Empty);
                e.SuppressKeyPress = true;
            }
        }
    }

    public class ManualProductItem
    {
        public ProductDto Product { get; set; } = null!;
        public string DisplayText { get; set; } = string.Empty;
    }

    public class CartItemDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public int MaxStock { get; set; }
        public decimal TotalPrice => UnitPrice * Quantity;
    }
}
