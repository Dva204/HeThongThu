using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;

namespace HeThongPhat
{
    public partial class VideoWindow : Window
    {
        // ========================
        // BIẾN TRẠNG THÁI
        // ========================
        private bool _isPlaying = false;
        private bool _isDraggingSlider = false;
        private DispatcherTimer _timer;

        public VideoWindow(Uri videoUri, string videoTitle = "")
        {
            InitializeComponent();

            this.WindowState = WindowState.Maximized;
            this.WindowStyle = WindowStyle.None;

            // Gắn nguồn video
            mediaElement.Source = videoUri;

            // Hiển thị tên video lên thanh tiêu đề
            if (!string.IsNullOrEmpty(videoTitle))
                txtVideoTitle.Text = "🎬  " + videoTitle;

            // Khởi tạo Timer cập nhật thanh tiến độ mỗi 500ms
            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromMilliseconds(500);
            _timer.Tick += Timer_Tick;

            // Bắt phím ESC để đóng cửa sổ
            this.KeyDown += Window_KeyDown;

            // Tự phát khi mở
            mediaElement.Play();
            _isPlaying = true;
            txtPlayIcon.Text = "⏸";
            _timer.Start();
        }

        // ========================
        // SỰ KIỆN MEDIA
        // ========================

        private void MediaElement_MediaOpened(object sender, RoutedEventArgs e)
        {
            if (mediaElement.NaturalDuration.HasTimeSpan)
            {
                var total = mediaElement.NaturalDuration.TimeSpan;
                progressSlider.Maximum = total.TotalSeconds;
                txtTotalTime.Text = FormatTime(total);
            }
        }

        private void MediaElement_MediaEnded(object sender, RoutedEventArgs e)
        {
            // Video kết thúc → reset về đầu
            mediaElement.Stop();
            mediaElement.Position = TimeSpan.Zero;
            _isPlaying = false;
            txtPlayIcon.Text = "▶";
            progressSlider.Value = 0;
            txtCurrentTime.Text = "00:00";
            _timer.Stop();
        }

        // ========================
        // TIMER CẬP NHẬT TIẾN ĐỘ
        // ========================
        private void Timer_Tick(object sender, EventArgs e)
        {
            if (!_isDraggingSlider && mediaElement.NaturalDuration.HasTimeSpan)
            {
                progressSlider.Value = mediaElement.Position.TotalSeconds;
                txtCurrentTime.Text = FormatTime(mediaElement.Position);
            }
        }

        // ========================
        // NÚT PHÁT / TẠM DỪNG
        // ========================
        public void PlayPauseButton_Click(object sender, RoutedEventArgs e)
        {
            TogglePlayPause();
        }

        private void TogglePlayPause()
        {
            if (_isPlaying)
            {
                mediaElement.Pause();
                _isPlaying = false;
                txtPlayIcon.Text = "▶";
                _timer.Stop();
            }
            else
            {
                mediaElement.Play();
                _isPlaying = true;
                txtPlayIcon.Text = "⏸";
                _timer.Start();
            }
        }

        // ========================
        // NÚT DỪNG HOÀN TOÀN
        // ========================
        public void StopButton_Click(object sender, RoutedEventArgs e)
        {
            mediaElement.Stop();
            mediaElement.Position = TimeSpan.Zero;
            _isPlaying = false;
            txtPlayIcon.Text = "▶";
            progressSlider.Value = 0;
            txtCurrentTime.Text = "00:00";
            _timer.Stop();
        }

        // ========================
        // NÚT TIẾN 10s
        // ========================
        public void ForwardButton_Click(object sender, RoutedEventArgs e)
        {
            Skip(10);
        }

        // ========================
        // NÚT LÙI 10s
        // ========================
        public void BackwardButton_Click(object sender, RoutedEventArgs e)
        {
            Skip(-10);
        }

        private void Skip(double seconds)
        {
            if (!mediaElement.NaturalDuration.HasTimeSpan) return;

            var total = mediaElement.NaturalDuration.TimeSpan;
            var newPos = mediaElement.Position + TimeSpan.FromSeconds(seconds);

            // Clamp trong khoảng [0, total]
            if (newPos < TimeSpan.Zero) newPos = TimeSpan.Zero;
            if (newPos > total) newPos = total;

            mediaElement.Position = newPos;
            progressSlider.Value = newPos.TotalSeconds;
            txtCurrentTime.Text = FormatTime(newPos);
        }

        // ========================
        // THANH TIẾN ĐỘ - TUA
        // ========================
        private void ProgressSlider_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            _isDraggingSlider = true;
        }

        private void ProgressSlider_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            _isDraggingSlider = false;
            // Seek đến vị trí mới
            mediaElement.Position = TimeSpan.FromSeconds(progressSlider.Value);
            txtCurrentTime.Text = FormatTime(mediaElement.Position);

            // Nếu đang phát thì tiếp tục
            if (_isPlaying)
            {
                mediaElement.Play();
            }
        }

        private void ProgressSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            // Chỉ cập nhật label khi đang kéo tay (không để timer và drag xung đột)
            if (_isDraggingSlider)
            {
                txtCurrentTime.Text = FormatTime(TimeSpan.FromSeconds(progressSlider.Value));
            }
        }

        // ========================
        // CLICK VÀO VIDEO → TOGGLE PHÁT/DỪNG
        // ========================
        private void MediaElement_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            TogglePlayPause();
        }

        // ========================
        // PHÍM TẮT
        // ========================
        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.Space:
                    TogglePlayPause();
                    e.Handled = true;
                    break;
                case Key.Right:
                    Skip(10);
                    e.Handled = true;
                    break;
                case Key.Left:
                    Skip(-10);
                    e.Handled = true;
                    break;
                case Key.Escape:
                    CloseWindow();
                    e.Handled = true;
                    break;
            }
        }

        // ========================
        // THANH TIÊU ĐỀ TUỲ CHỈNH - KÉO DI CHUYỂN CỬA SỔ
        // ========================
        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2)
            {
                // Double-click tiêu đề → tối đa hoá / khôi phục
                this.WindowState = this.WindowState == WindowState.Maximized
                    ? WindowState.Normal
                    : WindowState.Maximized;
            }
            else
            {
                this.DragMove();
            }
        }

        // ========================
        // ĐÓNG CỬA SỔ
        // ========================
        public void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            CloseWindow();
        }

        private void CloseWindow()
        {
            _timer.Stop();
            mediaElement.Stop();
            this.Close();
        }

        // ========================
        // HELPER: FORMAT THỜI GIAN
        // ========================
        private string FormatTime(TimeSpan ts)
        {
            if (ts.TotalHours >= 1)
                return ts.ToString(@"hh\:mm\:ss");
            return ts.ToString(@"mm\:ss");
        }
    }
}