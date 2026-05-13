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
        private const double durationFactor = 2.0; // Slow down simulation speed
        private MediaPlayer _audioPlayer = new MediaPlayer();

        public TunanDCA()
        {
            InitializeComponent();
            ResetAll();
            InitializeAudio();
        }

        private void InitializeAudio()
        {
            try
            {
                string audioPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources/mp3/TunanDCA.MP3");
                if (System.IO.File.Exists(audioPath))
                {
                    _audioPlayer.Open(new Uri(audioPath));
                }
            }
            catch { }
        }

        private List<Path> _activePaths = new List<Path>();
        private List<Path> _arrowHeads = new List<Path>();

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

            foreach (var p in _activePaths) SimulationCanvas.Children.Remove(p);
            foreach (var a in _arrowHeads) SimulationCanvas.Children.Remove(a);
            _activePaths.Clear();
            _arrowHeads.Clear();

            UIElement[] lights = { 
                light_y1_y3, light_tp2, light_tp1, light_tp3_tp5, light_c1_c24, 
                light_y5, light_pp1_pp2_pp3, light_r49_r79, light_195, light_cy3,
                light_r111, light_r1
            };

            foreach (var e in lights) { if (e != null) e.Opacity = 0; }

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

        private Path CreateActivePath(Path basePath, Brush color)
        {
            var activePath = new Path
            {
                Data = basePath.Data,
                Stroke = color ?? Brushes.Red,
                StrokeThickness = basePath.StrokeThickness + 1.0,
                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round,
                Opacity = 0
            };
            Canvas.SetZIndex(activePath, Canvas.GetZIndex(basePath) + 1);
            SimulationCanvas.Children.Add(activePath);
            _activePaths.Add(activePath);
            return activePath;
        }

        private Path CreateArrowHead(Path basePath, Brush color)
        {
            var arrow = new Path
            {
                Data = Geometry.Parse("M -8,-10 L 12,0 L -8,10 Z"),
                Fill = color ?? Brushes.Red,
                Opacity = 0,
                RenderTransform = new MatrixTransform()
            };
            Canvas.SetZIndex(arrow, Canvas.GetZIndex(basePath) + 2);
            SimulationCanvas.Children.Add(arrow);
            _arrowHeads.Add(arrow);
            return arrow;
        }

        private void AddFlowAnimation(Storyboard sb, Path linePath, double startTime, double duration, Brush color = null, bool showArrowAtEnd = true)
        {
            if (linePath == null) return;
            var activePath = CreateActivePath(linePath, color);
            var arrow = CreateArrowHead(linePath, color);
            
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

            if (!showArrowAtEnd)
            {
                var arrowOut = new DoubleAnimation(0, TimeSpan.FromSeconds(0.1)) { BeginTime = TimeSpan.FromSeconds(startTime + duration) };
                Storyboard.SetTarget(arrowOut, arrow);
                Storyboard.SetTargetProperty(arrowOut, new PropertyPath("Opacity"));
                sb.Children.Add(arrowOut);
            }
        }

        private void AddLightAnimation(Storyboard sb, double startTime, UIElement lightLayer)
        {
            if (lightLayer == null) return;
            var anim = new DoubleAnimation(0, 0.7, TimeSpan.FromSeconds(0.4 * durationFactor)) { BeginTime = TimeSpan.FromSeconds(startTime) };
            Storyboard.SetTarget(anim, lightLayer);
            Storyboard.SetTargetProperty(anim, new PropertyPath("Opacity"));
            sb.Children.Add(anim);
        }

        public void btnStart_Click(object sender, RoutedEventArgs e)
        {
            if (_sb != null && _isPaused) 
            { 
                _sb.Resume(this); 
                _audioPlayer.Play();
                _isPaused = false; 
                SetStatus("ĐANG PHÁT", Color.FromRgb(40, 167, 69)); 
                return; 
            }
            if (_sb != null && !_isPaused) return;

            ResetAll();
            _audioPlayer.Stop();
            _audioPlayer.Play();

            _sb = new Storyboard();
            _isPaused = false;

            int mode = cbMode.SelectedIndex;
            switch (mode)
            {
                case 0: RunMode1(); break;
                case 1: RunMode2(); break;
                case 2: RunMode3(); break;
            }

            _sb.Completed += (s, ev) => 
            { 
                SetStatus("HOÀN THÀNH", Color.FromRgb(0, 191, 255)); 
                _sb = null; 
                _audioPlayer.Stop();
                EndButtonClicked?.Invoke(this, EventArgs.Empty); 
            };
            SetStatus("ĐANG PHÁT", Color.FromRgb(40, 167, 69));
            _sb.Begin(this, true);
        }

        private void RunMode1()
        {
            RunType1Flow1();
            RunType1Flow2_TH1();
        }

        private void RunMode2()
        {
            RunType1Flow1();
            RunType1Flow2_TH2();
        }

        private void RunMode3()
        {
            RunType2();
        }

        private void RunType1Flow1()
        {
            double time = 0;
            Brush red = Brushes.Red;

            // Step 1: path_365_y1_y3 -> light_y1_y3
            AddFlowAnimation(_sb, path_365_y1_y3, time * durationFactor, 1.0 * durationFactor, red);
            AddLightAnimation(_sb, (time + 1.0) * durationFactor, light_y1_y3);
            time += 1.2;

            // Step 2: path_365_tp2 -> light_tp2
            AddFlowAnimation(_sb, path_365_tp2, time * durationFactor, 1.0 * durationFactor, red);
            AddLightAnimation(_sb, (time + 1.0) * durationFactor, light_tp2);
            time += 1.2;

            // Step 3: path_to_tp3_tp5 (1.5s)
            AddFlowAnimation(_sb, path_to_tp3_tp5, time * durationFactor, 1.5 * durationFactor, red);
            // path_365_y5 starts at intersection (X=218). Dist: 218-80=138. Total: 160. Delay: 1.5 * (138/160) = 1.3s
            AddFlowAnimation(_sb, path_365_y5, (time + 1.3) * durationFactor, 1.0 * durationFactor, red);
            AddLightAnimation(_sb, (time + 2.3) * durationFactor, light_y5);
            AddLightAnimation(_sb, (time + 1.5) * durationFactor, light_tp3_tp5);
            time += 2.3;

            // Step 4: path_195_y5 -> light_y5
            AddFlowAnimation(_sb, path_195_y5, time * durationFactor, 1.5 * durationFactor, red);
            time += 1.5;

            // Step 5: Simultaneous
            double step5Time = time;
            // path_tp3_tp5_195 (1.0s) starts first
            AddFlowAnimation(_sb, path_tp3_tp5_195, step5Time * durationFactor, 1.0 * durationFactor, red);
            
            // path_tp3_tp5_y5 starts when 195 hits X=180. Delay: (180-112)/198 * 1.0 = 0.34s
            double y5Delay = 0.34;
            AddFlowAnimation(_sb, path_tp3_tp5_y5, (step5Time + y5Delay) * durationFactor, 1.0 * durationFactor, red);
            AddLightAnimation(_sb, (step5Time + y5Delay + 1.0) * durationFactor, light_y5);
            
            // path_tp3_tp5_cy3 starts when y5 hits Y=473 intersection? No, original prompt said "when y5 starts to run" (or intersection)
            // matching intersection point on y5: (180,672) to (180,600) = 72 units. Delay: 72/186 * 1.0 = 0.39s from y5 start
            double cy3Delay = y5Delay + 0.39;
            AddFlowAnimation(_sb, path_tp3_tp5_cy3, (step5Time + cy3Delay) * durationFactor, 1.2 * durationFactor, red);
            AddLightAnimation(_sb, (step5Time + cy3Delay + 1.2) * durationFactor, light_cy3);
        }

        private void RunType1Flow2_TH1()
        {
            double time = 8.0; 
            Brush blue = Brushes.DeepSkyBlue;

            // Step 1: path_365yy_cy3 -> light_cy3
            AddFlowAnimation(_sb, path_365yy_cy3, time * durationFactor, 1.0 * durationFactor, blue);
            time += 1.0;
            AddLightAnimation(_sb, time * durationFactor, light_cy3);

            // Step 2: cy3 -> 36502 and y5
            AddFlowAnimation(_sb, path_cy3_36502, time * durationFactor, 1.0 * durationFactor, blue);
            AddFlowAnimation(_sb, path_cy3_y5, time * durationFactor, 1.2 * durationFactor, blue);
            AddLightAnimation(_sb, (time + 1.2) * durationFactor, light_y5);
            time += 1.3; // Sequential step for luong 2

            // Step 3: 195_y5 (blue) and r4979_y5
            AddFlowAnimation(_sb, path_195_y5, time * durationFactor, 1.5 * durationFactor, blue);
            AddFlowAnimation(_sb, path_r4979_y5, time * durationFactor, 1.5 * durationFactor, blue);
            AddLightAnimation(_sb, (time + 1.5) * durationFactor, light_y5);
            time += 1.5;

            // Step 4: sequence
            AddFlowAnimation(_sb, path_y5_y1y3, time * durationFactor, 1.2 * durationFactor, blue);
            time += 1.2;
            AddLightAnimation(_sb, time * durationFactor, light_y1_y3);
            AddFlowAnimation(_sb, path_y1_y3_tp1, time * durationFactor, 1.0 * durationFactor, blue);
            time += 1.0;
            AddLightAnimation(_sb, time * durationFactor, light_tp1);
            AddFlowAnimation(_sb, path_tp1_c1_c24, time * durationFactor, 1.0 * durationFactor, blue);
            time += 1.0;
            AddLightAnimation(_sb, time * durationFactor, light_c1_c24);
            
            AddFlowAnimation(_sb, path_c1_c24, time * durationFactor, 1.0 * durationFactor, blue, false);
            AddFlowAnimation(_sb, path_c1_c24_195, (time + 1.0) * durationFactor, 0.8 * durationFactor, blue);
            AddLightAnimation(_sb, (time + 1.8) * durationFactor, light_195);
            AddFlowAnimation(_sb, path_c1_c24_pp, (time + 1.0) * durationFactor, 0.8 * durationFactor, blue);
            AddLightAnimation(_sb, (time + 1.8) * durationFactor, light_pp1_pp2_pp3);
            AddFlowAnimation(_sb, path_c1_c24_r49_r79, (time + 1.0) * durationFactor, 0.8 * durationFactor, blue);
            AddLightAnimation(_sb, (time + 1.8) * durationFactor, light_r49_r79);
        }

        private void RunType1Flow2_TH2()
        {
            double time = 8.0;
            Brush purple = Brushes.Purple;
            Brush red = Brushes.Red;

            // Step 1 & 2: Purple
            AddFlowAnimation(_sb, path_365yy_cy3, time * durationFactor, 1.0 * durationFactor, purple);
            AddLightAnimation(_sb, (time + 1.0) * durationFactor, light_cy3);
            time += 1.0;

            AddFlowAnimation(_sb, path_cy3_36502, time * durationFactor, 1.0 * durationFactor, purple);
            AddFlowAnimation(_sb, path_cy3_y5, time * durationFactor, 1.2 * durationFactor, purple);
            AddLightAnimation(_sb, (time + 1.2) * durationFactor, light_y5);
            time += 1.3; // Sequential step for luong 2

            // Step 3: 195_y5 (purple) and path_r4979_y5
            AddFlowAnimation(_sb, path_195_y5, time * durationFactor, 1.5 * durationFactor, purple);
            AddFlowAnimation(_sb, path_r4979_y5, time * durationFactor, 1.5 * durationFactor, purple);
            AddLightAnimation(_sb, (time + 1.5) * durationFactor, light_y5);
            time += 1.5;

            // Step 4: Purple y5_y1y3
            AddFlowAnimation(_sb, path_y5_y1y3, time * durationFactor, 1.2 * durationFactor, purple);
            time += 1.2;

            // Step 5: Red paths
            double step5Time = time;
            AddFlowAnimation(_sb, path_365_y1_y3, step5Time * durationFactor, 1.0 * durationFactor, red);
            AddLightAnimation(_sb, (step5Time + 1.0) * durationFactor, light_y1_y3);
            AddFlowAnimation(_sb, path_365_tp2, step5Time * durationFactor, 1.0 * durationFactor, red);
            AddLightAnimation(_sb, (step5Time + 1.0) * durationFactor, light_tp2);

            // Step 6: Mixed
            AddFlowAnimation(_sb, path_tp2_tp1, (step5Time + 1.0) * durationFactor, 1.0 * durationFactor, red);
            AddFlowAnimation(_sb, path_y1_y3_tp1, (step5Time + 1.0) * durationFactor, 1.0 * durationFactor, purple);
            AddLightAnimation(_sb, (step5Time + 2.0) * durationFactor, light_tp1);
            time = step5Time + 2.0;

            // Step 7: Purple
            AddFlowAnimation(_sb, path_tp1_c1_c24, time * durationFactor, 1.0 * durationFactor, purple);
            time += 1.0;
            AddLightAnimation(_sb, time * durationFactor, light_c1_c24);
            
            AddFlowAnimation(_sb, path_c1_c24, time * durationFactor, 1.0 * durationFactor, purple, false);
            AddFlowAnimation(_sb, path_c1_c24_195, (time + 1.0) * durationFactor, 0.8 * durationFactor, purple);
            AddLightAnimation(_sb, (time + 1.8) * durationFactor, light_195);
            AddFlowAnimation(_sb, path_c1_c24_pp, (time + 1.0) * durationFactor, 0.8 * durationFactor, purple);
            AddLightAnimation(_sb, (time + 1.8) * durationFactor, light_pp1_pp2_pp3);
            AddFlowAnimation(_sb, path_c1_c24_r49_r79, (time + 1.0) * durationFactor, 0.8 * durationFactor, purple);
            AddLightAnimation(_sb, (time + 1.8) * durationFactor, light_r49_r79);
        }

        private void RunType2()
        {
            double time = 0;
            Brush yellow = Brushes.Yellow;

            // Step 1: cy3 -> 36502
            AddLightAnimation(_sb, time * durationFactor, light_cy3);
            AddFlowAnimation(_sb, path_cy3_36502, time * durationFactor, 1.0 * durationFactor, yellow);
            time += 1.0;

            // Step 2: r111 -> cy3
            AddFlowAnimation(_sb, path_r111, time * durationFactor, 1.0 * durationFactor, yellow);
            AddLightAnimation(_sb, (time + 1.0) * durationFactor, light_r111);
            AddFlowAnimation(_sb, path_r111_cy3, (time + 1.0) * durationFactor, 1.2 * durationFactor, yellow);
            AddLightAnimation(_sb, (time + 2.2) * durationFactor, light_cy3);
            time += 2.2;

            // Step 3: r49_r79 -> cy3
            AddLightAnimation(_sb, time * durationFactor, light_r49_r79);
            AddFlowAnimation(_sb, path_r4979_cy3, time * durationFactor, 1.2 * durationFactor, yellow);
            AddLightAnimation(_sb, (time + 1.2) * durationFactor, light_cy3);
            time += 1.2;

            // Step 4: cy3 -> y5
            AddFlowAnimation(_sb, path_cy3_y5, time * durationFactor, 1.2 * durationFactor, yellow);
            AddLightAnimation(_sb, (time + 1.2) * durationFactor, light_y5);
            time += 1.2;

            // Step 5: r1 -> 365 and cy3
            AddFlowAnimation(_sb, path_r1, time * durationFactor, 1.0 * durationFactor, yellow);
            AddLightAnimation(_sb, (time + 1.0) * durationFactor, light_r1);
            AddFlowAnimation(_sb, path_r1_365, (time + 1.0) * durationFactor, 1.0 * durationFactor, yellow);
            AddFlowAnimation(_sb, path_r1_cy3, (time + 1.0) * durationFactor, 1.2 * durationFactor, yellow);
            AddLightAnimation(_sb, (time + 2.2) * durationFactor, light_cy3);
        }

        public void btnPause_Click(object sender, RoutedEventArgs e)
        {
            if (_sb == null) return;
            if (!_isPaused)
            {
                _sb.Pause(this);
                _audioPlayer.Pause();
                _isPaused = true;
                SetStatus("TẠM DỪNG", Color.FromRgb(255, 193, 7));
            }
            else
            {
                _sb.Resume(this);
                _audioPlayer.Play();
                _isPaused = false;
                SetStatus("ĐANG PHÁT", Color.FromRgb(40, 167, 69));
            }
        }

        public void btnStop_Click(object sender, RoutedEventArgs e)
        {
            if (_sb != null)
            {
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
