using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Diagnostics;


namespace HeThongPhat
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        // --- HÀM HELPER: CHUYÊN ĐỂ SẢN XUẤT RA 1 CÁI CARD WPF SIÊU ĐẸP ---
        // Bo góc (`CornerRadius`) và Bóng đổ (`DropShadowEffect`) là mặc định, cực sắc nét.
        // Đã thêm tham số 'windowTag' để gắn thông tin cửa sổ vào thẻ
        private Border CreateModernDataCard(string title, string subtitle, Color themeColor, string iconEmoji, string windowTag)
        {
            // 1. Chỉ giữ lại Kích thước, Margin và Tag (Vì mỗi thẻ giống nhau cái này)
            var cardFrame = new Border
            {
                Width = 250, // Tăng nhẹ chiều rộng để chữ không bị bó hẹp
                Height = 250, // Tăng nhẹ chiều cao
                Margin = new Thickness(0, 0, 25, 25),
                Tag = windowTag // Gắn tên cửa sổ vào đây để code biết cửa sổ nào cần mở
            };

            // 2. BÍ THUẬT: Gọi Style có chứa hiệu ứng Hover từ file XAML đắp vào đây
            cardFrame.Style = (Style)FindResource("RadarCardStyle");

            // 3. Phần ruột bên trong (Icon, Chữ) giữ nguyên y hệt
            var cardContent = new StackPanel { VerticalAlignment = VerticalAlignment.Center };
            cardFrame.Child = cardContent;

            var iconCircle = new Border
            {
                Width = 60,
                Height = 60,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 15),
                CornerRadius = new CornerRadius(30),
                Background = new SolidColorBrush(Color.FromArgb(50, themeColor.R, themeColor.G, themeColor.B))
            };

            iconCircle.Child = new TextBlock
            {
                Text = iconEmoji,
                FontSize = 26,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            cardContent.Children.Add(iconCircle);

            cardContent.Children.Add(new TextBlock
            {
                Text = title,
                FontSize = 16, // Giảm cỡ chữ xuống 16 để tránh bị tràn/ngắt dòng quá nhiều
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.Black,
                HorizontalAlignment = HorizontalAlignment.Center,
                TextAlignment = TextAlignment.Center,   // căn giữa chữ
                TextWrapping = TextWrapping.Wrap,       // 🔥 QUAN TRỌNG
                Width = 210, // Tăng độ rộng hiển thị chữ
                Margin = new Thickness(10, 0, 10, 0)
            });

            cardContent.Children.Add(new TextBlock
            {
                Text = subtitle,
                FontSize = 10,
                Foreground = Brushes.Gray,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 5, 0, 0)
            });

            return cardFrame;
        }
        // ==========================================
        // SỰ KIỆN BẤM VÀO "Giáo trình " TRÊN SIDEBAR
        // ==========================================
        private void MenuGiaoTrinh_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            // 1. Đổi dòng tiêu đề
            txtMainTitle.Text = "📚 GIÁO TRÌNH";
            
            // 2. Xóa sạch các thẻ cũ trên màn hình
            wrpCards.Children.Clear();

            // 3. Khai báo kèm tên cửa sổ
            var radarModules = new[]
            {
                new { Title = "Giáo trình Word", Sub = "KHỐI GIÁO TRÌNH", Color = Color.FromRgb(76, 175, 80), Emoji = "📚", Window = "GiaoTrinh1" },
                new { Title = "Giáo trình Điện tử", Sub = "KHỐI GIÁO TRÌNH", Color = Color.FromRgb(33, 150, 243), Emoji = "📚", Window = "GiaoTrinh2" },
            };

            // 4. Vòng lặp vẽ các Thẻ (Card) mới tinh lên màn hình
            foreach (var module in radarModules)
            {
                // Truyền module.Window vào làm windowTag
                var card = CreateModernDataCard(module.Title, module.Sub, module.Color, module.Emoji, module.Window);
                
                if (module.Window == "GiaoTrinh1")
                {
                    card.MouseLeftButtonDown += GiaoTrinh1_ShowSubMenu;
                }
                else
                {
                    card.MouseLeftButtonDown += Process_MouseLeftGiaoTrinh;
                }

                wrpCards.Children.Add(card);
            }
        }

        private void GiaoTrinh1_ShowSubMenu(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            txtMainTitle.Text = "📚 GIÁO TRÌNH WORD — CHỌN BÀI";
            wrpCards.Children.Clear();

            // ====== NÚT QUAY LẠI ======
            var backButton = new Border
            {
                Width = 150,
                Height = 42,
                Margin = new Thickness(0, 0, 25, 25),
                CornerRadius = new CornerRadius(10),
                Background = new SolidColorBrush(Color.FromRgb(220, 53, 69)),
                Cursor = System.Windows.Input.Cursors.Hand,
                Effect = new DropShadowEffect
                {
                    BlurRadius = 10,
                    ShadowDepth = 3,
                    Color = Colors.Black,
                    Opacity = 0.2
                },
                Child = new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    Children =
                    {
                        new TextBlock
                        {
                            Text = "⬅",
                            FontSize = 16,
                            Foreground = Brushes.White,
                            VerticalAlignment = VerticalAlignment.Center
                        },
                        new TextBlock
                        {
                            Text = "  Quay lại",
                            FontSize = 14,
                            FontWeight = FontWeights.Bold,
                            Foreground = Brushes.White,
                            VerticalAlignment = VerticalAlignment.Center
                        }
                    }
                }
            };

            // Click quay lại màn hình Giáo Trình
            backButton.MouseLeftButtonDown += (s, args) => MenuGiaoTrinh_Click(null, null);

            var rowBreaker = new Border
            {
                Width = 3000,
                Height = 0,
                Background = Brushes.Transparent
            };

            wrpCards.Children.Add(backButton);
            wrpCards.Children.Add(rowBreaker);

            // ====== CÁC THẺ CON ======
            var subItems = new[]
            {
                new { Title = "Binh khí đài rađa Sóng Cen-ti-mét, tập 1, Đài rađa 36Д6M1-1", Sub = "", Color = Color.FromRgb(76, 175, 80), Emoji = "📄", PdfFile = "GiaoTrinh1.pdf" },
                new { Title = "Binh khí đài rađa 36Д6M1-1, tập 2, Phần kiểm tra, hiệu chỉnh", Sub = "", Color = Color.FromRgb(33, 150, 243), Emoji = "📄", PdfFile = "GiaoTrinh2.pdf" },
            };

            foreach (var item in subItems)
            {
                var card = CreateModernDataCard(item.Title, item.Sub, item.Color, item.Emoji, item.PdfFile);
                var capturedPdf = item.PdfFile;
                var capturedTitle = item.Title;
                card.MouseLeftButtonDown += (s, args) => openGiaoTrinhWindow(capturedTitle, capturedPdf);
                wrpCards.Children.Add(card);
            }
        }
        // ==========================================
        // SỰ KIỆN BẤM VÀO "Bài Giảng " TRÊN SIDEBAR
        // ==========================================
        private void MenuBaiGiang_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            // 1. Đổi dòng tiêu đề
            txtMainTitle.Text = "📂 BÀI GIẢNG";
            
            // 2. Xóa sạch các thẻ cũ trên màn hình
            wrpCards.Children.Clear();

            // 3. Khai báo kèm tên cửa sổ
            var radarModules = new[]
            {
                new { Title = "Bài Giảng Word", Sub = "KHỐI BÀI GIẢNG", Color = Color.FromRgb(76, 175, 80), Emoji = "📂", Window = "BaiGiang1" },
                new { Title = "Bài Giảng Điện tử", Sub = "KHỐI BÀI GIẢNG", Color = Color.FromRgb(33, 150, 243), Emoji = "📂", Window = "BaiGiang2" },
            };

            // 4. Vòng lặp vẽ 5 cái Thẻ (Card) mới tinh lên màn hình
            foreach (var module in radarModules)
            {
                // Truyền module.Window vào làm windowTag
                var card = CreateModernDataCard(module.Title, module.Sub, module.Color, module.Emoji, module.Window);

                if(module.Window == "BaiGiang1")
                {
                    card.MouseLeftButtonDown += BaiGiang1_ShowSubMenu;
                }else
                    card.MouseLeftButtonDown += Process_MouseLeftBaiGiang;

                wrpCards.Children.Add(card);
            }

        }


        private void BaiGiang1_ShowSubMenu(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            txtMainTitle.Text = "📂 BÀI GIẢNG WORD — CHỌN BÀI";
            wrpCards.Children.Clear();

            // ====== NÚT QUAY LẠI ĐẸP, ĐÚNG KÍCH THƯỚC ======
            var backButton = new Border
            {
                Width = 150,
                Height = 42,
                Margin = new Thickness(0, 0, 25, 25),
                CornerRadius = new CornerRadius(10),
                Background = new SolidColorBrush(Color.FromRgb(220, 53, 69)),
                Cursor = System.Windows.Input.Cursors.Hand,
                Effect = new DropShadowEffect
                {
                    BlurRadius = 10,
                    ShadowDepth = 3,
                    Color = Colors.Black,
                    Opacity = 0.2
                },
                Child = new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                    Children =
            {
                new TextBlock
                {
                    Text = "⬅",
                    FontSize = 16,
                    Foreground = Brushes.White,
                    VerticalAlignment = VerticalAlignment.Center
                },
                new TextBlock
                {
                    Text = "  Quay lại",
                    FontSize = 14,
                    FontWeight = FontWeights.Bold,
                    Foreground = Brushes.White,
                    VerticalAlignment = VerticalAlignment.Center
                }
            }
                }
            };

            // Click quay lại màn hình Bài Giảng
            backButton.MouseLeftButtonDown += (s, args) => MenuBaiGiang_Click(null, null);

            // Thêm spacer trong suốt để nút back chiếm 1 dòng riêng (đẩy card xuống dòng kế)
            // Kỹ thuật: thêm 1 Border trong suốt rộng đủ để lấp đầy phần còn lại của hàng
            var rowBreaker = new Border
            {
                // Chiều rộng lớn đủ để xuống dòng, nhưng trong suốt hoàn toàn
                Width = 3000,
                Height = 0,
                Background = Brushes.Transparent
            };

            wrpCards.Children.Add(backButton);
            wrpCards.Children.Add(rowBreaker); // Ép xuống dòng mới

            // ====== CÁC THẺ CON ======
            var subItems = new[]
            {
        new { Title = "Bài 30. Hệ thống phát đài rađa 36Д6M1-1", Sub = "", Color = Color.FromRgb(76, 175, 80),  Emoji = "📄", PdfFile = "BaiGiang1_Bai1.pdf" },
        new { Title = "Bài 31. Kiểm tra, hiệu chỉnh hệ thống phát đài rađa 36Д6M1-1", Sub = "", Color = Color.FromRgb(33, 150, 243), Emoji = "📄", PdfFile = "BaiGiang1_Bai2.pdf" },
    };

            foreach (var item in subItems)
            {
                var card = CreateModernDataCard(item.Title, item.Sub, item.Color, item.Emoji, item.PdfFile);
                var capturedPdf = item.PdfFile;
                var capturedTitle = item.Title;
                card.MouseLeftButtonDown += (s, args) => openBaiGiangWindow(capturedTitle, capturedPdf);
                wrpCards.Children.Add(card);
            }
        }
        // ==========================================
        // SỰ KIỆN BẤM VÀO "DỮ LIỆU MÔ PHỎNG" TRÊN SIDEBAR
        // ==========================================
        private void MenuDuLieuMoPhong_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            // 1. Đổi dòng tiêu đề
            txtMainTitle.Text = "📝 DỮ LIỆU MÔ PHỎNG";
            
            // 2. Xóa sạch các thẻ cũ trên màn hình
            wrpCards.Children.Clear();

            // 3. Khai báo 5 khối dữ liệu mới lấy từ sơ đồ Nam gửi, kèm tên cửa sổ
            var radarModules = new[]
            {
                new { Title = "Tạo tín hiệu phát và ngoại sai", Sub = "KHỐI CHỨC NĂNG", Color = Color.FromRgb(76, 175, 80), Emoji = "📡", Window = "TuTTH" },
                new { Title = "Khuếch đại sơ bộ", Sub = "KHỐI CHỨC NĂNG", Color = Color.FromRgb(33, 150, 243), Emoji = "📻", Window = "TuKDSB" },
                new { Title = "Khuếch đại công suất", Sub = "KHỐI CHỨC NĂNG", Color = Color.FromRgb(244, 67, 54), Emoji = "🔋", Window = "TuKDCS" },
                new { Title = "Tủ điều chế", Sub = "KHỐI CHỨC NĂNG", Color = Color.FromRgb(255, 87, 34), Emoji = "🎛️", Window = "TuDC" },
                new { Title = "Nắn dòng cao áp", Sub = "KHỐI CHỨC NĂNG", Color = Color.FromRgb(233, 30, 99), Emoji = "⚡", Window = "TunanDCA" }
            };

            // 4. Vòng lặp vẽ 5 cái Thẻ (Card) mới tinh lên màn hình
            foreach (var module in radarModules)
            {
                // Truyền module.Window vào làm windowTag
                var card = CreateModernDataCard(module.Title, module.Sub, module.Color, module.Emoji, module.Window);

                // Gắn sự kiện click cho thẻ để mở cửa sổ
                card.MouseLeftButtonDown += Card_MouseLeftButtonDown;

                wrpCards.Children.Add(card);
            }
        }
        // ==========================================
        // SỰ KIỆN BẤM VÀO "Thi TN"TRÊN SIDEBAR
        // ==========================================
        private void MenuTN_Click(object sender, MouseButtonEventArgs e)
        {
            // Đổi dòng tiêu đề
            txtMainTitle.Text = "📝 CÁC CÂU HỎI TRẮC NGHIỆM VỀ HỆ THỐNG";

            // Xóa sạch các thẻ cũ trên màn hình
            wrpCards.Children.Clear();

            // Tạo thẻ Câu hỏi kiểm tra
            var card = CreateModernDataCard(
                "Câu hỏi kiểm tra",
                "Bài thi trắc nghiệm về hệ thống radar",
                Color.FromRgb(255, 193, 7), // Màu vàng
                "📝",
                "ThiTracNghiem"
            );

            // Gắn sự kiện click cho thẻ để mở cửa sổ Thi Trắc Nghiệm
            card.MouseLeftButtonDown += (s, args) =>
            {
                var thiTracNghiemWindow = new ThiTracNghiemWindow
                {
                    Owner = this // Đặt MainWindow làm chủ sở hữu
                };
                thiTracNghiemWindow.ShowDialog(); // Hiện thị cửa sổ Thi Trắc Nghiệm
            };

            // Thêm thẻ vào giao diện
            wrpCards.Children.Add(card);
        }
        // ==========================================
        // SỰ KIỆN BẤM VÀO "Video " TRÊN SIDEBAR
        // ==========================================
        private void MenuVideo_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            // 1. Đổi dòng tiêu đề
            txtMainTitle.Text = "🎬 VIDEO HUẤN LUYỆN";

            // 2. Xóa sạch các thẻ cũ trên màn hình
            wrpCards.Children.Clear();

            // 3. Khai báo danh sách video
            var trainingVideos = new[]
            {
                new { Title = "1. Kiểm tra nắn dòng", Sub = "", Color = Color.FromRgb(244, 67, 54), Emoji = "📹", VideoFile = "Video1.mp4" },
                new { Title = "2. Kiểm tra, hiệu chỉnh công suất", Sub = "", Color = Color.FromRgb(33, 150, 243), Emoji = "📹", VideoFile = "Video2.mp4" },
                new { Title = "3. Kiểm tra khuếch đại công suất", Sub = "", Color = Color.FromRgb(76, 175, 80), Emoji = "📹", VideoFile = "Video3.mp4" },
                new { Title = "4. Kiểm tra điều chế", Sub = "", Color = Color.FromRgb(255, 87, 34), Emoji = "📹", VideoFile = "Video4.mp4" },
                new { Title = "5. Kiểm tra, hiệu chỉnh tủ khuếch đại sơ bộ (365ГY)", Sub = "", Color = Color.FromRgb(233, 30, 99), Emoji = "📹", VideoFile = "Video5.mp4" },
                new { Title = "6. Kiểm tra, hiệu chỉnh tủ tạo tín hiệu phát và ngoại sai 355ГБ01", Sub = "", Color = Color.FromRgb(156, 39, 176), Emoji = "📹", VideoFile = "Video6.mp4" }
            };

            // 4. Tạo các thẻ video
            foreach (var video in trainingVideos)
            {
                var card = CreateVideoCard(video.Title, video.Sub, video.Color, video.Emoji, video.VideoFile);
                card.MouseLeftButtonDown += Process_MouseLeftVideo;
                wrpCards.Children.Add(card);
            }
        }
        // ==========================================
        // SỰ KIỆN BẤM VÀO THẺ DỮ LIỆU TRÊN MÀN HÌNH CHÍNH
        // ==========================================
        private void Card_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            // Lấy Border được click
            Border clickedCard = sender as Border;
            if (clickedCard == null || clickedCard.Tag == null) return;

            string controlName = clickedCard.Tag.ToString();

            // Khai báo một UserControl thay vì Window
            UserControl targetControl = null;
            string windowTitle = "Chi tiết sơ đồ";

            // Tạo UserControl tương ứng dựa trên Tag Nam đã đặt
            switch (controlName)
            {
                case "TuDC":
                    targetControl = new TuDC();
                    windowTitle = "Sơ đồ Tủ điều chế";
                    break;
                case "TunanDCA":
                    targetControl = new TunanDCA();
                    windowTitle = "Sơ đồ Nắn dòng cao áp";
                    break;
                case "TuKDSB":
                    targetControl = new TuKDSB();
                    windowTitle = "Sơ đồ Khuếch đại sơ bộ";
                    break;
                case "TuKDCS":
                    targetControl = new TuKDCS();
                    windowTitle = "Sơ đồ Khuếch đại công suất";
                    break;
                case "TuTTH":
                    targetControl = new TuTTH();
                    windowTitle = "Sơ đồ Tạo tín hiệu thăm dò";
                    break;
            }

            if (targetControl != null)
            {
                // BÍ THUẬT: Tạo một cái Window "vỏ bọc" và nhét UserControl của Nam vào
                Window popupWindow = new Window
                {
                    Title = windowTitle,
                    Content = targetControl, // Nhét bức tranh (UserControl) vào khung (Window)
                    WindowStyle = WindowStyle.None,        // Xóa thanh tiêu đề (mất nút X, thu bé)
                    WindowState = WindowState.Maximized,   // Phóng to tràn toàn bộ màn hình
                    WindowStartupLocation = WindowStartupLocation.CenterOwner,
                    Owner = this,
                    // WindowStyle = WindowStyle.ToolWindow // Bỏ comment dòng này nếu muốn cửa sổ popup trông giống thanh công cụ nhỏ
                };

                popupWindow.Show(); // Hiển thị cửa sổ chứa UserControl lên
            }
        }

        private void Process_MouseLeftGiaoTrinh(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (sender is Border numGiaoTrinh && numGiaoTrinh.Tag is string windowTag)
            {
                switch (windowTag)
                {
                    case "GiaoTrinh2":
                        OpenHtmlFile("Giáo trình Điện tử", "index.html", "GiaoTrinh");
                        break;
                    default:
                        break;
                }
            }
        }

    // Phương thức dùng chung để mở file PDF
    private void OpenPdfFile(string title, string pdfFile, string resourcePath)
    {
        try
        {
            // Tạo đường dẫn tương đối đến file PDF
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string pdfPath = System.IO.Path.Combine(baseDir, resourcePath, pdfFile);

            // Kiểm tra xem file có tồn tại không
            if (!System.IO.File.Exists(pdfPath))
            {
                MessageBox.Show($"Không tìm thấy file {pdfFile} tại {pdfPath}", "Lỗi",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Mở cửa sổ hiển thị PDF
            var viewer = new PdfWindow(pdfPath, title)
            {
                Owner = this,
                Topmost = false
            };

            viewer.Show();

            viewer.Dispatcher.BeginInvoke(new Action(() =>
            {
                viewer.Activate();
                viewer.Focus();
                Keyboard.Focus(viewer);
            }), System.Windows.Threading.DispatcherPriority.Loaded);

            viewer.Activate();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi khi mở file PDF: {ex.Message}", "Lỗi",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    // Phương thức mở giáo trình
    private void openGiaoTrinhWindow(string title, string pdfFile)
    {
        OpenPdfFile(title, pdfFile, "Resources/GiaoTrinh");
    }

    // Phương thức mở bài giảng
    private void openBaiGiangWindow(string title, string pdfFile)
    {
        OpenPdfFile(title, pdfFile, "Resources/BaiGiang");
    }

        private void Process_MouseLeftBaiGiang(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            // Xử lý sự kiện khi click vào "Bài giảng"
            //MessageBox.Show("Bạn đã chọn Bài giảng!");
            if (sender is Border numBaiGiang && numBaiGiang.Tag is string windowTag)
            {
                switch (windowTag)
                {
                    case "BaiGiang1":
                        openBaiGiangWindow("Bài giảng Word", "BaiGiang1.pdf");
                        break;
                    case "BaiGiang2":
                        OpenHtmlFile("Bài giảng Điện tử", "BaiGiang2/index.html");
                        break;
                    default:
                        //MessageBox.Show("Không có bài giảng nào được chọn!", "Thông báo",
                        //    MessageBoxButton.OK, MessageBoxImage.Information);
                        break;
                }
            }
        }


        private void OpenHtmlFile(string title, string htmlRelativePath, string folder = "BaiGiang")
        {
            try
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;

                // Đường dẫn tới file html
                string htmlPath = System.IO.Path.Combine(
                    baseDir,
                    "Resources",
                    folder,
                    htmlRelativePath
                );

                // Kiểm tra file tồn tại
                if (!System.IO.File.Exists(htmlPath))
                {
                    MessageBox.Show($"Không tìm thấy file HTML:\n{htmlPath}",
                        "Lỗi",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                // Mở bằng browser mặc định
                Process.Start(new ProcessStartInfo
                {
                    FileName = htmlPath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi mở HTML: {ex.Message}",
                    "Lỗi",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
        // ==========================================
        // SỰ KIỆN BẤM NÚT THOÁT TRÊN SIDEBAR
        // ==========================================
        private void BtnThoat_Click(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private Border CreateVideoCard(string title, string subtitle, Color themeColor, string iconEmoji, string videoFile)
        {
            // 1. Tạo khung card
            var cardFrame = new Border
            {
                Width = 260, // Tăng chiều rộng cho video card
                Height = 200, // Tăng chiều cao cho video card
                Margin = new Thickness(0, 0, 20, 20),
                Tag = $"{videoFile}|{title}", // Gắn tên file video vào đây để biết video nào cần mở
                CornerRadius = new CornerRadius(15), // Bo góc mềm mại hơn
                Background = Brushes.White,
                Effect = new DropShadowEffect
                {
                    Color = Colors.Gray,
                    Direction = 320,
                    ShadowDepth = 5,
                    Opacity = 0.5,
                    BlurRadius = 10
                }
            };

            // 2. Phần nội dung bên trong card
            var cardContent = new StackPanel
            {
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(10)
            };
            cardFrame.Child = cardContent;

            // 3. Thêm biểu tượng video
            var iconCircle = new Border
            {
                Width = 70,
                Height = 70,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 10),
                CornerRadius = new CornerRadius(35),
                Background = new SolidColorBrush(Color.FromArgb(50, themeColor.R, themeColor.G, themeColor.B))
            };

            iconCircle.Child = new TextBlock
            {
                Text = iconEmoji,
                FontSize = 30,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            cardContent.Children.Add(iconCircle);

            // 4. Thêm tiêu đề video
            cardContent.Children.Add(new TextBlock
            {
                Text = title,
                FontSize = 16,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.Black,
                HorizontalAlignment = HorizontalAlignment.Center,
                TextAlignment = TextAlignment.Center,
                TextWrapping = TextWrapping.Wrap,
                Width = 220
            });

            // 5. Thêm phụ đề video
            cardContent.Children.Add(new TextBlock
            {
                Text = subtitle,
                FontSize = 12,
                Foreground = Brushes.Gray,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 10, 0, 0)
            });

            return cardFrame;
        }

        private void Process_MouseLeftVideo(object sender, MouseButtonEventArgs e)
        {
            if (sender is Border videoCard && videoCard.Tag is string tagValue)
            {
                var parts = tagValue.Split('|');
                string videoFile = parts[0];
                string videoTitle = parts.Length > 1 ? parts[1] : "";
                OpenVideoWindow(videoFile, videoTitle);
            }
        }

        // Phương thức mở cửa sổ phát video
        private void OpenVideoWindow(string videoFile, string videoTitle)
        {
            try
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string videoPath = System.IO.Path.Combine(baseDir, "Resources", "Video", videoFile);

                if (!System.IO.File.Exists(videoPath))
                {
                    MessageBox.Show($"Không tìm thấy file video: {videoPath}", "Lỗi",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var uri = new Uri(videoPath, UriKind.Absolute);
                var videoWindow = new VideoWindow(uri, videoTitle); // truyền title vào đây
                videoWindow.Owner = this;
                videoWindow.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi mở video: {ex.Message}", "Lỗi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}