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
    /// Interaction logic for Tu354PU01.xaml
    /// </summary>
    public partial class Tu354PU01 : UserControl
    {
        public event EventHandler EndButtonClicked;
        private Storyboard _sb;
        private bool _isPaused;
        private MediaPlayer _audioPlayer = new MediaPlayer();

        private enum CabinetState { Ready, Charging, Triggering, Discharging, Completed }
        private CabinetState _currentState = CabinetState.Ready;

        public Tu354PU01()
        {
            InitializeComponent();
            ResetAll();
            InitializeAudio();
        }

        private void InitializeAudio()
        {
            try
            {
                string audioPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources/mp3/TuDC.MP3");
                if (System.IO.File.Exists(audioPath))
                {
                    _audioPlayer.Open(new Uri(audioPath));
                }
            }
            catch { }
        }

        private Dictionary<string, Path> _activePaths = new Dictionary<string, Path>();
        private Dictionary<string, Path> _arrowHeads = new Dictionary<string, Path>();

        // ------------------------------------------------------------------ //
        private void SetStatus(string text, Color color)
        {
            txtTrangThai.Text = text;
            txtTrangThai.Foreground = new SolidColorBrush(color);
            glowTrangThai.Color = color;
        }

        // ------------------------------------------------------------------ //
        private void ResetAll()
        {
            if (_sb != null) { _sb.Stop(this); _sb = null; }

            UIElement[] lights =
            {
                light_DP1, light_DP2, light_Diot, light_Tiratron,
                light_TruNang, light_Y2, light_K1, light_K2, light_K3, light_K4
            };

            // ALL label instances must be listed here so they are reset properly
            UIElement[] labels =
            {
                // +3,5kV group
                lbl_3_5kV, lbl_3_5kV_Diot, lbl_3_5kV_K2, lbl_3_5kV_K3, lbl_3_5kV_K4,
                // 7kV group
                lbl_7kV, lbl_7kV_K2, lbl_7kV_K3, lbl_7kV_K4, lbl_7kV_end,
                // 7V group
                lbl_7V, lbl_7V_Tiratron, lbl_7V_K2, lbl_7V_K3, lbl_7V_K4,
                // discharge
                lbl_Plus,
                lbl_Minus, lbl_Minus_K2, lbl_Minus_K3, lbl_Minus_K4
            };

            foreach (var p in _activePaths.Values) p.Opacity = 0;
            foreach (var a in _arrowHeads.Values) a.Opacity = 0;
            foreach (var e in lights) e.Opacity = 0;
            foreach (var l in labels) l.Opacity = 0;

            _currentState = CabinetState.Ready;
            SetStatus("READY", Color.FromRgb(0, 191, 255));
        }

        // ------------------------------------------------------------------ //
        private double GetPathLength(Geometry geometry)
        {
            var pathGeometry = PathGeometry.CreateFromGeometry(geometry);
            var flattened = pathGeometry.GetFlattenedPathGeometry();
            double length = 0;
            foreach (var figure in flattened.Figures)
            {
                var currentPoint = figure.StartPoint;
                foreach (var segment in figure.Segments)
                {
                    if (segment is PolyLineSegment polyline)
                        foreach (var p in polyline.Points)
                        { length += (p - currentPoint).Length; currentPoint = p; }
                    else if (segment is LineSegment line)
                    { length += (line.Point - currentPoint).Length; currentPoint = line.Point; }
                }
            }
            return length > 0 ? length : 100;
        }

        // ------------------------------------------------------------------ //
        private Path EnsureActivePath(Path basePath)
        {
            if (!_activePaths.ContainsKey(basePath.Name))
            {
                var activePath = new Path
                {
                    Data = basePath.Data,
                    Stroke = Brushes.Red,
                    StrokeThickness = basePath.StrokeThickness + 1.0,
                    StrokeStartLineCap = PenLineCap.Round,
                    StrokeEndLineCap = PenLineCap.Round,
                    Opacity = 0
                };
                Canvas.SetZIndex(activePath, Canvas.GetZIndex(basePath) + 1);
                SimulationCanvas.Children.Add(activePath);
                _activePaths[basePath.Name] = activePath;
            }
            return _activePaths[basePath.Name];
        }

        // ------------------------------------------------------------------ //
        private Path EnsureArrowHead(Path basePath)
        {
            if (!_arrowHeads.ContainsKey(basePath.Name))
            {
                var arrow = new Path
                {
                    Data = Geometry.Parse("M -10,-8 L 10,0 L -10,8 Z"),
                    Fill = Brushes.Red,
                    Opacity = 0,
                    RenderTransform = new MatrixTransform()
                };
                Canvas.SetZIndex(arrow, Canvas.GetZIndex(basePath) + 2);
                SimulationCanvas.Children.Add(arrow);
                _arrowHeads[basePath.Name] = arrow;
            }
            return _arrowHeads[basePath.Name];
        }

        // ------------------------------------------------------------------ //
        private void AddFlowAnimation(
            Storyboard sb,
            Path linePath,
            double startTime,
            double duration,
            Brush color = null,
            UIElement label = null,
            bool showArrowAtEnd = true)
        {
            var activePath = EnsureActivePath(linePath);
            var arrow = EnsureArrowHead(linePath);

            if (color != null) { activePath.Stroke = color; arrow.Fill = color; }

            double length = GetPathLength(linePath.Data);
            var route = PathGeometry.CreateFromGeometry(linePath.Data);

            activePath.StrokeDashArray = new DoubleCollection(new double[] { length, length });
            activePath.StrokeDashOffset = length;

            // --- path fade-in ---
            var fadeIn = new DoubleAnimation(1, TimeSpan.FromSeconds(0.01))
            { BeginTime = TimeSpan.FromSeconds(startTime) };
            Storyboard.SetTarget(fadeIn, activePath);
            Storyboard.SetTargetProperty(fadeIn, new PropertyPath("Opacity"));
            sb.Children.Add(fadeIn);

            // --- path fill ---
            var fillAnim = new DoubleAnimation(length, 0, TimeSpan.FromSeconds(duration))
            { BeginTime = TimeSpan.FromSeconds(startTime) };
            Storyboard.SetTarget(fillAnim, activePath);
            Storyboard.SetTargetProperty(fillAnim, new PropertyPath(Path.StrokeDashOffsetProperty));
            sb.Children.Add(fillAnim);

            // --- arrow fade-in ---
            var arrowIn = new DoubleAnimation(1, TimeSpan.FromSeconds(0.01))
            { BeginTime = TimeSpan.FromSeconds(startTime) };
            Storyboard.SetTarget(arrowIn, arrow);
            Storyboard.SetTargetProperty(arrowIn, new PropertyPath("Opacity"));
            sb.Children.Add(arrowIn);

            // --- arrow move ---
            var moveAnim = new MatrixAnimationUsingPath
            {
                PathGeometry = route,
                Duration = TimeSpan.FromSeconds(duration),
                BeginTime = TimeSpan.FromSeconds(startTime),
                DoesRotateWithTangent = true
            };
            Storyboard.SetTarget(moveAnim, arrow);
            Storyboard.SetTargetProperty(moveAnim, new PropertyPath("RenderTransform.Matrix"));
            sb.Children.Add(moveAnim);

            if (!showArrowAtEnd)
            {
                var arrowOut = new DoubleAnimation(0, TimeSpan.FromSeconds(0.1))
                { BeginTime = TimeSpan.FromSeconds(startTime + duration) };
                Storyboard.SetTarget(arrowOut, arrow);
                Storyboard.SetTargetProperty(arrowOut, new PropertyPath("Opacity"));
                sb.Children.Add(arrowOut);
            }

            // --- label move ---
            if (label != null)
            {
                var labelIn = new DoubleAnimation(1, TimeSpan.FromSeconds(0.1))
                { BeginTime = TimeSpan.FromSeconds(startTime) };
                Storyboard.SetTarget(labelIn, label);
                Storyboard.SetTargetProperty(labelIn, new PropertyPath("Opacity"));
                sb.Children.Add(labelIn);

                var labelMove = new MatrixAnimationUsingPath
                {
                    PathGeometry = route,
                    Duration = TimeSpan.FromSeconds(duration),
                    BeginTime = TimeSpan.FromSeconds(startTime),
                    DoesRotateWithTangent = true
                };
                Storyboard.SetTarget(labelMove, label);
                Storyboard.SetTargetProperty(labelMove, new PropertyPath("RenderTransform.Matrix"));
                sb.Children.Add(labelMove);

                var labelOut = new DoubleAnimation(0, TimeSpan.FromSeconds(0.1))
                { BeginTime = TimeSpan.FromSeconds(startTime + duration) };
                Storyboard.SetTarget(labelOut, label);
                Storyboard.SetTargetProperty(labelOut, new PropertyPath("Opacity"));
                sb.Children.Add(labelOut);
            }
        }

        // ------------------------------------------------------------------ //
        private void AddLightAnimation(Storyboard sb, double startTime, UIElement lightLayer, double durationFactor = 2.0)
        {
            var fadeIn = new DoubleAnimation(0, 0.7, TimeSpan.FromSeconds(0.4 * durationFactor))
            { BeginTime = TimeSpan.FromSeconds(startTime) };
            Storyboard.SetTarget(fadeIn, lightLayer);
            Storyboard.SetTargetProperty(fadeIn, new PropertyPath("Opacity"));
            sb.Children.Add(fadeIn);
        }

        // ================================================================== //
        private void btnStart_Click(object sender, RoutedEventArgs e)
        {
            if (_sb != null && _isPaused)
            {
                _sb.Resume(this);
                _audioPlayer.Play();
                _isPaused = false;
                return;
            }
            if (_sb != null && !_isPaused) return;

            ResetAll();
            _audioPlayer.Stop();
            _audioPlayer.Play();

            _sb = new Storyboard();
            _isPaused = false;

            Brush red = Brushes.Red;
            Brush blue = Brushes.DeepSkyBlue;
            Brush yellow = Brushes.Yellow;
            Brush green = Brushes.LimeGreen;

            // ============================================================
            // PHASE 1 – High Voltage +3,5kV  (red)
            // 2s → 10s: 3,5kV supply → DP1 → DP2
            // ============================================================

            double phase1Start = 2.0;

            // 3,5kV → DP1: 2s→5.33s (~3.33s)
            AddFlowAnimation(_sb, path_3_5kV, phase1Start, 2.67, red, lbl_3_5kV);
            AddLightAnimation(_sb, phase1Start + 2.67, light_DP1, 1.0);

            // DP1 → DP2: 5.33s→10s (~4.67s) - bắt đầu ngay sau DP1
            AddFlowAnimation(_sb, path_DP1_DP2, phase1Start + 2.67, 4.0, red, lbl_3_5kV);
            AddLightAnimation(_sb, phase1Start + 2.67 + 4.0, light_DP2, 1.0);

            // DP2 sáng tại t=9.67s ≈ 10s

            // ============================================================
            // 10s → 15s (5s): Branch A + Branch B + K sub-branches (song song)
            // ============================================================

            double phase1BranchTime = 10.0;

            // Branch A: DP2 → Diode (2.5s)
            AddFlowAnimation(_sb, path_DP2_Diot, phase1BranchTime, 2.5, red, lbl_3_5kV_Diot);
            AddLightAnimation(_sb, phase1BranchTime + 2.5, light_Diot, 1.0);
            AddLightAnimation(_sb, phase1BranchTime + 2.5, light_K1, 1.0);

            // Branch B: DP2 → K junction (2.0s)
            AddFlowAnimation(_sb, path_DP2_K, phase1BranchTime, 2.0, red, lbl_3_5kV_Diot);

            // K sub-branches song song (bắt đầu t=12s, kết thúc t=15s → 3s)
            double kStartTime = phase1BranchTime + 2.0; // 12s
            AddFlowAnimation(_sb, path_DP2_K2, kStartTime, 3.0, red, lbl_3_5kV_K2);
            AddFlowAnimation(_sb, path_DP2_K3, kStartTime, 3.0, red, lbl_3_5kV_K3);
            AddFlowAnimation(_sb, path_DP2_K4, kStartTime, 3.0, red, lbl_3_5kV_K4);
            AddLightAnimation(_sb, kStartTime + 3.0, light_K2, 1.0);
            AddLightAnimation(_sb, kStartTime + 3.0, light_K3, 1.0);
            AddLightAnimation(_sb, kStartTime + 3.0, light_K4, 1.0);

            // ============================================================
            // 15s → 53s: Dừng hình (không có animation)
            // ============================================================

            // ============================================================
            // PHASE 2 – Rectified 7 kV  (red + symbol)
            // 53s → 63s (10s)
            // ============================================================

            double phase2Start = 53.0;

            // Diode → TruNang (4s)
            AddFlowAnimation(_sb, path_Diot_TruNang, phase2Start, 4.0, red, lbl_7kV);
            AddFlowAnimation(_sb, path_nap, phase2Start, 4.0, red);
            AddLightAnimation(_sb, phase2Start + 4.0, light_TruNang, 1.0);

            double phase2NodeTime = phase2Start + 4.0; // 57s

            // TruNang → 253 node (3s)
            AddFlowAnimation(_sb, path_part_253, phase2NodeTime, 3.0, red, lbl_7kV, false);

            // K2, K3, K4 → 253 node song song (6s, kết thúc 63s)
            AddFlowAnimation(_sb, path_K2_253, phase2NodeTime, 6.0, red, lbl_7kV_K2, false);
            AddFlowAnimation(_sb, path_K3_253, phase2NodeTime, 6.0, red, lbl_7kV_K3, false);
            AddFlowAnimation(_sb, path_K4_253, phase2NodeTime, 6.0, red, lbl_7kV_K4, false);

            double end253Time = phase2NodeTime + 6.0; // 63s

            // 253 → load (kết thúc đúng 63s, không thêm thời gian vì đây là điểm cuối phase)
            // Để animation chạy đến 63s, path_253_end chạy 1s cuối
            //AddFlowAnimation(_sb, path_253_end, end253Time - 0.3, 1.0, red, lbl_7kV_end);

            // ============================================================
            // 63s → 83s: Dừng hình
            // ============================================================

            // ============================================================
            // PHASE 3 – Trigger signal 7 V  (blue + symbol)
            // 83s → 104s (21s)
            // ============================================================

            double phase3Start = 83.0 + 2.0;

            // 24/45 → Y2 (7s)
            AddFlowAnimation(_sb, path_24_45, phase3Start, 7.0, blue, lbl_7V);
            AddLightAnimation(_sb, phase3Start + 7.0, light_Y2, 1.0);

            double phase3BranchTime = phase3Start + 7.0; // 90s

            // Y2 → Tiratron (14s, kết thúc 104s)
            AddFlowAnimation(_sb, path_Y2_Tiratron, phase3BranchTime, 14.0, blue, lbl_7V_Tiratron);
            AddLightAnimation(_sb, phase3BranchTime + 14.0, light_Tiratron, 1.0);

            // Y2 → K2, K3, K4 song song (14s)
            AddFlowAnimation(_sb, path_Y2_K2, phase3BranchTime, 14.0, blue, lbl_7V_K2);
            AddFlowAnimation(_sb, path_Y2_K3, phase3BranchTime, 14.0, blue, lbl_7V_K3);
            AddFlowAnimation(_sb, path_Y2_K4, phase3BranchTime, 14.0, blue, lbl_7V_K4);

            // ============================================================
            // 104s → 110s: Dừng hình
            // ============================================================

            // ============================================================
            // PHASE 4 – Discharge  (yellow)
            // 110s → 127s (17s)
            // ============================================================

            double phase4Start = 110.0 + 1.0;

            // 4.1 + pole: TruNang → Tiratron (8s)
            AddFlowAnimation(_sb, path_phong, phase4Start, 3.0, yellow, lbl_Plus);
            AddFlowAnimation(_sb, path_TruNang_Tiratron, phase4Start + 3.0, 3.0, yellow, lbl_Plus);
            AddLightAnimation(_sb, phase4Start + 8.0, light_Tiratron, 1.0);

            phase4Start += 6.0; // 118s

            // 4.2 − pole: K-blocks (song song, 9s)
            AddFlowAnimation(_sb, path_to_K2, phase4Start, 7.0, yellow, lbl_Minus_K2, false);
            AddFlowAnimation(_sb, path_to_K3, phase4Start, 7.0, yellow, lbl_Minus_K3, false);
            AddFlowAnimation(_sb, path_to_K4, phase4Start, 7.0, yellow, lbl_Minus_K4, false);

            double minusReturnTime = phase4Start + 7.0; // 119s
                                                        // → TruNang (8s, kết thúc 127s)
            AddFlowAnimation(_sb, path_to_TruNang, minusReturnTime, 4.0, yellow, lbl_Minus);
            AddLightAnimation(_sb, minusReturnTime + 4.0, light_TruNang, 1.0);

            /// ============================================================
            // 127s → 140s (13s): path_25_3 (Green)
            // ============================================================

            double phase5Start = 127.0;
            AddFlowAnimation(_sb, path_25_3, phase5Start, 13.0, green);

            // ============================================================
            _sb.Completed += (s, ev) =>
            {
                SetStatus("COMPLETED", Color.FromRgb(0, 191, 255));
                _sb = null;
                _audioPlayer.Stop();
                EndButtonClicked?.Invoke(this, EventArgs.Empty);
            };

            SetStatus("ĐANG PHÁT", Color.FromRgb(40, 167, 69));
            _sb.Begin(this, true);
        }

        // ------------------------------------------------------------------ //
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

        // ------------------------------------------------------------------ //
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
                UpdateStatusByState();
            }
        }

        private void btnStop_Click(object sender, RoutedEventArgs e)
        {
            _audioPlayer.Stop();
            ResetAll();
            Window.GetWindow(this)?.Close();
        }
    }
}