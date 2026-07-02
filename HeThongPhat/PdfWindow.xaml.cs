using System;
using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using PdfiumViewer;

namespace HeThongPhat
{
    public partial class PdfWindow : Window
    {
        private PdfDocument _pdfDocument;
        private int _currentPage = 0;
        private int _totalPages = 0;
        private double _zoomFactor = 6.0; // Tăng lên 300% để lấp đầy màn hình và bù cho lề trắng của PDF

        public PdfWindow(string pdfPath, string title)
        {
            InitializeComponent();

            // Fullscreen chuyên nghiệp
            this.WindowState = WindowState.Maximized;
            this.WindowStyle = WindowStyle.None;
            this.ResizeMode = ResizeMode.NoResize;

            // Hiển thị tên tài liệu lên thanh tiêu đề
            txtDocTitle.Text = "📄  " + title;

            // Nhận bàn phím
            this.PreviewKeyDown += Window_KeyDown;
            this.Loaded += (s, e) =>
            {
                Dispatcher.BeginInvoke(new Action(() =>
                {
                    this.Activate();
                    Keyboard.Focus(this);
                }), System.Windows.Threading.DispatcherPriority.Input);
            };

            this.PreviewMouseWheel += Window_PreviewMouseWheel;

            LoadPdf(pdfPath);
        }

        // ========================
        // TẢI PDF
        // ========================
        private void LoadPdf(string pdfPath)
        {
            try
            {
                _pdfDocument = PdfDocument.Load(pdfPath);
                _totalPages = _pdfDocument.PageCount;
                DisplayPage(_currentPage);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải PDF: {ex.Message}", "Lỗi",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ========================
        // HIỂN THỊ TRANG
        // ========================
        private void DisplayPage(int page)
        {
            // Tăng DPI lên 600 để cực kỳ sắc nét khi phóng to 600%
            var image = _pdfDocument.Render(page, 600, 600, true);

            using var ms = new MemoryStream();
            image.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
            ms.Seek(0, SeekOrigin.Begin);

            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.StreamSource = ms;
            bitmap.EndInit();
            bitmap.Freeze();

            imgPdfPage.Source = bitmap;

            // Đảm bảo ảnh luôn căn giữa trong ScrollViewer
            RefreshZoom();
            imgPdfPage.HorizontalAlignment = HorizontalAlignment.Center;

            // Cập nhật UI
            txtGoToPage.Text = (_currentPage + 1).ToString();
            txtTotalPages.Text = $"/ {_totalPages}";

            btnPrev.IsEnabled = (_currentPage > 0);
            btnNext.IsEnabled = (_currentPage < _totalPages - 1);
        }

        // ========================
        // NÚT TRANG TRƯỚC
        // ========================
        private void BtnPrev_Click(object sender, RoutedEventArgs e)
        {
            if (_currentPage > 0)
            {
                _currentPage--;
                DisplayPage(_currentPage);
            }
        }

        // ========================
        // NÚT TRANG SAU
        // ========================
        private void BtnNext_Click(object sender, RoutedEventArgs e)
        {
            if (_currentPage < _totalPages - 1)
            {
                _currentPage++;
                DisplayPage(_currentPage);
            }
        }

        // ========================
        // ZOOM (THU PHÓNG)
        // ========================
        private void BtnZoomIn_Click(object sender, RoutedEventArgs e)
        {
            ZoomIn();
        }

        private void BtnZoomOut_Click(object sender, RoutedEventArgs e)
        {
            ZoomOut();
        }

        private void ZoomIn()
        {
            _zoomFactor += 0.5;
            RefreshZoom();
        }

        private void ZoomOut()
        {
            if (_zoomFactor > 1.0)
            {
                _zoomFactor -= 0.5;
                RefreshZoom();
            }
        }

        private void RefreshZoom()
        {
            if (imgPdfPage.Source is BitmapSource bitmap)
            {
                // 6.25 vì render ở 600 DPI (600/96 ≈ 6.25)
                imgPdfPage.Width = bitmap.PixelWidth * (_zoomFactor / 6.25);
            }
        }

        private void Window_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            if (Keyboard.Modifiers == ModifierKeys.Control)
            {
                if (e.Delta > 0) ZoomIn();
                else ZoomOut();
                e.Handled = true;
            }
        }

        // ========================
        // NHẢY ĐẾN TRANG BẤT KỲ
        // ========================

        private void BtnGoToPage_Click(object sender, RoutedEventArgs e)
        {
            JumpToPage();
        }

        private void JumpToPage()
        {
            if (int.TryParse(txtGoToPage.Text, out int pageNum))
            {
                // Clamp trong khoảng hợp lệ
                pageNum = Math.Max(1, Math.Min(pageNum, _totalPages));
                _currentPage = pageNum - 1;
                DisplayPage(_currentPage);
            }
            else
            {
                // Nếu nhập sai thì reset lại số trang hiện tại
                txtGoToPage.Text = (_currentPage + 1).ToString();
            }

            // Trả focus về cửa sổ để phím tắt tiếp tục hoạt động
            Keyboard.Focus(this);
        }

        // ========================
        // CHỈ CHO NHẬP SỐ VÀO Ô TRANG
        // ========================
        private void TxtGoToPage_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            // Chỉ cho phép ký tự số
            e.Handled = !int.TryParse(e.Text, out _);
        }

        // ========================
        // NHẤN ENTER TRONG Ô TRANG → NHẢY
        // ========================
        private void TxtGoToPage_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                JumpToPage();
                e.Handled = true;
            }
        }

        // ========================
        // KÉO THANH TIÊU ĐỀ
        // ========================
        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            this.DragMove();
        }

        // ========================
        // PHÍM TẮT
        // ========================
        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            // Nếu đang gõ vào ô nhập trang thì không xử lý phím mũi tên
            if (txtGoToPage.IsFocused) return;

            switch (e.Key)
            {
                case Key.Left:
                case Key.PageUp:
                    if (_currentPage > 0)
                    {
                        _currentPage--;
                        DisplayPage(_currentPage);
                    }
                    e.Handled = true;
                    break;

                case Key.Right:
                case Key.PageDown:
                    if (_currentPage < _totalPages - 1)
                    {
                        _currentPage++;
                        DisplayPage(_currentPage);
                    }
                    e.Handled = true;
                    break;

                case Key.Escape:
                    this.Close();
                    e.Handled = true;
                    break;

                case Key.OemPlus:
                case Key.Add:
                    if (Keyboard.Modifiers == ModifierKeys.Control)
                    {
                        ZoomIn();
                        e.Handled = true;
                    }
                    break;

                case Key.OemMinus:
                case Key.Subtract:
                    if (Keyboard.Modifiers == ModifierKeys.Control)
                    {
                        ZoomOut();
                        e.Handled = true;
                    }
                    break;
            }
        }

        // ========================
        // ĐÓNG CỬA SỔ
        // ========================
        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            _pdfDocument?.Dispose();
        }
    }
}