using System.Windows;
using System.Windows.Input;

namespace HeThongPhat
{
    public partial class LoginWindow : Window
    {
        private AppSettings _settings;

        public LoginWindow()
        {
            InitializeComponent();
            // Đồng bộ mật khẩu lúc khởi động
            txtPassVisible.Text = txtPassHidden.Password;

            _settings = AppSettings.Load();
        }

        // Chức năng: Kéo thả cửa sổ lơ lửng
        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                this.DragMove();
            }
        }

        // Chức năng: Bấm nút Đăng Nhập
        private void btnLogIn_Click(object sender, RoutedEventArgs e)
        {
            // 1. Lấy dữ liệu người dùng nhập (xóa khoảng trắng thừa)
            string username = txtUser.Text.Trim();

            // Lấy mật khẩu tùy theo trạng thái "con mắt" đang đóng hay mở
            string password = txtPassHidden.Visibility == Visibility.Visible
                              ? txtPassHidden.Password
                              : txtPassVisible.Text;

            // 2. Chốt chặn: Kiểm tra xem có ô nào bị bỏ trống không
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Đồng chí vui lòng nhập đầy đủ Tên đăng nhập và Mật khẩu!",
                                "Thông báo",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                return; // Lệnh này giúp dừng ngay lập tức, không chạy phần kiểm tra đúng/sai bên dưới nữa
            }

            // 3. Nếu đã nhập đủ, tiến hành kiểm tra đúng sai (Tài khoản: viewer / Mật khẩu: 123456)
            if (username == _settings.username && password == _settings.password)
            {
                // Mở giao diện chính và đóng cửa sổ đăng nhập
                var main = new MainWindow();
                main.Show();

                // Nếu cửa sổ đăng nhập là cửa sổ chính của ứng dụng, đặt MainWindow mới
                if (Application.Current != null && Application.Current.MainWindow == this)
                {
                    Application.Current.MainWindow = main;
                }

                this.Close();
            }
            else
            {
                MessageBox.Show("Tài khoản hoặc mật khẩu không chính xác!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        //Lưu cài đặt ( Mật khẩu mới )
        private void btnSaveSettings_Click(object sender, RoutedEventArgs e)
        {
            string oldPass = txtOldPassword.Password;
            string newPass = txtNewPassword.Password;
            string confirmPass = txtConfirmPassword.Password;

            if(oldPass != _settings.password)
            {
                MessageBox.Show("Mật khẩu cũ không đúng!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if(string.IsNullOrEmpty(newPass) || string.IsNullOrEmpty(confirmPass))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ mật khẩu mới và xác nhận mật khẩu!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if(newPass != confirmPass)
            {
                MessageBox.Show("Mật khẩu mới và xác nhận mật khẩu không khớp!", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            //Lưu setting
            _settings.password = newPass;
            _settings.Save();

            //clear các ô sau khi lưu
            txtOldPassword.Clear();
            txtNewPassword.Clear();
            txtConfirmPassword.Clear();

            MessageBox.Show("Cài đặt đã được lưu thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            SettingsPanel.Visibility = Visibility.Collapsed;
            LoginPanel.Visibility = Visibility.Visible;
        }

        // Chức năng: Đóng mở bảng Cài đặt
        private void btnToggleSettings_Click(object sender, RoutedEventArgs e)
        {
            if (LoginPanel.Visibility == Visibility.Visible)
            {
                LoginPanel.Visibility = Visibility.Collapsed;
                SettingsPanel.Visibility = Visibility.Visible;
            }
            else
            {
                SettingsPanel.Visibility = Visibility.Collapsed;
                LoginPanel.Visibility = Visibility.Visible;
            }
        }

        // Chức năng: Bật/Tắt con mắt nhìn mật khẩu
        private void btnTogglePass_Click(object sender, RoutedEventArgs e)
        {
            if (txtPassHidden.Visibility == Visibility.Visible)
            {
                // Mở mắt (Hiện Text, Ẩn Password)
                txtPassHidden.Visibility = Visibility.Collapsed;
                txtPassVisible.Visibility = Visibility.Visible;
                txtTogglePassGlyph.Text = "👁\u20E0"; // Ký hiệu mắt gạch chéo

                txtPassVisible.Text = txtPassHidden.Password;
                txtPassVisible.Focus();
                txtPassVisible.SelectionStart = txtPassVisible.Text.Length;
            }
            else
            {
                // Nhắm mắt (Hiện Password, Ẩn Text)
                txtPassHidden.Visibility = Visibility.Visible;
                txtPassVisible.Visibility = Visibility.Collapsed;
                txtTogglePassGlyph.Text = "👁"; // Ký hiệu mắt bình thường

                txtPassHidden.Password = txtPassVisible.Text;
                txtPassHidden.Focus();
            }
        }

        // Chức năng: Đóng ứng dụng
        private void btnCloseApp_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}