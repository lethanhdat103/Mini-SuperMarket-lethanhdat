using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormLogin : Form
    {
        private static readonly HttpClient _client = new HttpClient
        {
            BaseAddress = new Uri(ApiClientService.BaseApiUrl)
        };

        public FormLogin()
        {
            InitializeComponent();
        }

        // Sự kiện khi người dùng bấm nút Đăng nhập
        private async void btnLogin_Click(object? sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string password = txtPass.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnLogin.Enabled = false;
            try
            {
                var loginData = new { Username = username, Password = password };
                var response = await _client.PostAsJsonAsync("auth/login", loginData);

                if (response.IsSuccessStatusCode)
                {
                    var jsonString = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(jsonString);

                    SessionManager.JwtToken = doc.RootElement.GetProperty("token").GetString() ?? string.Empty;
                    SessionManager.CurrentRole = doc.RootElement.GetProperty("role").GetString() ?? string.Empty;
                    SessionManager.CurrentUsername = doc.RootElement.TryGetProperty("username", out var uProp)
                        ? (uProp.GetString() ?? username)
                        : username;
                    SessionManager.CurrentFullName = doc.RootElement.TryGetProperty("fullName", out var fProp)
                        ? (fProp.GetString() ?? username)
                        : username;

                    MessageBox.Show(
                        $"Đăng nhập thành công!\nNhân viên: {SessionManager.CurrentFullName}\nVai trò: {SessionManager.CurrentRole}",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    // Mở khung điều phối trung tâm FormMainShell (Single-Form Architecture Buổi 4)
                    using FormMainShell mainShell = new FormMainShell();
                    this.Hide();
                    var result = mainShell.ShowDialog();

                    if (result == DialogResult.Retry)
                    {
                        // Người dùng bấm Đăng xuất -> quay lại màn hình đăng nhập
                        SessionManager.Clear();
                        txtPass.Text = string.Empty;
                        this.Show();
                        txtUser.Focus();
                        txtUser.SelectAll();
                    }
                    else
                    {
                        this.Close();
                    }
                }
                else
                {
                    string errMsg = "Sai tài khoản hoặc mật khẩu!";
                    try
                    {
                        var body = await response.Content.ReadAsStringAsync();
                        using var errDoc = JsonDocument.Parse(body);
                        if (errDoc.RootElement.TryGetProperty("message", out var msgProp))
                        {
                            errMsg = msgProp.GetString() ?? errMsg;
                        }
                    }
                    catch { }

                    MessageBox.Show(errMsg, "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối đến Server: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!this.IsDisposed)
                {
                    btnLogin.Enabled = true;
                }
            }
        }
    }
}
