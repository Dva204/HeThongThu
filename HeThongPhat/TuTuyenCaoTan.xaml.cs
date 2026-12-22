using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

namespace HeThongPhat
{
    public partial class TuTuyenCaoTan : UserControl
    {
        public event EventHandler EndButtonClicked;
        private Storyboard _sb;
        private bool _isPaused;
        private MediaPlayer _audioPlayer = new MediaPlayer();

        public TuTuyenCaoTan()
        {
            InitializeComponent();
            ResetAll();
            InitializeAudio();
        }

        private void InitializeAudio()
        {
            try
            {
                string audioPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources/mp3/TuTTH.MP3");
                if (System.IO.File.Exists(audioPath))
                {
                    _audioPlayer.Open(new Uri(audioPath));
                }
            }
            catch { }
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
                nhipTim_fr1, nhipTim_fr3, nhipTim_fr5, nhipTim_fr7,
                nhipTim_Out_fr1, nhipTim_Out_fn1, nhipTim_Out_fr3, nhipTim_Out_fn3,
                nhipTim_Out_fr5, nhipTim_Out_fn5, nhipTim_Out_fr7, nhipTim_Out_fn7,
                nhipTim_K1_Internal, nhipTim_K1_Internal_2,
                nhipTim_K2_Internal, nhipTim_K3_Internal, nhipTim_K4_Internal,
                nhipTim_Yellow, nhipTim_Long, txtF0,
                nhipTim_Recv_pk1, nhipTim_Recv_pk2, nhipTim_Recv_pk3, nhipTim_Recv_pk4,
                nhipTim_Yellow_fn1, nhipTim_Yellow_fn3, nhipTim_Yellow_fn5, nhipTim_Yellow_fn7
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
                light_BoCong_IZBB07, light_365yy02, light_Fu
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
            double     duration,
            bool       rotate = true,
            double?    fadeOutTime = null)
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
                DoesRotateWithTangent = rotate,
                AccelerationRatio     = 0,
                DecelerationRatio     = 0
            };
            Storyboard.SetTarget(matrixAnim, pulse);
            Storyboard.SetTargetProperty(matrixAnim, new PropertyPath("RenderTransform.Matrix"));
            sb.Children.Add(matrixAnim);

            // Fade out
            double actualFadeOutTime = fadeOutTime ?? (startTime + duration - 0.35);
            var fadeOut = new DoubleAnimation(1, 0, TimeSpan.FromSeconds(0.35))
            {
                BeginTime      = TimeSpan.FromSeconds(actualFadeOutTime),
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
                _audioPlayer.Play();
                _isPaused = false;
                SetStatus("ĐANG PHÁT", Color.FromRgb(40, 167, 69));
                return;
            }

            if (_sb != null && !_isPaused) return;

            ResetAll();
            _audioPlayer.Stop();
            _audioPlayer.Play();
            _sb       = new Storyboard();
            _isPaused = false;
            double time = 5.5;

            // ===================================================================================
            // (1) Simultaneous Deep Blue Paths (path_365yy02_to_pk1 to pk4) - Sequential Finish
            // ===================================================================================
            AddLightAnimation(_sb, time, light_365yy02, new Grid());
            // All start together, but complete in order 1,2,3,4
            AddPulseAnimation(_sb, nhipTim_PhanKenh1, path_365yy02_to_pk1, time, 11.0, false);
            AddPulseAnimation(_sb, nhipTim_PhanKenh2, path_365yy02_to_pk2, time, 12.0, false);
            AddPulseAnimation(_sb, nhipTim_PhanKenh3, path_365yy02_to_pk3, time, 13.0, false);
            AddPulseAnimation(_sb, nhipTim_PhanKenh4, path_365yy02_to_pk4, time, 14.0, false);
            
            time += 17.0; // Phase 2 starts when the last path (PK4) completes

            // ===================================================================================
            // (2) Red Paths (path_maythu branching to pk1-pk4) - MUST RUN AFTER (1)
            // ===================================================================================
            time += 0.5; // Small gap after (1)
            AddLightAnimation(_sb, time, light_Fu, new Grid());
            AddPulseAnimation(_sb, nhipTim_Recv_Dist, path_maythu, time, 5.6);
            
            // Staggered branching based on passage (PK4->PK3->PK2->PK1)
            // Toàn bộ cụm này được nén lại chạy trong 7s
            AddPulseAnimation(_sb, nhipTim_Recv_pk4, path_maythu_to_pk4, time + 1.7, 1.4);
            AddPulseAnimation(_sb, nhipTim_Recv_pk3, path_maythu_to_pk3, time + 3.2, 1.4);
            AddPulseAnimation(_sb, nhipTim_Recv_pk2, path_maythu_to_pk2, time + 4.4, 1.4);
            AddPulseAnimation(_sb, nhipTim_Recv_pk1, path_maythu_to_pk1, time + 5.6, 1.4);

