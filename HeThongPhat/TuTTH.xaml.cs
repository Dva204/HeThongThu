using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

namespace HeThongPhat
{
    public partial class TuTTH : UserControl
    {
        public event EventHandler EndButtonClicked;
        private Storyboard _sb;
        private bool _isPaused;

        public TuTTH()
        {
            InitializeComponent();
            ResetAll();
        }

        private void SetStatus(string text, Color color)
        {
            txtTrangThai.Text = text;
            txtTrangThai.Foreground = new SolidColorBrush(color);
            glowTrangThai.Color = color;
        }

        private void ResetAll()
        {
            UIElement[] pulses =
            {
                nhipTim_DongBo,
                nhipTim_DaoDongCoSo,
                nhipTim_PhanKenh1, nhipTim_PhanKenh2, nhipTim_PhanKenh3, nhipTim_PhanKenh4,
                nhipTim_TongHopRaKhoKuechDai, nhipTim_TongHopRaNgoaiSai
            };
            UIElement[] lights =
            {
                light_KhoiTao_DaoDong, light_Khoi_BienDoi354,
                light_Kenh1, light_Kenh2, light_Kenh3, light_Kenh4,
                light_BoCong_IZBB07
            };
            UIElement[] texts =
            {
                txt_KhoiTao_DaoDong, txt_Khoi_BienDoi354,
                txt_Kenh1, txt_Kenh2, txt_Kenh3, txt_Kenh4,
                txt_BoCong_IZBB07
            };

            foreach (var e in pulses) e.Opacity = 0;
            foreach (var e in lights) e.Opacity = 0;
            foreach (var e in texts)  e.Opacity = 0;

            SetStatus("READY", Color.FromRgb(0, 191, 255));
        }

        private void AddPulseAnimation(
            Storyboard sb,
            Path       pulse,
            Path       linePath,
            double     startTime,
            double     duration)
        {
            var route = PathGeometry.CreateFromGeometry(linePath.Data);

            if (!(pulse.RenderTransform is MatrixTransform))
                pulse.RenderTransform = new MatrixTransform();

            // Fade in
            var fadeIn = new DoubleAnimation(0, 1, TimeSpan.FromSeconds(0.25))
            {
                BeginTime      = TimeSpan.FromSeconds(startTime),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn }
            };
            Storyboard.SetTarget(fadeIn, pulse);
            Storyboard.SetTargetProperty(fadeIn, new PropertyPath("Opacity"));
            sb.Children.Add(fadeIn);

            // Move along path
            var matrixAnim = new MatrixAnimationUsingPath
            {
                PathGeometry          = route,
                Duration              = TimeSpan.FromSeconds(duration),
                BeginTime             = TimeSpan.FromSeconds(startTime),
                DoesRotateWithTangent = true,
                AccelerationRatio     = 0.2,
                DecelerationRatio     = 0.3
            };
            Storyboard.SetTarget(matrixAnim, pulse);
            Storyboard.SetTargetProperty(matrixAnim, new PropertyPath("RenderTransform.Matrix"));
            sb.Children.Add(matrixAnim);

            // Fade out
            var fadeOut = new DoubleAnimation(1, 0, TimeSpan.FromSeconds(0.35))
            {
                BeginTime      = TimeSpan.FromSeconds(startTime + duration - 0.35),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };
            Storyboard.SetTarget(fadeOut, pulse);
            Storyboard.SetTargetProperty(fadeOut, new PropertyPath("Opacity"));
            sb.Children.Add(fadeOut);
        }

        private void AddLightAnimation(
            Storyboard sb,
            double     startTime,
            UIElement  lightLayer,
            UIElement  textLayer,
            double     lightTargetOpacity = 0.7,
            double     fadeDuration       = 0.4)
        {
            var easing = new QuarticEase { EasingMode = EasingMode.EaseOut };

            var bgAnim = new DoubleAnimation(0, lightTargetOpacity, TimeSpan.FromSeconds(fadeDuration))
            {
                BeginTime      = TimeSpan.FromSeconds(startTime),
                EasingFunction = easing
            };
            Storyboard.SetTarget(bgAnim, lightLayer);
            Storyboard.SetTargetProperty(bgAnim, new PropertyPath("Opacity"));
            sb.Children.Add(bgAnim);

            var txtAnim = new DoubleAnimation(0, 1.0, TimeSpan.FromSeconds(fadeDuration - 0.05))
            {
                BeginTime      = TimeSpan.FromSeconds(startTime + 0.1),
                EasingFunction = new SineEase { EasingMode = EasingMode.EaseOut }
            };
            Storyboard.SetTarget(txtAnim, textLayer);
            Storyboard.SetTargetProperty(txtAnim, new PropertyPath("Opacity"));
            sb.Children.Add(txtAnim);
        }

