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
    /// Interaction logic for TuKDSB.xaml
    /// </summary>
    public partial class TuKDSB : UserControl
    {
        public event EventHandler EndButtonClicked;
        private Storyboard _sb;
        private bool _isPaused;

        public TuKDSB()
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
            UIElement[] pulses = { pulse_RF, pulse_RF_2, pulse_RF_3, pulse_DC, pulse_DC_2, pulse_DC_3, pulse_DC_4, pulse_DC_5 };
            UIElement[] lights = { 
                light_A11, light_A12, light_W1, light_W2, light_W4, light_W3, light_194B02, light_188,
                light_A2, light_A8, light_K3, light_M11, light_Tao12V, light_A1, light_A6, light_A7, light_A9, light_A13_1, light_A13_2
            };
            UIElement[] texts = { txt_A11, txt_A12, txt_W1, txt_W2, txt_W4 };

            foreach (var e in pulses) e.Opacity = 0;
            foreach (var e in lights) e.Opacity = 0;
            foreach (var e in texts)  e.Opacity = 0;

            SetStatus("READY", Color.FromRgb(0, 191, 255));
        }

        private void AddPulseAnimation(Storyboard sb, Path pulse, Path linePath, double startTime, double duration)
        {
            var route = PathGeometry.CreateFromGeometry(linePath.Data);
            if (!(pulse.RenderTransform is MatrixTransform)) pulse.RenderTransform = new MatrixTransform();

            var fadeIn = new DoubleAnimation(0, 1, TimeSpan.FromSeconds(0.25)) { BeginTime = TimeSpan.FromSeconds(startTime) };
            Storyboard.SetTarget(fadeIn, pulse);
            Storyboard.SetTargetProperty(fadeIn, new PropertyPath("Opacity"));
            sb.Children.Add(fadeIn);

            var matrixAnim = new MatrixAnimationUsingPath {
                PathGeometry = route, Duration = TimeSpan.FromSeconds(duration), BeginTime = TimeSpan.FromSeconds(startTime),
                DoesRotateWithTangent = true, AccelerationRatio = 0.2, DecelerationRatio = 0.3
            };
            Storyboard.SetTarget(matrixAnim, pulse);
            Storyboard.SetTargetProperty(matrixAnim, new PropertyPath("RenderTransform.Matrix"));
            sb.Children.Add(matrixAnim);

            var fadeOut = new DoubleAnimation(1, 0, TimeSpan.FromSeconds(0.25)) { BeginTime = TimeSpan.FromSeconds(startTime + duration - 0.25) };
            Storyboard.SetTarget(fadeOut, pulse);
            Storyboard.SetTargetProperty(fadeOut, new PropertyPath("Opacity"));
            sb.Children.Add(fadeOut);
        }

        private void AddLightAnimation(Storyboard sb, double startTime, UIElement lightLayer, UIElement textLayer = null)
        {
            var bgAnim = new DoubleAnimation(0, 0.7, TimeSpan.FromSeconds(0.4)) { BeginTime = TimeSpan.FromSeconds(startTime) };
            Storyboard.SetTarget(bgAnim, lightLayer);
            Storyboard.SetTargetProperty(bgAnim, new PropertyPath("Opacity"));
            sb.Children.Add(bgAnim);

            if (textLayer != null) {
                var txtAnim = new DoubleAnimation(0, 1, TimeSpan.FromSeconds(0.4)) { BeginTime = TimeSpan.FromSeconds(startTime + 0.1) };
                Storyboard.SetTarget(txtAnim, textLayer);
                Storyboard.SetTargetProperty(txtAnim, new PropertyPath("Opacity"));
                sb.Children.Add(txtAnim);
            }
        }

        private void btnStart_Click(object sender, RoutedEventArgs e)
        {
            if (_sb != null && _isPaused) {
                _sb.Resume(this);
                _isPaused = false;
                SetStatus("ĐANG PHÁT", Color.FromRgb(40, 167, 69));
                return;
            }
            if (_sb != null && !_isPaused) return;

            ResetAll();
            _sb = new Storyboard();
            _isPaused = false;

            // ==========================================
            // LUỒNG NGUỒN (DC - Green flow)
            // ==========================================
            
            // 1. 220V -> A2 -> A8
            AddPulseAnimation(_sb, pulse_DC, path_DC_1, 0, 1.0);
            AddLightAnimation(_sb, 1.0, light_A2);

            // Distribution from A2 to A13 Modules (Parallel)
            AddPulseAnimation(_sb, pulse_DC_4, path_DC_A2_A13_1, 1.0, 1.5);
            AddLightAnimation(_sb, 2.5, light_A13_1);

            AddPulseAnimation(_sb, pulse_DC_5, path_DC_A2_A13_2, 1.0, 2.0);
            AddLightAnimation(_sb, 3.0, light_A13_2);

            AddPulseAnimation(_sb, pulse_DC, path_DC_2, 1.0, 1.5);
            AddLightAnimation(_sb, 2.5, light_A8);

            // 2. A8 Branching (Simultaneous)
            // Branch 2.1: A8 -> K3 -> M11 (Using pulse_DC)
            AddPulseAnimation(_sb, pulse_DC, path_DC_3, 2.5, 1.0);
            AddLightAnimation(_sb, 3.5, light_K3);
            AddPulseAnimation(_sb, pulse_DC, path_DC_4, 3.5, 2.0); 
            AddLightAnimation(_sb, 5.5, light_M11);

            // Branch 2.2: A8 -> A1 (Using pulse_DC_2)
            AddPulseAnimation(_sb, pulse_DC_2, path_DC_5, 2.5, 1.5);
            AddLightAnimation(_sb, 4.0, light_A1);

            // Branch 2.3: Junction to A6 -> Tao-12V -> A11 (Using pulse_DC_3)
            AddPulseAnimation(_sb, pulse_DC_3, path_DC_Junction_A6, 2.8, 1.2);
            AddLightAnimation(_sb, 4.0, light_A6);
            AddPulseAnimation(_sb, pulse_DC_3, path_DC_A6_Tao12V, 4.0, 1.0);
            AddLightAnimation(_sb, 5.0, light_Tao12V);
            AddPulseAnimation(_sb, pulse_DC_3, path_DC_Tao12V_A11, 5.0, 1.5);
            AddLightAnimation(_sb, 6.5, light_A11, txt_A11);

            // 3. Distribution from A1 (Using pulse_DC_2, pulse_DC_4)
            AddPulseAnimation(_sb, pulse_DC_2, path_DC_A1_A7, 4.0, 1.5);
            AddLightAnimation(_sb, 5.5, light_A7);
            
            AddPulseAnimation(_sb, pulse_DC_4, path_DC_A1_A9, 4.0, 2.0);
            AddLightAnimation(_sb, 6.0, light_A9);

            // ==========================================
            // LUỒNG TÍN HIỆU (RF - Blue flow)
            // ==========================================
            
            double rfStart = 7.0;

            // 1. RF Input -> A11
            AddPulseAnimation(_sb, pulse_RF, path_RF_1, rfStart, 1.5);
            
            // 2. A11 Processing (Already lit in DC phase 5)
            
            // 3. A11 -> A12
            AddPulseAnimation(_sb, pulse_RF, path_RF_2, rfStart + 1.5, 1.0);
            AddLightAnimation(_sb, rfStart + 2.5, light_A12, txt_A12);

            // 4. A12 -> W1
            AddPulseAnimation(_sb, pulse_RF, path_RF_3, rfStart + 2.5, 1.0);
            AddLightAnimation(_sb, rfStart + 3.5, light_W1, txt_W1);

            // 5. W1 -> W2
            AddPulseAnimation(_sb, pulse_RF, path_RF_4, rfStart + 3.5, 1.5);
            AddLightAnimation(_sb, rfStart + 5.0, light_W2, txt_W2);

            // 6. W2 -> W4
            AddPulseAnimation(_sb, pulse_RF, path_RF_5, rfStart + 5.0, 1.5);
            AddLightAnimation(_sb, rfStart + 6.5, light_W4, txt_W4);

            // 7. Branching from W4 (Three-way Simultaneous)
            // Path to Cáp 130
            AddPulseAnimation(_sb, pulse_RF, path_RF_6, rfStart + 6.5, 1.5);

            // Path to W3
            AddPulseAnimation(_sb, pulse_RF_2, path_RF_7, rfStart + 6.5, 1.5);
            AddLightAnimation(_sb, rfStart + 8.0, light_W3);

            // Path to 194B02
            AddPulseAnimation(_sb, pulse_RF_3, path_RF_8, rfStart + 6.5, 1.5);
            AddLightAnimation(_sb, rfStart + 8.0, light_194B02);

            // 9. 194B02 -> 188
            AddPulseAnimation(_sb, pulse_RF_3, path_RF_9, rfStart + 8.0, 1.0);
            AddLightAnimation(_sb, rfStart + 9.0, light_188);

            _sb.Completed += (s, ev) => {
                SetStatus("HOÀN THÀNH", Color.FromRgb(0, 191, 255));
                _sb = null;
                EndButtonClicked?.Invoke(this, EventArgs.Empty);
            };

            SetStatus("ĐANG PHÁT", Color.FromRgb(40, 167, 69));
            _sb.Begin(this, true);
        }

        private void btnPause_Click(object sender, RoutedEventArgs e)
        {
            if (_sb == null) return;
            if (!_isPaused) {
                _sb.Pause(this);
                _isPaused = true;
                SetStatus("TẠM DỪNG", Color.FromRgb(253, 126, 20));
            } else {
                _sb.Resume(this);
                _isPaused = false;
                SetStatus("ĐANG PHÁT", Color.FromRgb(40, 167, 69));
            }
        }

        private void btnStop_Click(object sender, RoutedEventArgs e)
        {
            if (_sb != null) {
                _sb.Stop(this);
                _sb = null;
            }
            _isPaused = false;
            ResetAll();
            Window.GetWindow(this)?.Close();
        }
    }
}

