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
    /// Interaction logic for Tu354PU07.xaml
    /// </summary>
    public partial class Tu354PU07 : UserControl
    {
        public event EventHandler EndButtonClicked;
        private Storyboard _sb;
        private bool _isPaused;
        private MediaPlayer _audioPlayer = new MediaPlayer();

        public Tu354PU07()
        {
            InitializeComponent();
            ResetAll();
            InitializeAudio();
        }

        private void InitializeAudio()
        {
            try
            {
                string audioPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources/mp3/TuKDSB.MP3");
                if (System.IO.File.Exists(audioPath))
                {
                    _audioPlayer.Open(new Uri(audioPath));
                }
            }
            catch { }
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
            UIElement[] lights = { 
                light_A11, light_A12, light_W1, light_W2, light_W4, light_W3, light_194B02, light_188,
                light_A2, light_A8, light_K3, light_M11, light_Tao12V, light_A1, light_A6, light_A9, light_A13
            };

            UIElement[] pulses = {
                nhipTim_RF_Main, nhipTim_RF_130, nhipTim_RF_W3, nhipTim_RF_188, nhipTim_188_end
            };

            foreach (var p in _activePaths.Values) p.Opacity = 0;
            foreach (var a in _arrowHeads.Values) a.Opacity = 0;
            foreach (var e in lights) e.Opacity = 0;
            foreach (var p in pulses) p.Opacity = 0;
            txt_f17.Opacity = 0;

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
                    StrokeThickness = basePath.StrokeThickness + 0.5,
                    StrokeStartLineCap = PenLineCap.Round,
                    StrokeEndLineCap = PenLineCap.Flat,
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
                    Data = Geometry.Parse("M -14,-7 L 3,0 L -14,7 Z"),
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

        private void AddLightAnimation(Storyboard sb, double startTime, UIElement lightLayer)
        {
            var bgAnim = new DoubleAnimation(0, 0.7, TimeSpan.FromSeconds(0.4)) { BeginTime = TimeSpan.FromSeconds(startTime) };
            Storyboard.SetTarget(bgAnim, lightLayer);
            Storyboard.SetTargetProperty(bgAnim, new PropertyPath("Opacity"));
            sb.Children.Add(bgAnim);
        }

        private void AddPulseAnimation(Storyboard sb, Path pulse, Path linePath, double startTime, double duration)
        {
            var route = PathGeometry.CreateFromGeometry(linePath.Data);
            if (!(pulse.RenderTransform is MatrixTransform))
                pulse.RenderTransform = new MatrixTransform();

            var fadeIn = new DoubleAnimation(0, 1, TimeSpan.FromSeconds(0.1)) { BeginTime = TimeSpan.FromSeconds(startTime) };
            Storyboard.SetTarget(fadeIn, pulse);
            Storyboard.SetTargetProperty(fadeIn, new PropertyPath("Opacity"));
            sb.Children.Add(fadeIn);

            var moveAnim = new MatrixAnimationUsingPath
            {
                PathGeometry = route,
                Duration = TimeSpan.FromSeconds(duration),
                BeginTime = TimeSpan.FromSeconds(startTime),
                DoesRotateWithTangent = true
            };
            Storyboard.SetTarget(moveAnim, pulse);
            Storyboard.SetTargetProperty(moveAnim, new PropertyPath("RenderTransform.Matrix"));
            sb.Children.Add(moveAnim);

            var fadeOut = new DoubleAnimation(1, 0, TimeSpan.FromSeconds(0.1)) { BeginTime = TimeSpan.FromSeconds(startTime + duration - 0.1) };
            Storyboard.SetTarget(fadeOut, pulse);
            Storyboard.SetTargetProperty(fadeOut, new PropertyPath("Opacity"));
            sb.Children.Add(fadeOut);
        }

        private void AddLabelAnimation(Storyboard sb, UIElement label, Path linePath, double startTime, double duration)
        {
            var route = PathGeometry.CreateFromGeometry(linePath.Data);
            if (!(label.RenderTransform is MatrixTransform))
                label.RenderTransform = new MatrixTransform();

            var fadeIn = new DoubleAnimation(0, 1, TimeSpan.FromSeconds(0.1)) { BeginTime = TimeSpan.FromSeconds(startTime) };
            Storyboard.SetTarget(fadeIn, label);
            Storyboard.SetTargetProperty(fadeIn, new PropertyPath("Opacity"));
            sb.Children.Add(fadeIn);

            var moveAnim = new MatrixAnimationUsingPath
            {
                PathGeometry = route,
                Duration = TimeSpan.FromSeconds(duration),
                BeginTime = TimeSpan.FromSeconds(startTime),
                DoesRotateWithTangent = true
            };
            Storyboard.SetTarget(moveAnim, label);
            Storyboard.SetTargetProperty(moveAnim, new PropertyPath("RenderTransform.Matrix"));
            sb.Children.Add(moveAnim);

            var fadeOut = new DoubleAnimation(1, 0, TimeSpan.FromSeconds(0.1)) { BeginTime = TimeSpan.FromSeconds(startTime + duration - 0.1) };
            Storyboard.SetTarget(fadeOut, label);
            Storyboard.SetTargetProperty(fadeOut, new PropertyPath("Opacity"));
            sb.Children.Add(fadeOut);
        }

        private void btnStart_Click(object sender, RoutedEventArgs e)
        {
            if (_sb != null && _isPaused) {
                _sb.Resume(this);
                _audioPlayer.Play();
                _isPaused = false;
                SetStatus("ĐANG PHÁT", Color.FromRgb(40, 167,  69));
                return;
            }
            if (_sb != null && !_isPaused) return;

            ResetAll();
            _audioPlayer.Stop();
            _audioPlayer.Play();
            _sb = new Storyboard();
            _isPaused = false;
            double time = 0;

            time += 5.2; // Stop 5.2s
            // DC Flows

            //Phase 1 : 15s
            AddFlowAnimation(_sb, path_to_A2, time, 15.0);
            AddLightAnimation(_sb, time + 15.0, light_A2);


            AddFlowAnimation(_sb, path_to_A8, time, 15.0);
            AddFlowAnimation(_sb, path_to_A8_27V, time, 15.0);
            AddLightAnimation(_sb, time + 15.0, light_A8);

            AddFlowAnimation(_sb, path_to_A13_A9, time, 10.0);
            AddFlowAnimation(_sb, path_to_A9, time + 10, 5);
            AddFlowAnimation(_sb, path_to_A13, time + 10, 5);
            AddLightAnimation(_sb, time + 15, light_A9);
            AddLightAnimation(_sb, time + 15, light_A13);


            //Phase 2 : 28s
            time += 15.2;
            AddFlowAnimation(_sb, path_A2_K3, time, 8.0);
            AddLightAnimation(_sb, time + 8, light_K3);

            AddFlowAnimation(_sb, path_A8_A1, time, 6.0);
            AddLightAnimation(_sb, time + 6, light_A1);
            AddFlowAnimation(_sb, path_A8_Junction_A6, time + 2, 4);
            AddLightAnimation(_sb, time + 6, light_A6);

            AddFlowAnimation(_sb, path_A8_K3, time, 8.0);
            AddFlowAnimation(_sb, path_A6_K3, time + 6, 7.0);

            //Phase 3 : to M11 - A11 - 37s
            time += 12.2;
            AddFlowAnimation(_sb, path_K3_M11, time, 5.0);
            AddLightAnimation(_sb, time + 5, light_M11);
            AddFlowAnimation(_sb, path_M11_A11, time + 5, 17.0);

            AddFlowAnimation(_sb, path_K3_A11, time , 37.0);

            AddFlowAnimation(_sb, path_A1_150V, time , 37.0);
            AddFlowAnimation(_sb, path_A6_48V, time , 37.0);

            AddFlowAnimation(_sb, path_A6_Tao12V, time, 10.0);
            AddLightAnimation(_sb, time + 10, light_Tao12V);
            AddFlowAnimation(_sb, path_Tao12V_A11, time + 10, 27.0);

            // Dừng 3s
            time += 40 + 2;
            //Phase 4 : 
            double rfStart = time;

            // 132 to A11 : 7s

            AddPulseAnimation(_sb, nhipTim_RF_Main, path_132, rfStart, 7.0);
            AddLabelAnimation(_sb, txt_f17, path_132, rfStart, 7.0);
            AddLightAnimation(_sb, rfStart + 7.0, light_A11);

            //Dừng hình : 94s
            time += 102;

            rfStart = time;
            // to A12 -> W1 -> W2 : 16s
            
            AddPulseAnimation(_sb, nhipTim_RF_Main, path_A11_A12, rfStart, 5.0);
            AddLabelAnimation(_sb, txt_f17, path_A11_A12, rfStart, 5.0);
            AddLightAnimation(_sb, rfStart + 5.0, light_A12);
            
            AddPulseAnimation(_sb, nhipTim_RF_Main, path_A12_W1, rfStart + 5.0, 5.0);
            AddLabelAnimation(_sb, txt_f17, path_A12_W1, rfStart + 5.0, 5.0);
            AddLightAnimation(_sb, rfStart + 9.0, light_W1);
            rfStart += 9;
            // W1 -> W2 : 5s
            AddPulseAnimation(_sb, nhipTim_RF_Main, path_W1_W2, rfStart, 5.0);
            AddLabelAnimation(_sb, txt_f17, path_W1_W2, rfStart, 5.0);
            AddLightAnimation(_sb, rfStart + 5.0, light_W2);
            
            //Đến W4 : 4s
            rfStart += 5;
            AddPulseAnimation(_sb, nhipTim_RF_Main, path_W2_W4, rfStart, 4.0);
            AddLabelAnimation(_sb, txt_f17, path_W2_W4, rfStart, 4.0);
            AddLightAnimation(_sb, rfStart + 4.0, light_W4);

            rfStart += 4 + 2;
            //Còn lại : 42s
            AddPulseAnimation(_sb, nhipTim_RF_130, path_130, rfStart,42.0);
            AddLabelAnimation(_sb, txt_f17, path_130, rfStart, 42.0);
            
            AddPulseAnimation(_sb, nhipTim_RF_W3, path_W4_W3, rfStart, 20.0);
            AddLightAnimation(_sb, rfStart + 20.0, light_W3);
            
            AddPulseAnimation(_sb, nhipTim_RF_188, path_W4_194AB02, rfStart, 20.0);
            AddLightAnimation(_sb, rfStart + 20.0, light_194B02);
            // Simultaneous branching at W4
            AddPulseAnimation(_sb, nhipTim_RF_188, path_188, rfStart + 20.0, 17.0);
            AddLightAnimation(_sb, rfStart + 37.0, light_188);
            AddPulseAnimation(_sb, nhipTim_188_end, path_188_end, rfStart + 37.0, 20.0);
            
            
            
            

            _sb.Completed += (s, ev) => {
                SetStatus("HOÀN THÀNH", Color.FromRgb(0, 191, 255));
                _sb = null;
                _audioPlayer.Stop();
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
                _audioPlayer.Pause();
                _isPaused = true;
                SetStatus("TẠM DỪNG", Color.FromRgb(253, 126, 20));
            } else {
                _sb.Resume(this);
                _audioPlayer.Play();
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
            _audioPlayer.Stop();
            _isPaused = false;
            ResetAll();
            Window.GetWindow(this)?.Close();
        }


    }
}

