using System;
using System.Collections.Generic;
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
                light_365, light_y1_y3, light_tp2, light_tp1, light_tp3_tp5, light_c1_c24, 
                light_y5, light_pp1_pp2_pp3, light_r49_r79, light_195
            };

            foreach (var p in _activePaths.Values) p.Opacity = 0;
            foreach (var a in _arrowHeads.Values) a.Opacity = 0;
            foreach (var e in lights) e.Opacity = 0;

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
                    Data = Geometry.Parse("M -8,-10 L 12,0 L -8,10 Z"),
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
            if (linePath == null) return;
            var activePath = EnsureActivePath(linePath);
            var arrow = EnsureArrowHead(linePath);
            double length = GetPathLength(linePath.Data);
            var route = PathGeometry.CreateFromGeometry(linePath.Data);

            activePath.StrokeDashArray = new DoubleCollection(new double[] { length, length });
            activePath.StrokeDashOffset = length;

            var fadeIn = new DoubleAnimation(1, TimeSpan.FromSeconds(0.01)) { BeginTime = TimeSpan.FromSeconds(startTime) };
            Storyboard.SetTarget(fadeIn, activePath);
            Storyboard.SetTargetProperty(fadeIn, new PropertyPath("Opacity"));
            sb.Children.Add(fadeIn);

            var fillAnim = new DoubleAnimation(length, 0, TimeSpan.FromSeconds(duration)) { BeginTime = TimeSpan.FromSeconds(startTime) };
            Storyboard.SetTarget(fillAnim, activePath);
            Storyboard.SetTargetProperty(fillAnim, new PropertyPath(Path.StrokeDashOffsetProperty));
            sb.Children.Add(fillAnim);

            var arrowIn = new DoubleAnimation(1, TimeSpan.FromSeconds(0.01)) { BeginTime = TimeSpan.FromSeconds(startTime) };
            Storyboard.SetTarget(arrowIn, arrow);
            Storyboard.SetTargetProperty(arrowIn, new PropertyPath("Opacity"));
            sb.Children.Add(arrowIn);

            var moveAnim = new MatrixAnimationUsingPath { PathGeometry = route, Duration = TimeSpan.FromSeconds(duration), BeginTime = TimeSpan.FromSeconds(startTime), DoesRotateWithTangent = true };
            Storyboard.SetTarget(moveAnim, arrow);
            Storyboard.SetTargetProperty(moveAnim, new PropertyPath("RenderTransform.Matrix"));
            sb.Children.Add(moveAnim);
        }

        private void AddLightAnimation(Storyboard sb, double startTime, UIElement lightLayer)
        {
            if (lightLayer == null) return;
            var anim = new DoubleAnimation(0, 0.7, TimeSpan.FromSeconds(0.4)) { BeginTime = TimeSpan.FromSeconds(startTime) };
            Storyboard.SetTarget(anim, lightLayer);
            Storyboard.SetTargetProperty(anim, new PropertyPath("Opacity"));
            sb.Children.Add(anim);
        }

        public void btnStart_Click(object sender, RoutedEventArgs e)
        {
            if (_sb != null && _isPaused) { _sb.Resume(this); _isPaused = false; SetStatus("ĐANG PHÁT", Color.FromRgb(40, 167, 69)); return; }
            if (_sb != null && !_isPaused) return;

            ResetAll();
            _sb = new Storyboard();
            _isPaused = false;

            double time = 0;

            // 1. Tủ bắt đầu tại 2 vị trí đồng thời :
            // + Branch 1: path_to_tp3_tp5
            AddFlowAnimation(_sb, path_to_tp3_tp5, 0, 1.2);
            AddLightAnimation(_sb, 1.2, light_tp3_tp5);

            // + Branch 2: path_195_y5 (arrival at 2.4s)
            AddFlowAnimation(_sb, path_195_y5, 0, 2.4);
            
            // From light_tp3_tp5: simultaneous path_tp3_tp5_195 and path_tp3_tp5_y5
            AddFlowAnimation(_sb, path_tp3_tp5_195, 1.2, 1.5);
            AddFlowAnimation(_sb, path_tp3_tp5_y5, 1.2, 1.2); // arrival at 2.4s

            // Note: Two paths into light_y5 (from path_195_y5 and path_tp3_tp5_y5) both arrive at 2.4s
            AddLightAnimation(_sb, 2.4, light_y5);

            // 2. light_y5 -> path_y5_365 -> light_365
            AddFlowAnimation(_sb, path_y5_365, 2.4, 1.2);
            AddLightAnimation(_sb, 3.6, light_365);

            // 3. Từ light_365 đồng thời đi vào 2 path
            double split365Time = 3.6;
            // Sub-branch A: path_365_y1_y3 -> light_y1_y3 -> path_y1_y3_tp1
            AddFlowAnimation(_sb, path_365_y1_y3, split365Time, 1.0);
            AddLightAnimation(_sb, split365Time + 1.0, light_y1_y3);
            AddFlowAnimation(_sb, path_y1_y3_tp1, split365Time + 1.0, 1.5);

            // Sub-branch B: path_365_tp2 -> light_tp2 -> path_tp2_tp1
            AddFlowAnimation(_sb, path_365_tp2, split365Time, 1.0);
            AddLightAnimation(_sb, split365Time + 1.0, light_tp2);
            AddFlowAnimation(_sb, path_tp2_tp1, split365Time + 1.0, 1.5);

            // Note: Both arrive at light_tp1 at 3.6 + 1.0 + 1.5 = 6.1s
            double tp1Time = split365Time + 2.5;
            AddLightAnimation(_sb, tp1Time, light_tp1);

            // 4. light_tp1 -> path_tp1_c1_c24 -> light_c1_c24
            AddFlowAnimation(_sb, path_tp1_c1_c24, tp1Time, 1.2);
            double c1c24Time = tp1Time + 1.2;
            AddLightAnimation(_sb, c1c24Time, light_c1_c24);

            // Simultaneously: pp1_pp2_pp3, 195, r49_r79
            AddFlowAnimation(_sb, path_c1_c24_pp1_pp2_pp3, c1c24Time, 1.5);
            AddLightAnimation(_sb, c1c24Time + 1.5, light_pp1_pp2_pp3);

            AddFlowAnimation(_sb, path_c1_c24_195, c1c24Time, 1.2);
            AddLightAnimation(_sb, c1c24Time + 1.2, light_195);

            AddFlowAnimation(_sb, path_c1_c24_r49_r79, c1c24Time, 1.2);
            AddLightAnimation(_sb, c1c24Time + 1.2, light_r49_r79);

            _sb.Completed += (s, ev) => { SetStatus("HOÀN THÀNH", Color.FromRgb(0, 191, 255)); _sb = null; EndButtonClicked?.Invoke(this, EventArgs.Empty); };
            SetStatus("ĐANG PHÁT", Color.FromRgb(40, 167, 69));
            _sb.Begin(this, true);
        }

        private void TriggerShortCircuit()
        {
            if (_sb == null) return;
            _sb.Pause(this);
            SetStatus("CẢNH BÁO: CHẬP MẠCH", Color.FromRgb(255, 0, 0));

            var alarmSb = new Storyboard();
            AddLightAnimation(alarmSb, 0, light_SUZnK);
            alarmSb.Begin(this);
        }

        public void btnPause_Click(object sender, RoutedEventArgs e)
        {
            TriggerShortCircuit();
        }

        public void btnStop_Click(object sender, RoutedEventArgs e)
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