            time += 7.0; // Tổng thời gian chạy của cụm này hiện tại là 7s (5.6 + 1.4)

            // ===================================================================================
            // (3) Green phase, Long Pulse with f0, and Bright Red phase
            // ===================================================================================
            time += 4.0 + 2.0; // Khoảng chờ giữa Phase 2 và Phase 3 là 4 giây
            AddLightAnimation(_sb, time, light_B28, new Grid());
            AddPulseAnimation(_sb, nhipTim_DaoDongCoSo, path_28_to_01, time, 16.0);

            time += 31.0 + 2.0;
            AddLightAnimation(_sb, time - 15, light_fx32, new Grid());

            // Long Pulse + f0 Label
            AddPulseAnimation(_sb, nhipTim_Long, path_fx32_to_y01, time, 10.0);
            // Move the f0 text along the same path
            var route = PathGeometry.CreateFromGeometry(path_fx32_to_y01.Data);
            var matrixAnim = new MatrixAnimationUsingPath {
                PathGeometry = route,
                Duration = TimeSpan.FromSeconds(10.0),
                BeginTime = TimeSpan.FromSeconds(time),
                DoesRotateWithTangent = false
            };
            Storyboard.SetTarget(matrixAnim, txtF0);
            Storyboard.SetTargetProperty(matrixAnim, new PropertyPath("RenderTransform.Matrix"));
            _sb.Children.Add(matrixAnim);

            // Fade in/out for f0 label
            var fadeInF0 = new DoubleAnimation(0, 1, TimeSpan.FromSeconds(0.3)) { BeginTime = TimeSpan.FromSeconds(time) };
            Storyboard.SetTarget(fadeInF0, txtF0);
            Storyboard.SetTargetProperty(fadeInF0, new PropertyPath("Opacity"));
            _sb.Children.Add(fadeInF0);

            var fadeOutF0 = new DoubleAnimation(1, 0, TimeSpan.FromSeconds(0.3)) { BeginTime = TimeSpan.FromSeconds(time + 9.7) };
            Storyboard.SetTarget(fadeOutF0, txtF0);
            Storyboard.SetTargetProperty(fadeOutF0, new PropertyPath("Opacity"));
            _sb.Children.Add(fadeOutF0);

            time += 10.0; // Reach light_Y01
            AddLightAnimation(_sb, time, light_Y01, new Grid());
            time += 0.5;
            AddLightAnimation(_sb, time, light_Khoi_BienDoi354, new Grid());
            time += 22.0;

            // Bright Red phase (path_fr1-4)
            double t3_start = time;
            double p5_start_time = t3_start + 46.0 + 38.0 + 4.5 + 17.0; // This evaluates to kanalStart for Phase 5.1

            AddPulseAnimation(_sb, nhipTim_fr1, path_fr1, time, 30.0, true, p5_start_time);
            AddPulseAnimation(_sb, nhipTim_fr3, path_fr3, time, 30.0, true, p5_start_time);
            AddPulseAnimation(_sb, nhipTim_fr5, path_fr5, time, 30.0, true, p5_start_time);
            AddPulseAnimation(_sb, nhipTim_fr7, path_fr7, time, 30.0, true, p5_start_time);
            time += 30.0 + 16.0;

            // ===================================================================================
            // (4) Bright Red Output (path_fr1_out, 3, 5, 7)
            // ===================================================================================
            AddPulseAnimation(_sb, nhipTim_Out_fr1, path_fr1_out, time, 25.0);
            AddPulseAnimation(_sb, nhipTim_Out_fr3, path_fr3_out, time, 25.0);
            AddPulseAnimation(_sb, nhipTim_Out_fr5, path_fr5_out, time, 25.0);
            AddPulseAnimation(_sb, nhipTim_Out_fr7, path_fr7_out, time, 25.0);
            time += 25.0 + 13.0;
            // ===================================================================================
            // (5) Simultaneous K1-K4 
            // ===================================================================================
            // toMixer (Blue Square), MixerToLoc (Red), LocToChia/ChiaToMixer (Red)
            // MUST RUN AFTER (4) finishes (duration 4.0s)
            double kanalStart = time + 4.5 + 2.0;
            AddLightAnimation(_sb, kanalStart, light_Kenh1, new Grid());
            AddLightAnimation(_sb, kanalStart, light_Kenh2, new Grid());
            AddLightAnimation(_sb, kanalStart, light_Kenh3, new Grid());
            AddLightAnimation(_sb, kanalStart, light_Kenh4, new Grid());

