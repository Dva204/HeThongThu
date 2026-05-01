using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

namespace HeThongPhat
{
    public partial class TunanDCA : UserControl
    {
        public event EventHandler EndButtonClicked;
        private Storyboard _sb;
        private bool _isPaused;

        public TunanDCA()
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
            UIElement[] pulses = { pulse_AC, pulse_DC, pulse_HV, pulse_Control };
            UIElement[] lights = { 
                light_Tu_365BP02, light_Bo_Dieu_Chinh_Tu, light_Bo_Nan_Phu, 
                light_Bo_Nan_Chinh, light_Bo_Cam_Bien_Chap_Mach, light_Bo_Loc, 
                light_Bo_Cam_Bien_Dong, light_Thiet_Bi_Phong_Dien, light_Bo_Chia_Dien_Ap, light_Tu_195GM03U, light_SUZnK
            };

            foreach (var p in pulses) p.Opacity = 0;
            foreach (var l in lights) l.Opacity = 0;

            SetStatus("READY", Color.FromRgb(0, 191, 255));
        }

        private void AddPulseAnimation(Storyboard sb, Path pulse, Path track, double startTime, double duration, bool repeat = false)
        {
            if (track == null || pulse == null) return;
            var route = PathGeometry.CreateFromGeometry(track.Data);
            
            var fadeIn = new DoubleAnimation(0, 1, TimeSpan.FromSeconds(0.1)) { BeginTime = TimeSpan.FromSeconds(startTime) };
            Storyboard.SetTarget(fadeIn, pulse);
            Storyboard.SetTargetProperty(fadeIn, new PropertyPath("Opacity"));
            sb.Children.Add(fadeIn);

            var animX = new DoubleAnimationUsingPath { PathGeometry = route, Source = PathAnimationSource.X, Duration = TimeSpan.FromSeconds(duration), BeginTime = TimeSpan.FromSeconds(startTime) };
            if (repeat) animX.RepeatBehavior = RepeatBehavior.Forever;
            Storyboard.SetTarget(animX, pulse);
            Storyboard.SetTargetProperty(animX, new PropertyPath(Canvas.LeftProperty));
            sb.Children.Add(animX);

            var animY = new DoubleAnimationUsingPath { PathGeometry = route, Source = PathAnimationSource.Y, Duration = TimeSpan.FromSeconds(duration), BeginTime = TimeSpan.FromSeconds(startTime) };
            if (repeat) animY.RepeatBehavior = RepeatBehavior.Forever;
            Storyboard.SetTarget(animY, pulse);
            Storyboard.SetTargetProperty(animY, new PropertyPath(Canvas.TopProperty));
            sb.Children.Add(animY);

            if (!repeat)
            {
                var fadeOut = new DoubleAnimation(1, 0, TimeSpan.FromSeconds(0.1)) { BeginTime = TimeSpan.FromSeconds(startTime + duration - 0.1) };
                Storyboard.SetTarget(fadeOut, pulse);
                Storyboard.SetTargetProperty(fadeOut, new PropertyPath("Opacity"));
                sb.Children.Add(fadeOut);
            }
        }

        private void AddLightAnimation(Storyboard sb, double startTime, double duration, UIElement lightLayer, double targetOpacity = 0.6)
        {
            if (lightLayer == null) return;
            var anim = new DoubleAnimation(0, targetOpacity, TimeSpan.FromSeconds(duration))
            {
                BeginTime = TimeSpan.FromSeconds(startTime),
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
            };
            Storyboard.SetTarget(anim, lightLayer);
            Storyboard.SetTargetProperty(anim, new PropertyPath("Opacity"));
            sb.Children.Add(anim);
        }

        private void btnStart_Click(object sender, RoutedEventArgs e)
        {
            if (_sb != null && _isPaused) { _sb.Resume(this); _isPaused = false; SetStatus("OPERATING", Color.FromRgb(40, 167, 69)); return; }
            if (_sb != null && !_isPaused) return;

            ResetAll();
            _sb = new Storyboard();
            _isPaused = false;

            // 1. TỪ TỦ 365 -> BỘ ĐIỀU CHỈNH
            SetStatus("STARTING", Color.FromRgb(0, 191, 255));
            AddLightAnimation(_sb, 0, 0.5, light_Tu_365BP02);
            AddPulseAnimation(_sb, pulse_AC, track_1_Tu365_to_BMG, 0.5, 1.2);

            // 2. BỘ ĐIỀU CHỈNH -> BỘ NẮN CHÍNH
            AddLightAnimation(_sb, 1.5, 0.5, light_Bo_Dieu_Chinh_Tu);
            AddPulseAnimation(_sb, pulse_AC, track_2_BMG_to_NanChinh, 2.0, 1.0);

            // 3. BỘ NẮN CHÍNH -> BỘ LỌC (Transition to DC)
            AddLightAnimation(_sb, 3.0, 0.5, light_Bo_Nan_Chinh);
            AddPulseAnimation(_sb, pulse_DC, track_3_NanChinh_to_Loc, 3.2, 1.2);

            // 4. BỘ LỌC -> THIẾT BỊ PHÓNG ĐIỆN (Transition to HV)
            SetStatus("CHARGING", Color.FromRgb(255, 215, 0));
            AddLightAnimation(_sb, 4.2, 1.5, light_Bo_Loc, 0.8);
            AddPulseAnimation(_sb, pulse_HV, track_4_Loc_to_PhongDien, 6.0, 0.8);

            // 5. THIẾT BỊ PHÓNG ĐIỆN -> TỦ 195
            SetStatus("OPERATING", Color.FromRgb(40, 167, 69));
            AddLightAnimation(_sb, 6.8, 0.5, light_Thiet_Bi_Phong_Dien);
            AddPulseAnimation(_sb, pulse_HV, track_5_PhongDien_to_Tu195, 7.2, 0.8);

            // 6. TỦ 195 -> BỘ CHIA ĐIỆN ÁP
            AddLightAnimation(_sb, 8.0, 0.5, light_Tu_195GM03U);
            AddPulseAnimation(_sb, pulse_HV, track_6_Tu195_to_ChiaAp, 8.5, 0.8);
            AddLightAnimation(_sb, 9.2, 0.5, light_Bo_Chia_Dien_Ap);

            _sb.Begin(this, true);
        }

        private void TriggerShortCircuit()
        {
            if (_sb == null) return;
            _sb.Pause(this);
            SetStatus("ALARM: SHORT CIRCUIT", Color.FromRgb(255, 0, 0));

            var alarmSb = new Storyboard();
            pulse_Control.Stroke = Brushes.Red;
            AddPulseAnimation(alarmSb, pulse_Control, track_Safety, 0, 0.5);
            AddLightAnimation(alarmSb, 0.4, 0.1, light_SUZnK, 1.0);
            alarmSb.Begin(this);
        }

        private void btnPause_Click(object sender, RoutedEventArgs e)
        {
            TriggerShortCircuit();
        }

        private void btnStop_Click(object sender, RoutedEventArgs e)
        {
            if (_sb != null)
            {
                _sb.Stop(this);
                _sb = null;
            }
            _isPaused = false;
            ResetAll();
            Window.GetWindow(this)?.Close();
        }
    }
}

