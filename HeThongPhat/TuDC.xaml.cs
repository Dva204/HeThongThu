using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace HeThongPhat
{
    /// <summary>
    /// Interaction logic for TuDC.xaml
    /// </summary>
    public partial class TuDC : UserControl
    {
        public event EventHandler EndButtonClicked;
        private Storyboard _sb;
        private bool _isPaused;

        private enum CabinetState { Ready, Charging, Triggering, Discharging, Completed }
        private CabinetState _currentState = CabinetState.Ready;

        public TuDC()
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
            if (_sb != null)
            {
                _sb.Stop(this);
                _sb = null;
            }

            UIElement[] pulses = { pulse_Power, pulse_Charge, pulse_K2, pulse_K3, pulse_K4, pulse_Tir, pulse_FB, pulse_HighVolt };
            UIElement[] lights = { 
                light_DP1, light_DP2, light_BB20P9, light_Diode, light_Tir, light_Storage, 
                light_BB20P1, light_Y2, light_Y1, light_K2, light_K3, light_K4 
            };

            foreach (var e in pulses) { e.Opacity = 0; e.RenderTransform = new MatrixTransform(); }
            foreach (var e in lights) e.Opacity = 0;

            _currentState = CabinetState.Ready;
            SetStatus("READY", Color.FromRgb(0, 191, 255));
        }

        private void AddPulseAnimation(Storyboard sb, Path pulse, Path linePath, double startTime, double duration, bool isDashed = false)
        {
            if (linePath == null || pulse == null) return;
            var route = PathGeometry.CreateFromGeometry(linePath.Data);
            if (!(pulse.RenderTransform is MatrixTransform)) pulse.RenderTransform = new MatrixTransform();

            // Fade in
            var fadeIn = new DoubleAnimation(0, 1, TimeSpan.FromSeconds(0.2)) { BeginTime = TimeSpan.FromSeconds(startTime) };
            Storyboard.SetTarget(fadeIn, pulse);
            Storyboard.SetTargetProperty(fadeIn, new PropertyPath("Opacity"));
            sb.Children.Add(fadeIn);

            // Path motion
            var matrixAnim = new MatrixAnimationUsingPath {
                PathGeometry = route, Duration = TimeSpan.FromSeconds(duration), BeginTime = TimeSpan.FromSeconds(startTime),
                DoesRotateWithTangent = true, AccelerationRatio = 0.2, DecelerationRatio = 0.3
            };
            Storyboard.SetTarget(matrixAnim, pulse);
            Storyboard.SetTargetProperty(matrixAnim, new PropertyPath("RenderTransform.Matrix"));
            sb.Children.Add(matrixAnim);

            // Fade out (Delayed until the very end of the motion)
            var fadeOut = new DoubleAnimation(1, 0, TimeSpan.FromSeconds(0.4)) { BeginTime = TimeSpan.FromSeconds(startTime + duration) };
            Storyboard.SetTarget(fadeOut, pulse);
            Storyboard.SetTargetProperty(fadeOut, new PropertyPath("Opacity"));
            sb.Children.Add(fadeOut);
        }

        private void btnStart_Click(object sender, RoutedEventArgs e)
        {
            if (_sb != null && _isPaused) {
                _sb.Resume(this);
                _isPaused = false;
                UpdateStatusByState();
                return;
            }
            if (_sb != null && !_isPaused) return;

            ResetAll();
            _sb = new Storyboard();
            double time = 0;

            // ==========================================
            // PHASE 1: POWER & PRE-CHARGE
            // ==========================================
            _currentState = CabinetState.Charging;
            UpdateStatusByState();

            AddPulseAnimation(_sb, pulse_Power, path_3_5kV, time, 1.2);
            AddLightAnimation(_sb, time + 0.5, 20.0, light_DP1);
            time += 1.2;

            AddPulseAnimation(_sb, pulse_Power, path_DP1_DP2, time, 1.2);
            AddLightAnimation(_sb, time + 0.5, 19.0, light_DP2);
            time += 1.2;

            AddPulseAnimation(_sb, pulse_Power, path_DP2_Junction, time, 0.8);
            time += 0.8;

            AddPulseAnimation(_sb, pulse_Power, path_27V_Y2, time, 2.0);
            AddPulseAnimation(_sb, pulse_Power, path_27V_Y1, time, 2.0);
            AddLightAnimation(_sb, time + 1.5, 15.0, light_Y2);
            AddLightAnimation(_sb, time + 1.5, 15.0, light_Y1);

            // ==========================================
            // PHASE 2: CHARGING
            // ==========================================
            double chargingStartTime = time;
            double chargingDuration = 5.0;

            AddPulseAnimation(_sb, pulse_Charge, path_Charging, chargingStartTime, chargingDuration);
            AddLightAnimation(_sb, chargingStartTime + 0.5, chargingDuration + 1, light_Diode);

            var pfnCharge = new DoubleAnimation(0, 1, TimeSpan.FromSeconds(chargingDuration)) {
                BeginTime = TimeSpan.FromSeconds(chargingStartTime),
                EasingFunction = new SineEase { EasingMode = EasingMode.EaseIn }
            };
            Storyboard.SetTarget(pfnCharge, light_Storage);
            Storyboard.SetTargetProperty(pfnCharge, new PropertyPath("Opacity"));
            _sb.Children.Add(pfnCharge);

            time += chargingDuration + 0.5;

            // ==========================================
            // PHASE 3: TRIGGERING
            // ==========================================
            _sb.Completed += (s, ev) => { if (_currentState == CabinetState.Charging) TransitionToTrigger(); };
            
            // Simultaneous channel pulses (Independence solved with unique elements)
            AddPulseAnimation(_sb, pulse_K2, path_Y2_K2, time, 1.8);
            AddLightAnimation(_sb, time + 1.2, 5.0, light_K2);

            AddPulseAnimation(_sb, pulse_K3, path_Y2_K3, time + 0.4, 2.2);
            AddLightAnimation(_sb, time + 1.8, 5.0, light_K3);

            AddPulseAnimation(_sb, pulse_K4, path_Y2_K4, time + 0.8, 2.6);
            AddLightAnimation(_sb, time + 2.4, 5.0, light_K4);

            double triggerSignalTime = time + 3.0;
            AddPulseAnimation(_sb, pulse_Tir, path_Y2_Tir, triggerSignalTime, 1.8);
            
            var thyratronFlash = new DoubleAnimationUsingKeyFrames { BeginTime = TimeSpan.FromSeconds(triggerSignalTime + 1.5) };
            thyratronFlash.KeyFrames.Add(new LinearDoubleKeyFrame(0, KeyTime.FromTimeSpan(TimeSpan.Zero)));
            thyratronFlash.KeyFrames.Add(new LinearDoubleKeyFrame(1, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(0.2))));
            thyratronFlash.KeyFrames.Add(new LinearDoubleKeyFrame(0.5, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(0.4))));
            Storyboard.SetTarget(thyratronFlash, light_Tir);
            Storyboard.SetTargetProperty(thyratronFlash, new PropertyPath("Opacity"));
            _sb.Children.Add(thyratronFlash);

            // ==========================================
            // PHASE 4: DISCHARGE & OUTPUT
            // ==========================================
            double dischargeTime = triggerSignalTime + 1.7;

            var pfnDrain = new DoubleAnimation(1, 0, TimeSpan.FromSeconds(0.3)) {
                BeginTime = TimeSpan.FromSeconds(dischargeTime),
                EasingFunction = new ExponentialEase { EasingMode = EasingMode.EaseOut }
            };
            Storyboard.SetTarget(pfnDrain, light_Storage);
            Storyboard.SetTargetProperty(pfnDrain, new PropertyPath("Opacity"));
            _sb.Children.Add(pfnDrain);

            AddPulseAnimation(_sb, pulse_HighVolt, path_Storage_BB20, dischargeTime, 0.6);
            AddPulseAnimation(_sb, pulse_HighVolt, path_Output, dischargeTime + 0.2, 3.0);

            // Added back Feedback signal logic
            AddPulseAnimation(_sb, pulse_FB, path_27V_Y1, dischargeTime + 0.5, 2.0);
            
            _sb.Completed += (s, ev) => {
                _currentState = CabinetState.Completed;
                UpdateStatusByState();
                _sb = null;
                EndButtonClicked?.Invoke(this, EventArgs.Empty);
            };

            _sb.Begin(this, true);
        }

        private void TransitionToTrigger()
        {
            _currentState = CabinetState.Triggering;
            UpdateStatusByState();
        }

        private void UpdateStatusByState()
        {
            switch (_currentState)
            {
                case CabinetState.Charging: SetStatus("PFN CHARGING...", Color.FromRgb(40, 167, 69)); break;
                case CabinetState.Triggering: SetStatus("WAITING FOR TRIGGER", Color.FromRgb(255, 193, 7)); break;
                case CabinetState.Discharging: SetStatus("DISCHARGING!!", Color.FromRgb(220, 53, 69)); break;
                case CabinetState.Completed: SetStatus("PULSE DELIVERED", Color.FromRgb(0, 191, 255)); break;
                default: SetStatus("READY", Color.FromRgb(0, 191, 255)); break;
            }
        }

        private void AddLightAnimation(Storyboard sb, double startTime, double duration, UIElement lightLayer)
        {
            var fadeIn = new DoubleAnimation(0, 0.7, TimeSpan.FromSeconds(0.3)) { BeginTime = TimeSpan.FromSeconds(startTime) };
            Storyboard.SetTarget(fadeIn, lightLayer);
            Storyboard.SetTargetProperty(fadeIn, new PropertyPath("Opacity"));
            sb.Children.Add(fadeIn);

            var fadeOut = new DoubleAnimation(0.7, 0, TimeSpan.FromSeconds(0.4)) { BeginTime = TimeSpan.FromSeconds(startTime + duration) };
            Storyboard.SetTarget(fadeOut, lightLayer);
            Storyboard.SetTargetProperty(fadeOut, new PropertyPath("Opacity"));
            sb.Children.Add(fadeOut);
        }

        private void btnPause_Click(object sender, RoutedEventArgs e)
        {
            if (_sb == null) return;
            if (!_isPaused) {
                _sb.Pause(this);
                _isPaused = true;
                SetStatus("SYSTEM PAUSED", Color.FromRgb(253, 126, 20));
            } else {
                _sb.Resume(this);
                _isPaused = false;
                UpdateStatusByState();
            }
        }

        private void btnStop_Click(object sender, RoutedEventArgs e)
        {
            ResetAll();
            Window.GetWindow(this)?.Close();
        }
    }
}
