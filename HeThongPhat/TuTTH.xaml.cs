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
                nhipTim_TongHopRaKhoKuechDai, nhipTim_TongHopRaNgoaiSai,
                nhipTim_Sync_Dist, nhipTim_Recv_Dist, nhipTim_fr_Dist, 
                nhipTim_Out_fr1, nhipTim_Out_fn1, nhipTim_Out_fr3, nhipTim_Out_fn3,
                nhipTim_Out_fr5, nhipTim_Out_fn5, nhipTim_Out_fr7, nhipTim_Out_fn7,
                nhipTim_K1_Internal, nhipTim_K1_Internal_2
            };
            UIElement[] lights =
            {
                light_B28, light_fx32, light_Y01, light_Khoi_BienDoi354, 
                light_Kenh1, light_Kenh2, light_Kenh3, light_Kenh4,
                light_K2_354BB11M, light_K2_354BB03M, 
                light_K3_354BB13M, light_K3_354BB05M, 
                light_K4_354BB15M, light_K3_354BB07M,
                light_K1_354BB09M, light_Y01_K1, light_K1_chia, 
                light_K1_Triangle, light_K1_Mixer, light_K1_354BB01M,
                light_BoCong_IZBB07
            };
            //UIElement[] texts =
            //{
            //    txt_KhoiTao_DaoDong, txt_Khoi_BienDoi354,
            //    txt_Kenh1, txt_Kenh2, txt_Kenh3, txt_Kenh4,
            //    txt_BoCong_IZBB07
            //};

            foreach (var e in pulses) e.Opacity = 0;
            foreach (var e in lights) e.Opacity = 0;
           // foreach (var e in texts)  e.Opacity = 0;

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
            if (_sb != null && _isPaused)
            {
                _sb.Resume(this);
                _isPaused = false;
                SetStatus("ĐANG PHÁT", Color.FromRgb(40, 167, 69));
                return;
            }

            if (_sb != null && !_isPaused) return;

            ResetAll();
            _sb       = new Storyboard();
            _isPaused = false;
            double time = 0;

            //double time = 0;

            // =========================
            // PHASE 1 — KHỞI TẠO NGUỒN ĐỒNG BỘ
            // =========================
            
            // Branch 1: path_28_to_01 starts
            AddLightAnimation(_sb, time, light_B28, new Grid());
            AddPulseAnimation(_sb, nhipTim_DaoDongCoSo, path_28_to_01, time, 2.5);
            
            // Branch 2: path_maythu starts simultaneously
            AddPulseAnimation(_sb, nhipTim_Recv_Dist, path_maythu, time, 10.0);

            // Staggered starts for branches: triggered as the path_maythu pulse passes junctions
            AddPulseAnimation(_sb, nhipTim_Out_fn7, path_maythu_to_pk4, time + 3.2, 4.0);
            AddPulseAnimation(_sb, nhipTim_Out_fn5, path_maythu_to_pk3, time + 5.7, 4.0);
            AddPulseAnimation(_sb, nhipTim_Out_fn3, path_maythu_to_pk2, time + 7.9, 4.0);
            AddPulseAnimation(_sb, nhipTim_Recv_Dist, path_maythu_to_pk1, time + 10.0, 4.0);

            time += 2.5; // Signal reach light_fx32
            AddLightAnimation(_sb, time, light_fx32, new Grid());
            AddPulseAnimation(_sb, nhipTim_DongBo, path_fx32_to_y01, time, 5.0);

            time += 5.0; // Signal reach light_Y01 (Total: 7.5s)
            AddLightAnimation(_sb, time, light_Y01, new Grid());
            time += 0.8;
            AddLightAnimation(_sb, time, light_Khoi_BienDoi354, new Grid());

            double splitTime = time + 1.0; // 4 fr paths and 4 canal signal paths start (Total: 9.3s)
            
            // Simultaneous fr distribution (using dedicated pulse objects for each path)
            AddPulseAnimation(_sb, nhipTim_Out_fr1, path_fr1, splitTime, 3.5);
            AddPulseAnimation(_sb, nhipTim_Out_fr3, path_fr3, splitTime, 3.5);
            AddPulseAnimation(_sb, nhipTim_Out_fr5, path_fr5, splitTime, 3.5);
            AddPulseAnimation(_sb, nhipTim_fr_Dist, path_fr7, splitTime, 3.5);

            // Simultaneous Sync distribution (using dedicated pulse objects for each path)
            AddPulseAnimation(_sb, nhipTim_PhanKenh1, path_365yy02_to_pk1, splitTime, 3.5);
            AddPulseAnimation(_sb, nhipTim_PhanKenh2, path_365yy02_to_pk2, splitTime, 3.5);
            AddPulseAnimation(_sb, nhipTim_PhanKenh3, path_365yy02_to_pk3, splitTime, 3.5);
            AddPulseAnimation(_sb, nhipTim_Sync_Dist, path_365yy02_to_pk4, splitTime, 3.5);

            time = splitTime + 3.5; // Signals arrive at channels (Total: 12.8s)

            // =========================
            // PHASE 2 — KÍCH HOẠT CÁC PHÂN KÊNH
            // =========================
            AddLightAnimation(_sb, time, light_Kenh1, new Grid());
            AddLightAnimation(_sb, time, light_Kenh2, new Grid());
            AddLightAnimation(_sb, time, light_Kenh3, new Grid());
            AddLightAnimation(_sb, time, light_Kenh4, new Grid());

            double subUnitsTime = time + 1.0;
            // PK2 sub units
            AddLightAnimation(_sb, subUnitsTime, light_K2_354BB11M, new Grid());
            AddLightAnimation(_sb, subUnitsTime, light_K2_354BB03M, new Grid());
            // PK3 sub units
            AddLightAnimation(_sb, subUnitsTime, light_K3_354BB13M, new Grid());
            AddLightAnimation(_sb, subUnitsTime, light_K3_354BB05M, new Grid());
            // PK4 sub units
            AddLightAnimation(_sb, subUnitsTime, light_K4_354BB15M, new Grid());
            AddLightAnimation(_sb, subUnitsTime, light_K3_354BB07M, new Grid());

            // =========================
            // PHASE 3 — XỬ LÝ CHI TIẾT PHÂN KÊNH 1
            // =========================
            double k1StartTime = time + 1.2;
            double mixerArriveTime = k1StartTime + 6.0; // Slower convergence target

            // Nhánh A — TỪ light_K1_354BB09M
            AddLightAnimation(_sb, k1StartTime, light_K1_354BB09M, new Grid());
            AddPulseAnimation(_sb, nhipTim_K1_Internal, path_K1_LocToChia, k1StartTime + 0.8, 1.8);
            AddLightAnimation(_sb, k1StartTime + 2.6, light_Y01_K1, new Grid());
            AddLightAnimation(_sb, k1StartTime + 3.5, light_K1_chia, new Grid());
            AddPulseAnimation(_sb, nhipTim_K1_Internal, path_K1_ChiaToMixer, mixerArriveTime - 2.5, 2.5);

            // Nhánh B — TỪ light_K1_Triangle
            AddLightAnimation(_sb, k1StartTime, light_K1_Triangle, new Grid());
            // Branch B arrive at mixerArriveTime
            AddPulseAnimation(_sb, nhipTim_K1_Internal_2, path_K1_Y031ToMixer, mixerArriveTime - 2.0, 2.0);

            time = mixerArriveTime;
            AddLightAnimation(_sb, time, light_K1_Mixer, new Grid());
            time += 0.8;
            AddPulseAnimation(_sb, nhipTim_K1_Internal, path_K1_MixerToLoc, time, 1.8);
            time += 1.8;
            AddLightAnimation(_sb, time, light_K1_354BB01M, new Grid());

            // =========================
            // PHASE 4 — OUTPUT TÍN HIỆU
            // =========================
            time += 1.5;
            // OUTPUT fr
            AddPulseAnimation(_sb, nhipTim_Out_fr1, path_fr1_out, time, 4.5);
            AddPulseAnimation(_sb, nhipTim_Out_fr3, path_fr3_out, time + 0.5, 4.5);
            AddPulseAnimation(_sb, nhipTim_Out_fr5, path_fr5_out, time + 1.0, 4.5);
            AddPulseAnimation(_sb, nhipTim_Out_fr7, path_fr7_out, time + 1.5, 4.5);

            // OUTPUT fn
            AddPulseAnimation(_sb, nhipTim_Out_fn1, path_fn1_out, time, 4.0);
            AddPulseAnimation(_sb, nhipTim_Out_fn3, path_fn3_out, time + 0.5, 4.0);
            AddPulseAnimation(_sb, nhipTim_Out_fn5, path_fn5_out, time + 1.0, 4.0);
            AddPulseAnimation(_sb, nhipTim_Out_fn7, path_fn7_out, time + 1.5, 4.0);

            // =========================
            // PHASE 5 — BỘ CỘNG NGOẠI SAI
            // =========================
            time += 5.5; // fn signals arrive at light_BoCong_IZBB07 (4.0s duration + 1.5s delay)
            AddLightAnimation(_sb, time, light_BoCong_IZBB07, txt_BoCong_IZBB07);
            time += 2.0;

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