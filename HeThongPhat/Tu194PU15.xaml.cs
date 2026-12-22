using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

namespace HeThongPhat
{
    public partial class Tu194PU15 : UserControl
    {
        public event EventHandler EndButtonClicked;
        private Storyboard _sb;
        private bool _isPaused;
        private MediaPlayer _audioPlayer = new MediaPlayer();

        // ═══════════════════════════════════════════════════════
        //  CONSTRUCTOR
        // ═══════════════════════════════════════════════════════
        public Tu194PU15()
        {
            InitializeComponent();
            ResetAll();
            InitializeAudio();
        }

        private void InitializeAudio()
        {
            try
            {
                string audioPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources/mp3/TuKDCS.MP3");
                if (System.IO.File.Exists(audioPath))
                {
                    _audioPlayer.Open(new Uri(audioPath));
                }
            }
            catch { }
        }

        // ═══════════════════════════════════════════════════════
        //  HELPER: đặt màu + text trạng thái
        // ═══════════════════════════════════════════════════════
        private void SetStatus(string text, Color color)
        {
            txtTrangThai.Text       = text;
            txtTrangThai.Foreground = new SolidColorBrush(color);
            glowTrangThai.Color     = color;
        }

        // ═══════════════════════════════════════════════════════
        //  HELPER: ẩn tất cả layer về 0
        // ═══════════════════════════════════════════════════════
        private void ResetAll()
        {
            UIElement[] pulses =
            {
                nhipTimMau1, nhipTimMau2, nhipTimMau3,
                nhipTimMau4, nhipTimMau5, nhipTimMau6
            };
            UIElement[] lights =
            {
                light_diot,     light_194bb50, light_denKlistron,
                light_194bb05,  light_194bb08, light_194bb72,
                light_194tb02m, light_hop,     light_194tb02
            };
            UIElement[] texts =
            {
                txt_diot,     txt_194bb50, txt_denKlistron,
                txt_194bb05,  txt_194bb08, txt_194bb72,
                txt_194tb02m, txt_hop,     txt_194tb02
            };

            foreach (var e in pulses) e.Opacity = 0;
            foreach (var e in lights) e.Opacity = 0;
            foreach (var e in texts)  e.Opacity = 0;

            SetStatus("READY", Color.FromRgb(0, 191, 255));
        }

        // ═══════════════════════════════════════════════════════
        //  HELPER: animation nhịp tim chạy theo đường dẫn
        // ═══════════════════════════════════════════════════════
        private void AddPulseAnimation(
            Storyboard sb,
            Path       pulse,
            Path       linePath,
            double     startTime,
            double     duration)
        {
            var route = PathGeometry.CreateFromGeometry(linePath.Data);

            // Fade-in mượt bằng CubicEase
            var fadeIn = new DoubleAnimation(0, 1, TimeSpan.FromSeconds(0.25))
            {
                BeginTime      = TimeSpan.FromSeconds(startTime),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn }
            };
            Storyboard.SetTarget(fadeIn, pulse);
            Storyboard.SetTargetProperty(fadeIn, new PropertyPath("Opacity"));
            sb.Children.Add(fadeIn);

            // Chuyển động X với AccelerationRatio/DecelerationRatio
            var animX = new DoubleAnimationUsingPath
            {
                PathGeometry      = route,
                Source            = PathAnimationSource.X,
                Duration          = TimeSpan.FromSeconds(duration),
                BeginTime         = TimeSpan.FromSeconds(startTime),
                AccelerationRatio = 0.2,
                DecelerationRatio = 0.3
            };
            Storyboard.SetTarget(animX, pulse);
            Storyboard.SetTargetProperty(animX, new PropertyPath(Canvas.LeftProperty));
            sb.Children.Add(animX);

            // Chuyển động Y
            var animY = new DoubleAnimationUsingPath
            {
                PathGeometry      = route,
                Source            = PathAnimationSource.Y,
                Duration          = TimeSpan.FromSeconds(duration),
                BeginTime         = TimeSpan.FromSeconds(startTime),
                AccelerationRatio = 0.2,
                DecelerationRatio = 0.3
            };
            Storyboard.SetTarget(animY, pulse);
            Storyboard.SetTargetProperty(animY, new PropertyPath(Canvas.TopProperty));
            sb.Children.Add(animY);

            // Fade-out mượt bằng CubicEase
            var fadeOut = new DoubleAnimation(1, 0, TimeSpan.FromSeconds(0.35))
            {
                BeginTime      = TimeSpan.FromSeconds(startTime + duration - 0.35),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };
            Storyboard.SetTarget(fadeOut, pulse);
            Storyboard.SetTargetProperty(fadeOut, new PropertyPath("Opacity"));
            sb.Children.Add(fadeOut);
        }

        // ═══════════════════════════════════════════════════════
        //  HELPER: bật sáng component
        // ═══════════════════════════════════════════════════════
        private void AddLightAnimation(
            Storyboard sb,
            double     startTime,
            UIElement  lightLayer,
            UIElement  textLayer)
        {
            // QuarticEase EaseOut: bật nhanh như đèn huỳnh quang rồi settle
            var easing = new QuarticEase { EasingMode = EasingMode.EaseOut };

            var bgAnim = new DoubleAnimation(0, 0.7, TimeSpan.FromSeconds(0.4))
            {
                BeginTime      = TimeSpan.FromSeconds(startTime),
                EasingFunction = easing
            };
            Storyboard.SetTarget(bgAnim, lightLayer);
            Storyboard.SetTargetProperty(bgAnim, new PropertyPath("Opacity"));
            sb.Children.Add(bgAnim);

            // Text xuất hiện sau light 0.1s với SineEase
            var txtAnim = new DoubleAnimation(0, 1.0, TimeSpan.FromSeconds(0.35))
            {
                BeginTime      = TimeSpan.FromSeconds(startTime + 0.1),
                EasingFunction = new SineEase { EasingMode = EasingMode.EaseOut }
            };
            Storyboard.SetTarget(txtAnim, textLayer);
            Storyboard.SetTargetProperty(txtAnim, new PropertyPath("Opacity"));
            sb.Children.Add(txtAnim);
        }

