using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

namespace HeThongPhat
{
    public partial class Tu354PU06 : UserControl
    {
        public event EventHandler EndButtonClicked;
        private Storyboard _sb;
        private bool _isPaused;
        private const double durationFactor = 2.0; // Slow down simulation speed
        private MediaPlayer _audioPlayer = new MediaPlayer();

        public Tu354PU06()
        {
            InitializeComponent();
            ResetAll();
        }

        private void LoadAudioForMode(int mode)
        {
            try
            {
                string fileName = "";
                if (mode == 0) fileName = "TuNDCA50.MP3";
                else if (mode == 1) fileName = "TuNDCA100.MP3";
                else if (mode == 2) fileName = "TuNDCA_CY3.MP3";

                if (!string.IsNullOrEmpty(fileName))
                {
                    string audioPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources/mp3", fileName);
                    if (System.IO.File.Exists(audioPath))
                    {
                        _audioPlayer.Open(new Uri(audioPath));
                    }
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

            int mode = cbMode.SelectedIndex;
            LoadAudioForMode(mode);

            ResetAll();
            _audioPlayer.Stop();
            _audioPlayer.Play();

            _sb = new Storyboard();
            _isPaused = false;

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
            double time = 7.0; // 0s - 7s : Dừng hình
            Brush red = Brushes.Red;

            // 7s -> 18s: Step 1: path_365_y1_y3 -> light_y1_y3 and Step 2: path_365_tp2 -> light_tp2
            AddFlowAnimation(_sb, path_365_y1_y3, time, 11.0, red);
            AddLightAnimation(_sb, time + 11.0, light_y1_y3);
            
            AddFlowAnimation(_sb, path_365_tp2, time, 11.0, red);
            AddLightAnimation(_sb, time + 11.0, light_tp2);
            
            time = 18.0;

            // 18s -> 30s : Step 3 và Step 4
            // path_to_tp3_tp5 chạy toàn tiến trình 12s
            AddFlowAnimation(_sb, path_to_tp3_tp5, time, 12.0, red);
            
            // path_365_y5 bắt đầu sau 9s (dựa theo tỉ lệ giao nhau tương đối trong vòng 12s)
            AddFlowAnimation(_sb, path_365_y5, time + 9.0, 4.0, red);
            AddLightAnimation(_sb, time + 12.0, light_y5);
            AddLightAnimation(_sb, time + 12.0, light_tp3_tp5);
            
            // path_195_y5 -> light_y5
            AddFlowAnimation(_sb, path_195_y5, time, 12.0, red);

            time = 30.0;
            // 30s -> 38s : Căn chỉnh giao nhau (base 8s duration)
            AddFlowAnimation(_sb, path_tp3_tp5_195, time, 8.0, red);
            
            // path_tp3_tp5_y5 starts when 195 hits X=180. Delay: (180-112)/198 * 8.0 = 2.75s
            double y5Delay = 2.75;
            AddFlowAnimation(_sb, path_tp3_tp5_y5, time + y5Delay, 8.0, red);
            AddLightAnimation(_sb, time + y5Delay + 8.0, light_y5);
            
            // path_tp3_tp5_cy3 starts after y5 intersects. 72/186 * 8.0 = 3.10s
            double cy3Delay = y5Delay + 3.10;
            AddFlowAnimation(_sb, path_tp3_tp5_cy3, time + cy3Delay, 8.0, red);
            AddLightAnimation(_sb, time + cy3Delay + 8.0, light_cy3);

            // 38s -> 1p10s: Dừng hình (Hệ thống không chạy thêm object mới trong khoảng này)
        }

        private void RunType1Flow2_TH1()
        {
            double startTime = 70.0; // Chạy sau khi Flow1 kết thúc (1p10s = 70s)
            double time = startTime + 12.0 + 2.0; // 0 -> 12s : Dừng hình
            Brush blue = Brushes.DeepSkyBlue;

            // 12s -> 19s : Step 1: path_365yy_cy3 -> light_cy3
            AddFlowAnimation(_sb, path_365yy_cy3, time, 7.0, blue);
            AddLightAnimation(_sb, time + 7.0, light_cy3);

            time = startTime + 19.0 + 1.0;
            // 19s -> 29s : Step 2: cy3 -> 36502
            AddFlowAnimation(_sb, path_cy3_36502, time, 10.0, blue);

            time = startTime + 42.0 + 1.0; // 29s -> 42s : Dừng hình
            // 42s -> 51s : cy3 -> y5
            AddFlowAnimation(_sb, path_cy3_y5, time, 9.0, blue);
            AddLightAnimation(_sb, time + 9.0, light_y5);

            time = startTime + 57.0 + 1.0; // 51s -> 57s : Dừng hình
            // 57s -> 1p11s (71s) : Step 3: 195_y5 (blue) and r4979_y5
            AddFlowAnimation(_sb, path_195_y5, time, 14.0, blue);
            AddFlowAnimation(_sb, path_r4979_y5, time, 14.0, blue);
            AddLightAnimation(_sb, time + 14.0, light_y5);

            time = startTime + 99.0 + 1.0; // 1p11s -> 1p39s (99s) : Dừng hình
            // 1p39s -> 1p54s (114s) : path_y5_y1y3
            AddFlowAnimation(_sb, path_y5_y1y3, time, 15.0, blue);
            AddLightAnimation(_sb, time + 15.0, light_y1_y3);

            time = startTime + 114.0 + 1.0;
            // 1p54s -> 1p58s (118s) : path_y1_y3_tp1
            AddFlowAnimation(_sb, path_y1_y3_tp1, time, 4.0, blue);
            AddLightAnimation(_sb, time + 4.0, light_tp1);

            time = startTime + 118.0;
            // 1p58s -> 2p4s (124s) : path_tp1_c1_c24
            AddFlowAnimation(_sb, path_tp1_c1_c24, time, 6.0, blue);
            AddLightAnimation(_sb, time + 6.0, light_c1_c24);

            time = startTime + 124.0;
            // 2p4s -> 2p20s (140s) : Đoạn còn lại (tổng 16s chia làm 2 phase)
            AddFlowAnimation(_sb, path_c1_c24, time, 8.0, blue, false);
            
            AddFlowAnimation(_sb, path_c1_c24_195, time + 8.0, 8.0, blue);
            AddLightAnimation(_sb, time + 16.0, light_195);
            
            AddFlowAnimation(_sb, path_c1_c24_pp, time + 8.0, 8.0, blue);
            AddLightAnimation(_sb, time + 16.0, light_pp1_pp2_pp3);
            
            AddFlowAnimation(_sb, path_c1_c24_r49_r79, time + 8.0, 8.0, blue);
            AddLightAnimation(_sb, time + 16.0, light_r49_r79);
        }

        private void RunType1Flow2_TH2()
        {
            double startTime = 70.0; // Chạy sau khi Flow1 kết thúc (1p10s = 70s)
            double time = startTime + 12.0 + 2.0; // 0 -> 12s : Dừng hình
            Brush purple = Brushes.Purple;
            Brush red = Brushes.Red;

            // 12s -> 19s : Step 1: path_365yy_cy3 -> light_cy3
            AddFlowAnimation(_sb, path_365yy_cy3, time, 7.0, purple);
            AddLightAnimation(_sb, time + 7.0, light_cy3);

            time = startTime + 19.0;
            // 19s -> 29s : Step 2: cy3 -> 36502
            AddFlowAnimation(_sb, path_cy3_36502, time, 10.0, purple);

            time = startTime + 42.0 + 2.0; // 29s -> 42s : Dừng hình
            // 42s -> 51s : cy3 -> y5
            AddFlowAnimation(_sb, path_cy3_y5, time, 9.0, purple);
            AddLightAnimation(_sb, time + 9.0, light_y5);

            time = startTime + 57.0 + 0.5; // 51s -> 57s : Dừng hình
            // 57s -> 1p11s (71s) : Step 3: 195_y5 and path_r4979_y5
            AddFlowAnimation(_sb, path_195_y5, time, 14.0, purple);
            AddFlowAnimation(_sb, path_r4979_y5, time, 14.0, purple);
            AddLightAnimation(_sb, time + 14.0, light_y5);

            time = startTime + 99.0 + 0.5; // 1p11s -> 1p39s (99s): Dừng hình
            // 1p39s -> 1p54s (114s) : path_y5_y1y3
            AddFlowAnimation(_sb, path_y5_y1y3, time, 15.0, purple);

            time = startTime + 114.0 + 0.5;
            // Step 5: Red paths (Chạy song song 2s)
            AddFlowAnimation(_sb, path_365_y1_y3, time, 2.0, red);
            AddLightAnimation(_sb, time + 2.0, light_y1_y3);
            AddFlowAnimation(_sb, path_365_tp2, time, 2.0, red);
            AddLightAnimation(_sb, time + 2.0, light_tp2);

            // Step 6: Mixed (Chạy song song 2s, đến 118s hoàn thành)
            AddFlowAnimation(_sb, path_tp2_tp1, time + 2.0, 2.0, red);
            AddFlowAnimation(_sb, path_y1_y3_tp1, time + 2.0, 2.0, purple);
            AddLightAnimation(_sb, time + 4.0, light_tp1);

            time = startTime + 118.0 + 0.5;
            // Step 7: Purple (118s -> 124s)
            AddFlowAnimation(_sb, path_tp1_c1_c24, time, 6.0, purple);
            AddLightAnimation(_sb, time + 6.0, light_c1_c24);
            
            time = startTime + 124.0 + 0.5;
            // 124s -> 140s : Đoạn còn lại (tổng 16s chia làm 2 phase)
            AddFlowAnimation(_sb, path_c1_c24, time, 8.0, purple, false);
            
            AddFlowAnimation(_sb, path_c1_c24_195, time + 8.0, 8.0, purple);
            AddLightAnimation(_sb, time + 16.0, light_195);
            
            AddFlowAnimation(_sb, path_c1_c24_pp, time + 8.0, 8.0, purple);
            AddLightAnimation(_sb, time + 16.0, light_pp1_pp2_pp3);
            
            AddFlowAnimation(_sb, path_c1_c24_r49_r79, time + 8.0, 8.0, purple);
            AddLightAnimation(_sb, time + 16.0, light_r49_r79);
        }

        private void RunType2()
        {
            double time = 0;
            Brush yellow = Brushes.Yellow;

            // 0S -> 16S: STEP 1
            AddLightAnimation(_sb, time, light_cy3);
            AddFlowAnimation(_sb, path_cy3_36502, time, 16.0, yellow);

            // 16S -> 30S: STEP 2 -> 3 -> 4
            time = 16.0;

            // Step 2: r111 -> cy3
            AddFlowAnimation(_sb, path_r111, time, 3.1, yellow);
            AddLightAnimation(_sb, time + 3.1, light_r111);
            AddFlowAnimation(_sb, path_r111_cy3, time + 3.1, 3.5, yellow);
            AddLightAnimation(_sb, time + 6.6, light_cy3);
            time += 6.6;

            // Step 3: r49_r79 -> cy3
            AddLightAnimation(_sb, time, light_r49_r79);
            AddFlowAnimation(_sb, path_r4979_cy3, time, 3.7, yellow);
            AddLightAnimation(_sb, time + 3.7, light_cy3);
            time += 3.7;

            // Step 4: cy3 -> y5
            AddFlowAnimation(_sb, path_cy3_y5, time, 3.7, yellow);
            AddLightAnimation(_sb, time + 3.7, light_y5);
            time += 3.7;

            // 30S -> 47S: STEP 5
            time = 30.0;
            
            // Step 5: r1 -> 365 and cy3
            AddFlowAnimation(_sb, path_r1, time, 8.2, yellow);
            AddLightAnimation(_sb, time + 8.2, light_r1);
            AddFlowAnimation(_sb, path_r1_365, time + 8.2, 8.2, yellow);
            AddFlowAnimation(_sb, path_r1_cy3, time + 8.2, 8.8, yellow);
            AddLightAnimation(_sb, time + 17.0, light_cy3);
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
