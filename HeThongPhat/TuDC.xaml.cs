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

        private Dictionary<string, Path> _activePaths = new Dictionary<string, Path>();
        private Dictionary<string, Path> _arrowHeads = new Dictionary<string, Path>();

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

            UIElement[] lights = { 
                light_DP1, light_DP2, light_Diot, light_Tiratron, light_TruNang, light_Y2, 
                light_K2, light_K3, light_K4 
            };

            foreach (var p in _activePaths.Values) p.Opacity = 0;
            foreach (var a in _arrowHeads.Values) a.Opacity = 0;
            foreach (var e in lights) e.Opacity = 0;

            _currentState = CabinetState.Ready;
            SetStatus("READY", Color.FromRgb(0, 191, 255));
        }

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
                    {
                        foreach (var p in polyline.Points)
                        {
                            length += (p - currentPoint).Length;
                            currentPoint = p;
                        }
                    }
                    else if (segment is LineSegment line)
                    {
                        length += (line.Point - currentPoint).Length;
                        currentPoint = line.Point;
                    }
                }
            }
            return length > 0 ? length : 100;
        }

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

        private void AddFlowAnimation(Storyboard sb, Path linePath, double startTime, double duration)
        {
            var activePath = EnsureActivePath(linePath);
            var arrow = EnsureArrowHead(linePath);
            double length = GetPathLength(linePath.Data);
            var route = PathGeometry.CreateFromGeometry(linePath.Data);

            activePath.StrokeDashArray = new DoubleCollection(new double[] { length, length });
            activePath.StrokeDashOffset = length;

            // Animations for Active Path (Fill)
            var fadeIn = new DoubleAnimation(1, TimeSpan.FromSeconds(0.01)) { BeginTime = TimeSpan.FromSeconds(startTime) };
            Storyboard.SetTarget(fadeIn, activePath);
            Storyboard.SetTargetProperty(fadeIn, new PropertyPath("Opacity"));
            sb.Children.Add(fadeIn);

            var fillAnim = new DoubleAnimation(length, 0, TimeSpan.FromSeconds(duration))
            {
                BeginTime = TimeSpan.FromSeconds(startTime)
            };
            Storyboard.SetTarget(fillAnim, activePath);
            Storyboard.SetTargetProperty(fillAnim, new PropertyPath(Path.StrokeDashOffsetProperty));
            sb.Children.Add(fillAnim);

            // Animations for Arrow Head (Move & Rotate)
            var arrowIn = new DoubleAnimation(1, TimeSpan.FromSeconds(0.01)) { BeginTime = TimeSpan.FromSeconds(startTime) };
            Storyboard.SetTarget(arrowIn, arrow);
            Storyboard.SetTargetProperty(arrowIn, new PropertyPath("Opacity"));
            sb.Children.Add(arrowIn);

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
            _isPaused = false;

            double time = 0;

            // 1. path_3_5kV (Duration: 1.5s)
            AddFlowAnimation(_sb, path_3_5kV, time, 1.5);
            time += 1.5;
            AddLightAnimation(_sb, time, light_DP1);

            // 2. path_DP1_DP2 (Duration: 1.5s)
            AddFlowAnimation(_sb, path_DP1_DP2, time, 1.5);
            time += 1.5;
            AddLightAnimation(_sb, time, light_DP2);

            // 3. path_DP2_Diot (Duration: 2.0s)
            AddFlowAnimation(_sb, path_DP2_Diot, time, 2.0);
            time += 2.0;
            AddLightAnimation(_sb, time, light_Diot);

            // 4. Split from light_Diot
            double branchStartTime = time;
            
            // path_1_4_1 (2.5s)
            AddFlowAnimation(_sb, path_1_4_1, branchStartTime, 2.5);
            
            // path_Diot_TruNang (1.8s) -> light_TruNang -> path_25_3 (2.5s)
            AddFlowAnimation(_sb, path_Diot_TruNang, branchStartTime, 1.8);
            AddLightAnimation(_sb, branchStartTime + 1.8, light_TruNang);
            AddFlowAnimation(_sb, path_25_3, branchStartTime + 1.8, 2.5);

            // path_Diot_Tiratron (1.8s) -> light_Tiratron
            AddFlowAnimation(_sb, path_Diot_Tiratron, branchStartTime, 1.8);
            AddLightAnimation(_sb, branchStartTime + 1.8, light_Tiratron);

            // path_24_45 goes into light_Y2 (2.5s)
            AddFlowAnimation(_sb, path_24_45, branchStartTime, 2.5);
            AddLightAnimation(_sb, branchStartTime + 2.5, light_Y2);

            // path_1_4_2 (2.5s)
            AddFlowAnimation(_sb, path_1_4_2, branchStartTime, 2.5);
            
            // 7. light_Y2 -> path_Y2_Tiratron -> light_Tiratron -> path_BH
            double y2StartTime = branchStartTime + 2.5;
            AddFlowAnimation(_sb, path_Y2_Tiratron, y2StartTime, 2.0);
            double tiratronFinalTime = y2StartTime + 2.0;
            AddLightAnimation(_sb, tiratronFinalTime, light_Tiratron);
            
            // path_BH is very long (Duration: 6.0s)
            double bhDuration = 6.0; 
            AddFlowAnimation(_sb, path_BH, tiratronFinalTime, bhDuration);

            // 8. path_BH junctions
            // Delayed branch to K4 (Time to reach junction: 2.0s)
            double timeToK4 = 2.0;
            double k4StartTime = tiratronFinalTime + timeToK4;
            
            AddFlowAnimation(_sb, path_BH_to_k4, k4StartTime, 1.5);
            AddLightAnimation(_sb, k4StartTime + 1.5, light_K4);

            // K3 and K2 follow sequentially
            double k3StartTime = k4StartTime + 2.0;
            AddFlowAnimation(_sb, path_to_k3, k3StartTime, 1.5);
            AddLightAnimation(_sb, k3StartTime + 1.5, light_K3);

            double k2StartTime = k3StartTime + 2.0;
            AddFlowAnimation(_sb, path_to_k2, k2StartTime, 1.5);
            AddLightAnimation(_sb, k2StartTime + 1.5, light_K2);

            _sb.Completed += (s, ev) => {
                _currentState = CabinetState.Completed;
                UpdateStatusByState();
                _sb = null;
                EndButtonClicked?.Invoke(this, EventArgs.Empty);
            };

            SetStatus("ĐANG CHẠY MÔ PHỎNG", Color.FromRgb(40, 167, 69));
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

        private void AddLightAnimation(Storyboard sb, double startTime, UIElement lightLayer)
        {
            var fadeIn = new DoubleAnimation(0, 0.7, TimeSpan.FromSeconds(0.4)) { BeginTime = TimeSpan.FromSeconds(startTime) };
            Storyboard.SetTarget(fadeIn, lightLayer);
            Storyboard.SetTargetProperty(fadeIn, new PropertyPath("Opacity"));
            sb.Children.Add(fadeIn);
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