        // ═══════════════════════════════════════════════════════
        //  BUTTON: START
        // ═══════════════════════════════════════════════════════
        private void btnStart_Click(object sender, RoutedEventArgs e)
        {
            // Resume nếu đang paused
            if (_sb != null && _isPaused)
            {
                _sb.Resume(this);
                _audioPlayer.Play();
                _isPaused = false;
                SetStatus("ĐANG PHÁT", Color.FromRgb(40, 167, 69));
                return;
            }
            if (_sb != null && !_isPaused) return;

            // Reset rồi khởi tạo storyboard mới
            ResetAll();
            _audioPlayer.Stop();
            _audioPlayer.Play();
            _sb       = new Storyboard();
            _isPaused = false;

            // ── GIAI ĐOẠN 1: 0.0s → 50.0s ────────────────────
            AddPulseAnimation(_sb, nhipTimMau2, day1, 0,    50.0);
            AddPulseAnimation(_sb, nhipTimMau1, day2, 0,    50.0);

            AddLightAnimation(_sb, 21.7,  light_diot,        txt_diot);
            AddLightAnimation(_sb, 31.7,  light_194bb50,     txt_194bb50);
            AddLightAnimation(_sb, 50.0,  light_denKlistron, txt_denKlistron);

            // ── GIAI ĐOẠN DỪNG HÌNH: 50.0s → 84.0s (1p24s) ───
            // Hệ thống giữ nguyên trạng thái, không kích hoạt animation mới.

            // ── GIAI ĐOẠN 2: 84.0s → 101.0s (1p41s) ──────────
            AddPulseAnimation(_sb, nhipTimMau3, day3, 84.0, 17.0);

            AddLightAnimation(_sb, 89.7, light_194bb05, txt_194bb05);
            AddLightAnimation(_sb, 101.0, light_194bb08, txt_194bb08);

            // ── GIAI ĐOẠN CUỐI: 101.0s → 125.0s (2p5s) ───────
            AddPulseAnimation(_sb, nhipTimMau4, day4, 101.0, 24.0);
            AddPulseAnimation(_sb, nhipTimMau5, day5, 101.0,  24.0);
            AddPulseAnimation(_sb, nhipTimMau6, day6, 101.0, 24.0);

            AddLightAnimation(_sb, 122.0, light_194bb72,  txt_194bb72);
            AddLightAnimation(_sb, 108.5, light_194tb02m, txt_194tb02m);
            AddLightAnimation(_sb, 122.3, light_hop,      txt_hop);
            AddLightAnimation(_sb, 125.0, light_194tb02,  txt_194tb02);

            // Thêm hiệu ứng chờ ảo 55 giây để chạy hết nhạc mp3 trước khi kết thúc
            var delayEnd = new DoubleAnimation(0, 0, TimeSpan.FromSeconds(0.1)) 
            { 
                BeginTime = TimeSpan.FromSeconds(125.0 + 55.0) 
            };
            Storyboard.SetTarget(delayEnd, nhipTimMau6);
            Storyboard.SetTargetProperty(delayEnd, new PropertyPath("Opacity"));
            _sb.Children.Add(delayEnd);

            // Tự động xử lý khi animation kết thúc
            _sb.Completed += OnStoryboardCompleted;

            SetStatus("ĐANG PHÁT", Color.FromRgb(40, 167, 69));
            _sb.Begin(this, true);
        }

        // ═══════════════════════════════════════════════════════
        //  EVENT: animation kết thúc tự nhiên
        // ═══════════════════════════════════════════════════════
        private void OnStoryboardCompleted(object sender, EventArgs e)
        {
            SetStatus("HOÀN THÀNH", Color.FromRgb(0, 191, 255));
            _sb = null;
            _audioPlayer.Stop();
            EndButtonClicked?.Invoke(this, EventArgs.Empty);
        }

        // ═══════════════════════════════════════════════════════
        //  BUTTON: PAUSE / RESUME
        // ═══════════════════════════════════════════════════════
        private void btnPause_Click(object sender, RoutedEventArgs e)
        {
            if (_sb == null) return;

            if (!_isPaused)
            {
                _sb.Pause(this);
                _audioPlayer.Pause();
                _isPaused = true;
                SetStatus("TẠM DỪNG", Color.FromRgb(253, 126, 20));
            }
            else
            {
                _sb.Resume(this);
                _audioPlayer.Play();
                _isPaused = false;
                SetStatus("ĐANG PHÁT", Color.FromRgb(40, 167, 69));
            }
        }

        // ═══════════════════════════════════════════════════════
        //  BUTTON: STOP
        // ═══════════════════════════════════════════════════════
        private void btnStop_Click(object sender, RoutedEventArgs e)
        {
            if (_sb != null)
            {
                _sb.Completed -= OnStoryboardCompleted; // tránh fire event khi stop thủ công
                _sb.Stop(this);
                _sb = null;
            }
            _audioPlayer.Stop();
            _isPaused = false;
            ResetAll();

            Window.GetWindow(this)?.Close();
        }
    }
}