            // --- Phase 5.1: To Mixer ---
            // K1 Internals
            kanalStart += 17.0;
            AddLightAnimation(_sb, kanalStart, light_K1_354BB09M, new Grid());
            AddLightAnimation(_sb, kanalStart, light_K1_Triangle, new Grid());
            AddPulseAnimation(_sb, nhipTim_K1_Internal, path_K1_LocToChia, kanalStart, 11.0);
            AddLightAnimation(_sb, kanalStart + 1.5, light_Y01_K1, new Grid());
            AddLightAnimation(_sb, kanalStart + 10.0, light_K1_chia, new Grid());
            AddPulseAnimation(_sb, nhipTim_K1_Internal_2, path_K1_ChiaToMixer, kanalStart + 19, 16.0);
            
            // Channel inputs to Mixer (Starts)
            AddLightAnimation(_sb, kanalStart, light_K2_354BB11M, new Grid());
            AddLightAnimation(_sb, kanalStart, light_K3_354BB13M, new Grid());
            AddLightAnimation(_sb, kanalStart, light_K4_354BB15M, new Grid());

            AddPulseAnimation(_sb, nhipTim_PhanKenh1, path_K1_Y031ToMixer, kanalStart + 19, 16.0);
            AddPulseAnimation(_sb, nhipTim_PhanKenh2, path_K2_Y031ToMixer, kanalStart + 19, 16.0);
            AddPulseAnimation(_sb, nhipTim_PhanKenh3, path_K3_Y031ToMixer, kanalStart + 19, 16.0);
            AddPulseAnimation(_sb, nhipTim_PhanKenh4, path_K4_Y031ToMixer, kanalStart + 19, 16.0);

            // --- Phase 5.2: MixerToLoc ---
            double mixerToLocTime = 28.0 + 13.0;
            double outStart = kanalStart + 35.0;
            AddLightAnimation(_sb, outStart, light_K1_Mixer, new Grid());
            outStart += 30.0;
            // All MixerToLoc
            AddPulseAnimation(_sb, nhipTim_K1_Internal, path_K1_MixerToLoc, outStart, mixerToLocTime);
            AddPulseAnimation(_sb, nhipTim_K2_Internal, path_K2_MixerToLoc, outStart, mixerToLocTime);
            AddPulseAnimation(_sb, nhipTim_K3_Internal, path_K3_MixerToLoc, outStart, mixerToLocTime);
            AddPulseAnimation(_sb, nhipTim_K4_Internal, path_K4_MixerToLoc, outStart, mixerToLocTime);

            // Channel ends (when MixerToLoc arrives)
            double channelEndTime = outStart + mixerToLocTime;
            AddLightAnimation(_sb, channelEndTime, light_K1_354BB01M, new Grid());
            AddLightAnimation(_sb, channelEndTime, light_K2_354BB03M, new Grid());
            AddLightAnimation(_sb, channelEndTime, light_K3_354BB05M, new Grid());
            AddLightAnimation(_sb, channelEndTime, light_K3_354BB07M, new Grid());

            // --- Phase 5.3: FN Outputs (Delayed until MixerToLoc finishes) ---
            double fnStart = outStart + mixerToLocTime + 0.5;
            AddPulseAnimation(_sb, nhipTim_Yellow_fn1, path_fn1_out, fnStart, 43.0);
            AddPulseAnimation(_sb, nhipTim_Yellow_fn3, path_fn3_out, fnStart, 43.0);
            AddPulseAnimation(_sb, nhipTim_Yellow_fn5, path_fn5_out, fnStart, 43.0);
            AddPulseAnimation(_sb, nhipTim_Yellow_fn7, path_fn7_out, fnStart, 43.0);

            time = fnStart + 43.0;
            AddLightAnimation(_sb, time, light_BoCong_IZBB07, txt_BoCong_IZBB07);

            // ===================================================================================
            // (7) End Path
            // ===================================================================================
            time += 8.0 + 2.0;
            AddPulseAnimation(_sb, nhipTim_Yellow, path_out_end, time, 10.0);

            // Thêm hiệu ứng chờ ảo 35 giây để chạy hết nhạc mp3 trước khi kết thúc
            var delayEnd = new DoubleAnimation(0, 0, TimeSpan.FromSeconds(0.1)) 
            { 
                BeginTime = TimeSpan.FromSeconds(time + 10.0 + 35.0) 
            };
            Storyboard.SetTarget(delayEnd, nhipTim_Yellow);
            Storyboard.SetTargetProperty(delayEnd, new PropertyPath("Opacity"));
            _sb.Children.Add(delayEnd);
            _sb.Completed += OnStoryboardCompleted;
            SetStatus("ĐANG PHÁT", Color.FromRgb(40, 167, 69));
            _sb.Begin(this, true);
        }

        private void OnStoryboardCompleted(object sender, EventArgs e)
        {
            SetStatus("HOÀN THÀNH", Color.FromRgb(0, 191, 255));
            _sb = null;
            _audioPlayer.Stop();
            EndButtonClicked?.Invoke(this, EventArgs.Empty);
        }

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

            _audioPlayer.Stop();
            _isPaused = false;
            ResetAll();

            Window.GetWindow(this)?.Close();
        }
    }
}