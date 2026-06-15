using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SWAGUP_IM101_
{
    public partial class Form12 : Form
    {
        private System.Windows.Forms.Timer? fadeTimer;
        private Image?[] originalImages = Array.Empty<Image?>();
        private float[] currentAlphas = Array.Empty<float>();
        private bool[] useBackground = Array.Empty<bool>();
        private const int FadeIntervalMs = 1;   // timer tick (ms)
        private const float FadeStep = 0.05f;    // alpha per tick

        public Form12()
        {
            InitializeComponent();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            StartPicturesFadeIn();
        }

        private void StartPicturesFadeIn()
        {
            var targets = new Control[] { guna2PictureBox1, guna2PictureBox2 };

            originalImages = new Image?[targets.Length];
            currentAlphas = new float[targets.Length];
            useBackground = new bool[targets.Length];

            for (int i = 0; i < targets.Length; i++)
            {
                var ctrl = targets[i];
                if (ctrl == null) continue;

                // prefer non-null Image property, otherwise fall back to BackgroundImage
                Image? imgProp = null;
                var prop = ctrl.GetType().GetProperty("Image", BindingFlags.Public | BindingFlags.Instance);
                if (prop != null && prop.PropertyType == typeof(Image))
                    imgProp = prop.GetValue(ctrl) as Image;

                Image? bg = ctrl.BackgroundImage;
                Image? src = imgProp ?? bg;
                if (src == null) continue;

                // remember which property we will animate
                useBackground[i] = imgProp == null && bg != null;

                // keep a clone of the original image to draw from
                originalImages[i] = (Image)src.Clone();
                currentAlphas[i] = 0f;

                // set initial fully-transparent frame (do NOT dispose the original resource)
                var initial = CreateTransparentImage(originalImages[i], 0f);
                if (useBackground[i])
                    ctrl.BackgroundImage = initial;
                else
                    prop!.SetValue(ctrl, initial);
            }

            if (originalImages.All(x => x == null)) return;

            fadeTimer = new System.Windows.Forms.Timer { Interval = FadeIntervalMs };
            fadeTimer.Tick += FadeTimer_Tick;
            fadeTimer.Start();
        }

        private void FadeTimer_Tick(object? sender, EventArgs e)
        {
            if (originalImages == null || originalImages.Length == 0)
            {
                StopAndCleanupFade();
                return;
            }

            bool anyRemaining = false;
            var targets = new Control[] { guna2PictureBox1, guna2PictureBox2 };

            for (int i = 0; i < originalImages.Length; i++)
            {
                var orig = originalImages[i];
                var ctrl = targets[i];
                if (orig == null || ctrl == null || ctrl.IsDisposed) continue;

                anyRemaining = true;
                currentAlphas[i] += FadeStep;

                var prop = ctrl.GetType().GetProperty("Image", BindingFlags.Public | BindingFlags.Instance);

                if (currentAlphas[i] >= 1f)
                {
                    // dispose the last temp we created (if any) and restore the cloned original
                    try
                    {
                        if (useBackground[i])
                        {
                            var prev = ctrl.BackgroundImage;
                            prev?.Dispose();
                            ctrl.BackgroundImage = orig;
                        }
                        else
                        {
                            var prev = prop != null ? prop.GetValue(ctrl) as Image : null;
                            prev?.Dispose();
                            prop!.SetValue(ctrl, orig);
                        }
                    }
                    catch { }

                    originalImages[i] = null; // mark finished
                    currentAlphas[i] = 1f;
                    continue;
                }

                // produce next frame
                var next = CreateTransparentImage(orig, currentAlphas[i]);

                // dispose previous temp and assign new
                try
                {
                    if (useBackground[i])
                    {
                        var prev = ctrl.BackgroundImage;
                        prev?.Dispose();
                        ctrl.BackgroundImage = next;
                    }
                    else
                    {
                        var prev = prop != null ? prop.GetValue(ctrl) as Image : null;
                        prev?.Dispose();
                        prop!.SetValue(ctrl, next);
                    }
                }
                catch
                {
                    // ignore assignment/dispose errors to avoid crashing the timer
                }
            }

            if (!anyRemaining)
            {
                StopAndCleanupFade();
            }
        }

        private void StopAndCleanupFade()
        {
            if (fadeTimer != null)
            {
                fadeTimer.Stop();
                fadeTimer.Tick -= FadeTimer_Tick;
                fadeTimer.Dispose();
                fadeTimer = null;
            }

            if (originalImages != null)
            {
                foreach (var img in originalImages)
                {
                    try { img?.Dispose(); } catch { }
                }
            }

            originalImages = Array.Empty<Image?>();
            currentAlphas = Array.Empty<float>();
            useBackground = Array.Empty<bool>();
        }

        private static Image CreateTransparentImage(Image src, float alpha)
        {
            if (src == null) throw new ArgumentNullException(nameof(src));
            int w = src.Width, h = src.Height;
            var bmp = new Bitmap(w, h, PixelFormat.Format32bppArgb);
            using (var g = Graphics.FromImage(bmp))
            {
                var cm = new ColorMatrix { Matrix33 = Math.Max(0f, Math.Min(1f, alpha)) };
                using (var ia = new ImageAttributes())
                {
                    ia.SetColorMatrix(cm, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);
                    g.Clear(Color.Transparent);
                    g.DrawImage(src, new Rectangle(0, 0, w, h), 0, 0, w, h, GraphicsUnit.Pixel, ia);
                }
            }
            return bmp;
        }

        private void guna2ImageButton1_Click(object sender, EventArgs e)
        {
            Form10 form10 = new Form10();
            form10.Show();
            this.Hide();
        }

        private void Form12_Load(object sender, EventArgs e)
        {

        }
    }
}
