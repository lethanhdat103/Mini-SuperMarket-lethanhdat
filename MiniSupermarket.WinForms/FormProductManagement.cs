using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormProductManagement : Form
    {
        private bool _isLoadingFilters = false;

        public FormProductManagement()
        {
            InitializeComponent();
        }

        private HttpClient GetAuthenticatedClient()
        {
            var client = new HttpClient
            {
                BaseAddress = new Uri(ApiClientService.BaseApiUrl)
            };

            if (!string.IsNullOrEmpty(SessionManager.JwtToken))
            {
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            }

            return client;
        }

        private async void FormProductManagement_Load(object? sender, EventArgs e)
        {
            // Phân quyền giao diện (Buổi 4): Admin & Warehouse được Thêm / Sửa / Xóa sản phẩm
            bool canManageProducts = SessionManager.CurrentRole == "Admin" || SessionManager.CurrentRole == "Warehouse";
            if (!canManageProducts)
            {
                btnAdd.Enabled = false;
                btnAdd.Text = "Thêm (Admin/Kho)";
                btnUpdate.Enabled = false;
                btnUpdate.Text = "Sửa (Admin/Kho)";
                btnDelete.Enabled = false;
                btnDelete.Text = "Xóa (Admin/Kho)";
                txtBarcode.ReadOnly = true;
                txtProductName.ReadOnly = true;
                txtPrice.ReadOnly = true;
                txtStockQuantity.ReadOnly = true;
                cboCategory.Enabled = false;
            }

            if (!string.IsNullOrEmpty(SessionManager.CurrentRole))
            {
                this.Text = $"Bách hóa Xanh An Phước - Quản lý Sản phẩm ({SessionManager.CurrentRole})";
            }

            await LoadCategoriesForComboBoxesAsync();
            await LoadProductsAsync();
        }

        private async Task LoadCategoriesForComboBoxesAsync()
        {
            try
            {
                _isLoadingFilters = true;
                using var client = GetAuthenticatedClient();
                var categories = await client.GetFromJsonAsync<List<CategoryDto>>("categories") ?? new List<CategoryDto>();

                // ComboBox chọn nhóm hàng khi thêm/sửa sản phẩm
                cboCategory.DisplayMember = "CategoryName";
                cboCategory.ValueMember = "CategoryId";
                cboCategory.DataSource = new List<CategoryDto>(categories);

                // ComboBox lọc theo nhóm hàng
                var filterList = new List<CategoryDto>
                {
                    new CategoryDto { CategoryId = 0, CategoryName = "-- Tất cả nhóm hàng --" }
                };
                filterList.AddRange(categories);

                cboFilterCategory.DisplayMember = "CategoryName";
                cboFilterCategory.ValueMember = "CategoryId";
                cboFilterCategory.DataSource = filterList;
                cboFilterCategory.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải danh sách nhóm hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isLoadingFilters = false;
            }
        }

        private async Task LoadProductsAsync(int? categoryId = null)
        {
            try
            {
                using var client = GetAuthenticatedClient();
                string url = (categoryId.HasValue && categoryId.Value > 0)
                    ? $"products?categoryId={categoryId.Value}"
                    : "products";

                var products = await client.GetFromJsonAsync<List<ProductDto>>(url);
                dgvProducts.DataSource = products;

                if (dgvProducts.Columns["Price"] != null)
                {
                    dgvProducts.Columns["Price"].DefaultCellStyle.Format = "N0";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi quyền truy cập hoặc mất kết nối: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnLoad_Click(object? sender, EventArgs e)
        {
            txtKeyword.Text = string.Empty;
            if (cboFilterCategory.Items.Count > 0)
            {
                _isLoadingFilters = true;
                cboFilterCategory.SelectedIndex = 0;
                _isLoadingFilters = false;
            }
            await LoadProductsAsync();
        }

        private async void cboFilterCategory_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_isLoadingFilters)
            {
                return;
            }
            await SearchOrFilterProductsAsync();
        }

        private void dgvProducts_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvProducts.Rows[e.RowIndex];
                txtProductId.Text = row.Cells["ProductId"].Value?.ToString() ?? string.Empty;
                txtBarcode.Text = row.Cells["Barcode"].Value?.ToString() ?? string.Empty;
                txtProductName.Text = row.Cells["ProductName"].Value?.ToString() ?? string.Empty;
                txtPrice.Text = row.Cells["Price"].Value?.ToString() ?? "0";
                txtStockQuantity.Text = row.Cells["StockQuantity"].Value?.ToString() ?? "0";

                if (int.TryParse(row.Cells["CategoryId"].Value?.ToString(), out int catId))
                {
                    cboCategory.SelectedValue = catId;
                }
            }
        }

        private async void btnAdd_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBarcode.Text) || string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show("Vui lòng nhập mã vạch và tên sản phẩm!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtPrice.Text.Trim(), out decimal price) || price < 0)
            {
                MessageBox.Show("Giá bán phải là số không âm hợp lệ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtStockQuantity.Text.Trim(), out int stock) || stock < 0)
            {
                MessageBox.Show("Số lượng tồn kho phải là số nguyên không âm!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboCategory.SelectedValue == null || !int.TryParse(cboCategory.SelectedValue.ToString(), out int categoryId))
            {
                MessageBox.Show("Vui lòng chọn nhóm hàng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var newProduct = new
            {
                Barcode = txtBarcode.Text.Trim(),
                ProductName = txtProductName.Text.Trim(),
                Price = price,
                StockQuantity = stock,
                CategoryId = categoryId
            };

            try
            {
                using var client = GetAuthenticatedClient();
                var response = await client.PostAsJsonAsync("products", newProduct);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Thêm sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await SearchOrFilterProductsAsync();
                    ClearInputs();
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
                {
                    MessageBox.Show("Bạn không có quyền thêm sản phẩm! (Chỉ Admin mới được phép)", "Không đủ quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    string detail = await ExtractErrorMessageAsync(response, "Kiểm tra lại thông tin hoặc mã vạch bị trùng.");
                    MessageBox.Show($"Thêm mới thất bại!\n{detail}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtProductId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtPrice.Text.Trim(), out decimal price) || price < 0)
            {
                MessageBox.Show("Giá bán phải là số không âm hợp lệ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtStockQuantity.Text.Trim(), out int stock) || stock < 0)
            {
                MessageBox.Show("Số lượng tồn kho phải là số nguyên không âm!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboCategory.SelectedValue == null || !int.TryParse(cboCategory.SelectedValue.ToString(), out int categoryId))
            {
                MessageBox.Show("Vui lòng chọn nhóm hàng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var updateProduct = new
            {
                ProductId = id,
                Barcode = txtBarcode.Text.Trim(),
                ProductName = txtProductName.Text.Trim(),
                Price = price,
                StockQuantity = stock,
                CategoryId = categoryId
            };

            try
            {
                using var client = GetAuthenticatedClient();
                var response = await client.PutAsJsonAsync($"products/{id}", updateProduct);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Cập nhật sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await SearchOrFilterProductsAsync();
                    ClearInputs();
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
                {
                    MessageBox.Show("Bạn không có quyền sửa sản phẩm! (Chỉ Admin mới được phép)", "Không đủ quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    string detail = await ExtractErrorMessageAsync(response, "Kiểm tra lại thông tin hoặc mã vạch bị trùng.");
                    MessageBox.Show($"Cập nhật thất bại!\n{detail}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDelete_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtProductId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show($"Bạn có chắc muốn xóa sản phẩm ID = {id}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    using var client = GetAuthenticatedClient();
                    var response = await client.DeleteAsync($"products/{id}");
                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Xóa sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        await SearchOrFilterProductsAsync();
                        ClearInputs();
                    }
                    else if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
                    {
                        MessageBox.Show("Bạn không có quyền xóa sản phẩm! (Chỉ Admin mới được phép)", "Không đủ quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        string detail = await ExtractErrorMessageAsync(response, "Không thể xóa sản phẩm.");
                        MessageBox.Show($"Xóa thất bại!\n{detail}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private async void btnSearch_Click(object? sender, EventArgs e)
        {
            await SearchOrFilterProductsAsync();
        }

        private async Task SearchOrFilterProductsAsync()
        {
            string keyword = txtKeyword.Text.Trim();
            int filterCatId = 0;
            if (cboFilterCategory.SelectedValue != null)
            {
                int.TryParse(cboFilterCategory.SelectedValue.ToString(), out filterCatId);
            }

            if (string.IsNullOrEmpty(keyword))
            {
                await LoadProductsAsync(filterCatId > 0 ? filterCatId : null);
                return;
            }

            try
            {
                using var client = GetAuthenticatedClient();
                string url = $"products/search?keyword={Uri.EscapeDataString(keyword)}";
                if (filterCatId > 0)
                {
                    url += $"&categoryId={filterCatId}";
                }

                var result = await client.GetFromJsonAsync<List<ProductDto>>(url);
                dgvProducts.DataSource = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm kiếm sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static async Task<string> ExtractErrorMessageAsync(HttpResponseMessage response, string fallback)
        {
            try
            {
                string body = await response.Content.ReadAsStringAsync();
                if (string.IsNullOrWhiteSpace(body))
                {
                    return fallback;
                }

                using var doc = JsonDocument.Parse(body);
                if (doc.RootElement.TryGetProperty("message", out var msgProp))
                {
                    return msgProp.GetString() ?? fallback;
                }

                if (doc.RootElement.TryGetProperty("errors", out var errorsProp) && errorsProp.ValueKind == JsonValueKind.Object)
                {
                    var messages = new List<string>();
                    foreach (var field in errorsProp.EnumerateObject())
                    {
                        if (field.Value.ValueKind == JsonValueKind.Array)
                        {
                            foreach (var err in field.Value.EnumerateArray())
                            {
                                var text = err.GetString();
                                if (!string.IsNullOrWhiteSpace(text))
                                {
                                    messages.Add("- " + text);
                                }
                            }
                        }
                    }

                    if (messages.Count > 0)
                    {
                        return string.Join(Environment.NewLine, messages);
                    }
                }
            }
            catch
            {
                // Dùng thông báo mặc định nếu JSON không đúng chuẩn
            }

            return fallback;
        }

        private void ClearInputs()
        {
            txtProductId.Text = string.Empty;
            txtBarcode.Text = string.Empty;
            txtProductName.Text = string.Empty;
            txtPrice.Text = "0";
            txtStockQuantity.Text = "0";
            if (cboCategory.Items.Count > 0)
            {
                cboCategory.SelectedIndex = 0;
            }
        }
    }

    public class ProductDto
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public bool IsLowStock { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
    }
}
