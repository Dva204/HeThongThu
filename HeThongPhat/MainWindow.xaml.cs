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
        private void Library_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            Library.Columns = e.NewSize.Width >= 1000 ? 5 : e.NewSize.Width >= 630 ? 3 : 2;
        }

        private void Home_Click(object sender, RoutedEventArgs e)
        {
            Details.Visibility = Visibility.Collapsed;
            Home.Visibility = Visibility.Visible;
        }

        private RoutedEventHandler? parentPage;

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            if (parentPage == null)
                Home_Click(sender, e);
            else
                parentPage(sender, e);
        }

        private void ShowDetails(string title, RoutedEventHandler? parent = null)
        {
            Folders.Visibility = Visibility.Collapsed;
            parentPage = parent;
            ParentLink.Content = parent == null ? null : CurrentPage.Text;
            ParentLink.Visibility = parent == null ? Visibility.Collapsed : Visibility.Visible;
            CurrentPage.Text = title;
            Home.Visibility = Visibility.Collapsed;
            Details.Visibility = Visibility.Visible;
            scrollCards.ScrollToTop();
        }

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
                Tag = windowTag // Gắn tên cửa sổ vào đây để code biết cửa sổ nào cần mở
            };

            // 2. BÍ THUẬT: Gọi Style có chứa hiệu ứng Hover từ file XAML đắp vào đây
            cardFrame.Style = (Style)FindResource("RadarCardStyle");

            // 3. Phần ruột bên trong (Icon, Chữ) giữ nguyên y hệt
            var cardContent = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(16) };
            cardFrame.Child = cardContent;

            var iconCircle = new Border
            {
                Width = 76,
                Height = 76,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 0, 0, 15),
                CornerRadius = new CornerRadius(38),
                Background = new SolidColorBrush(Color.FromArgb(50, themeColor.R, themeColor.G, themeColor.B))
            };

            iconCircle.Child = new TextBlock
            {
                Text = iconEmoji,
                FontSize = 32,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center
            };
            cardContent.Children.Add(iconCircle);

            cardContent.Children.Add(new TextBlock
            {
                Text = title,
                FontSize = 18,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.Black,
                HorizontalAlignment = HorizontalAlignment.Center,
                TextAlignment = TextAlignment.Center,   // căn giữa chữ
                TextWrapping = TextWrapping.Wrap,       // 🔥 QUAN TRỌNG
                Margin = new Thickness(0)
            });

            cardContent.Children.Add(new TextBlock
            {
                Text = subtitle,
                FontSize = 13, TextWrapping = TextWrapping.Wrap, TextAlignment = TextAlignment.Center,
                Foreground = Brushes.Gray,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 5, 0, 0)
            });

            return cardFrame;
        }
        private void MenuGiaoTrinh_Click(object sender, RoutedEventArgs e)
        {
            ShowDetails("Giáo trình, tài liệu");
            wrpCards.Children.Clear();
            Folders.Visibility = Visibility.Visible;
        }

        private void EmptyFolder_Click(object sender, RoutedEventArgs e)
        {
            ShowDetails(((Button)sender).Content.ToString()!, MenuGiaoTrinh_Click);
            wrpCards.Children.Clear();
            wrpCards.Children.Add(new TextBlock
            {
                Text = "Thư mục này chưa có tài liệu.",
                FontSize = 18, Foreground = Brushes.White,
                Background = new SolidColorBrush(Color.FromRgb(8, 39, 72)),
                Padding = new Thickness(20)
            });
        }

        private void OpenDigitalTextbook(object sender, RoutedEventArgs e)
            => OpenHtmlFile("Giáo trình điện tử", "index.html", "GiaoTrinh");

        private void OpenDigitalLessons(object sender, RoutedEventArgs e)
            => OpenHtmlFile("Bài giảng điện tử", "BaiGiang2/index.html");

        private void OpenTextbooks(object sender, RoutedEventArgs e)
        {
            ShowDetails("Giáo trình, tài liệu", MenuGiaoTrinh_Click);
            wrpCards.Children.Clear();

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
        private void MenuBaiGiang_Click(object sender, RoutedEventArgs e)
        {
            ShowDetails("Bài giảng");
            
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
            ShowWordLessons(MenuBaiGiang_Click);
        }

        private void OpenWordLessons(object sender, RoutedEventArgs e)
            => ShowWordLessons(MenuGiaoTrinh_Click);

        private void ShowWordLessons(RoutedEventHandler parent)
        {
            ShowDetails("Bài giảng Word", parent);
            wrpCards.Children.Clear();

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
        private void MenuDuLieuMoPhong_Click(object sender, RoutedEventArgs e)
        {
            ShowDetails("Dữ liệu mô phỏng");
            wrpCards.Children.Clear();
            (string File, Func<UserControl> CreateView)[] diagrams =
            {
                ("Sơ đồ chức năng bộ tự động bù khử, chống nhiễu tạp tích cực (354ПУ05).png", () => new Tu354PU05()),
                ("Sơ đồ chức năng chống nhiễu tạp tích cực không cố định,khuếch đại các tín hiệu trung tần và tạo dao động định pha (354ПУ07).png", () => new Tu354PU07()),
                ("Sơ đồ chức năng của khối đo hệ số tạp và tạo tín hiệu kiểm tra (194ПУ15).png", () => new Tu194PU15()),
                ("Sơ đồ chức năng của khối tạo dao động trung tần và xung định pha (354ПУ01).png", () => new Tu354PU01()),
                ("Sơ đồ chức năng khối chống nhiễu tạp tích cực không cố định và khuếch đại các tín hiệu trung tần (354ПУ06).png", () => new Tu354PU06()),
                ("Sơ đồ chức năng tuyến cao tần.png", () => new TuTuyenCaoTan()),
            };

            foreach (var diagram in diagrams)
            {
                string title = System.IO.Path.GetFileNameWithoutExtension(diagram.File).Replace(",k", ", k");
                var card = CreateModernDataCard(title, "", Color.FromRgb(33, 150, 243), "📡", diagram.File);
                card.MouseLeftButtonDown += (_, _) =>
                {
                    var view = diagram.CreateView();
                    view.DataContext = new
                    {
                        DiagramTitle = title,
                        DiagramImage = new BitmapImage(new Uri("pack://application:,,,/HeThongPhat;component/Assets/" + diagram.File))
                    };
                    new Window
                    {
                        Owner = this,
                        Title = title,
                        Content = view,
                        WindowStyle = WindowStyle.None,
                        WindowState = WindowState.Maximized,
                        WindowStartupLocation = WindowStartupLocation.CenterOwner
                    }.Show();
                };
                wrpCards.Children.Add(card);
            }
        }

        // ==========================================
        // SỰ KIỆN BẤM VÀO "Thi TN"TRÊN SIDEBAR
        // ==========================================
        private void MenuTN_Click(object sender, RoutedEventArgs e)
        {
            ShowDetails("Câu hỏi kiểm tra");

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
        private void MenuVideo_Click(object sender, RoutedEventArgs e)
        {
            ShowVideos(null);
        }

        private void OpenVideos(object sender, RoutedEventArgs e)
            => ShowVideos(MenuGiaoTrinh_Click);

        private void ShowVideos(RoutedEventHandler? parent)
        {
            ShowDetails("Video huấn luyện", parent);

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
                var card = CreateModernDataCard(video.Title, video.Sub, video.Color, video.Emoji, $"{video.VideoFile}|{video.Title}");
                card.MouseLeftButtonDown += Process_MouseLeftVideo;
                wrpCards.Children.Add(card);
            }
        }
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
        private void BtnThoat_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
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