        private void btnStart_Click(object sender, RoutedEventArgs e)
        {
            // Resume if paused
            if (_sb != null && _isPaused)
            {
                _sb.Resume(this);
                _isPaused = false;
                SetStatus("ĐANG PHÁT", Color.FromRgb(40, 167, 69));
                return;
            }

            // Already running → ignore
            if (_sb != null && !_isPaused) return;

            ResetAll();
            _sb       = new Storyboard();
            _isPaused = false;

            // ════════════════════════════════════════════════════════════════
            // PHASE 1 (0 – 3s)
            //   Nguồn tạo dao động cơ sở kích hoạt:
            //     • ИЗГБ28 → ИЗГБ01  (đường đồng bộ - màu đỏ đứt nét)   : 0.0 → 2.5s
            //     • ИЗГУ01 → Bộ biến đổi 354ГБ01 (dao động cơ sở)        : 0.0 → 2.5s
            //   Đèn sáng SAU KHI pulse đến đích:
            //     • ИЗГБ01  sáng lúc 2.5s  (pulse DongBo kết thúc)
            //     • 354ГБ01 sáng lúc 2.5s  (pulse DaoDongCoSo kết thúc)
            // ════════════════════════════════════════════════════════════════
            const double phase1PulseStart = 0.0;
            const double phase1PulseDuration = 2.5;
            double phase1PulseEnd = phase1PulseStart + phase1PulseDuration; // 2.5s

            AddPulseAnimation(_sb, nhipTim_DongBo, day_DongBo, phase1PulseStart + phase1PulseDuration, phase1PulseDuration);
            AddPulseAnimation(_sb, nhipTim_DaoDongCoSo, day_DaoDongCoSo, phase1PulseStart, phase1PulseDuration);

            // Đèn bật SAU KHI pulse chạy xong đến đích
            AddLightAnimation(_sb, phase1PulseEnd, light_KhoiTao_DaoDong, txt_KhoiTao_DaoDong);
            AddLightAnimation(_sb, phase1PulseEnd + 2, light_Khoi_BienDoi354, txt_Khoi_BienDoi354);
            // ════════════════════════════════════════════════════════════════
            // PHASE 2 (3 – 7s)
            //   Tín hiệu đi vào 4 phân kênh song song.
            // ════════════════════════════════════════════════════════════════
            
            // LƯU Ý: Thời điểm khối sáng được tính tuyệt đối chính xác dựa trên Động năng tuyến tính:
            // Phương trình s = v*t có tính tỉ số gia tốc AccelerationRatio = 0.2 trong hàm AddPulse...

            double phase2Start = phase1PulseEnd + 2; // Thời điểm pulse bắt đầu đi vào phân kênh 1

            // Kênh 1 (trên cùng) – độ giãn thời gian rơi vào 0.71s
            AddPulseAnimation(_sb, nhipTim_PhanKenh1, day_PhanKenh1, phase2Start, 3.5);
            AddLightAnimation(_sb, phase2Start + 0.71, light_Kenh1, txt_Kenh1);
            // Kênh 2 – khoảng cách dời 167px - độ trễ 0.81s
            AddPulseAnimation(_sb, nhipTim_PhanKenh2, day_PhanKenh2, phase2Start + 0.3, 3.5);
            AddLightAnimation(_sb, phase2Start + 0.3 + 0.81, light_Kenh2, txt_Kenh2);

            // Kênh 3 – khoảng cách 326px - độ trễ 1.05s
            AddPulseAnimation(_sb, nhipTim_PhanKenh3, day_PhanKenh3, phase2Start + 0.6, 3.5);
            AddLightAnimation(_sb, phase2Start + 0.6 + 1.05, light_Kenh3, txt_Kenh3);
            // Kênh 4 (dưới cùng) – khoảng cách xa nhất 487px - độ trễ 1.19s
            AddPulseAnimation(_sb, nhipTim_PhanKenh4, day_PhanKenh4, phase2Start + 0.9, 3.5);
            AddLightAnimation(_sb, phase2Start + 0.9 + 1.19, light_Kenh4, txt_Kenh4);

            // ════════════════════════════════════════════════════════════════
            // PHASE 3 (7 – 9.5s)
            //   Bộ cộng tần số... sáng lên ĐÚNG LÚC Kênh 1 chạm đầu nối (3.0s + 3.5s hành trình = 6.5s)
            // ════════════════════════════════════════════════════════════════
            AddLightAnimation(_sb, 8, light_BoCong_IZBB07, txt_BoCong_IZBB07,
                lightTargetOpacity: 0.85, fadeDuration: 0.6);

            // ════════════════════════════════════════════════════════════════
            // PHASE 4 (9.5 – 14s)
            //   Tín hiệu xuất ra 2 hướng (màu hồng - tím):
            //     • Đến bộ khuếch đại sơ bộ (TУ 365ГУ01) – phía trên/phải
            //     • Đến bộ chia tín hiệu dao động ngoại sai hệ thống thu – phía dưới
            // ════════════════════════════════════════════════════════════════
            AddPulseAnimation(_sb, nhipTim_TongHopRaKhoKuechDai, day_TongHopRaKhoKuechDai, 9.5, 4.0);
            //AddPulseAnimation(_sb, nhipTim_TongHopRaNgoaiSai,    day_TongHopRaNgoaiSai,    9.5, 4.0);

            _sb.Completed += OnStoryboardCompleted;

            SetStatus("ĐANG PHÁT", Color.FromRgb(40, 167, 69));
            _sb.Begin(this, true);
        }

        private void OnStoryboardCompleted(object sender, EventArgs e)
        {
            SetStatus("HOÀN THÀNH", Color.FromRgb(0, 191, 255));
            _sb = null;
            EndButtonClicked?.Invoke(this, EventArgs.Empty);
        }

        private void btnPause_Click(object sender, RoutedEventArgs e)
        {
            if (_sb == null) return;

            if (!_isPaused)
            {
                _sb.Pause(this);
                _isPaused = true;
                SetStatus("TẠM DỪNG", Color.FromRgb(253, 126, 20));
            }
            else
            {
                _sb.Resume(this);
                _isPaused = false;
                SetStatus("ĐANG PHÁT", Color.FromRgb(40, 167, 69));
            }
        }

        private void btnStop_Click(object sender, RoutedEventArgs e)
        {
            if (_sb != null)
            {
                _sb.Completed -= OnStoryboardCompleted;
                _sb.Stop(this);
                _sb = null;
            }

            _isPaused = false;
            ResetAll();

            Window.GetWindow(this)?.Close();
        }
    }
}