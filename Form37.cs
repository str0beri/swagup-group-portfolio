using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace SWAGUP_IM101_
{
    public partial class Form37 : Form
    {
        // Tweak these to change speed: smaller interval or larger step => faster
        private const int FadeIntervalMs = 10;
        private const float FadeStep = 0.5f;

        private System.Windows.Forms.Timer? fadeTimer;
        private Image?[] originalImages = Array.Empty<Image?>();
        private Image?[] tempFrames = Array.Empty<Image?>();
        private float[] currentAlphas = Array.Empty<float>();
        private Control[] fadeTargets = Array.Empty<Control>();

        public Form37()
        {
            InitializeComponent();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            StartFadeForTargets();
        }

        private void Form37_Load(object sender, EventArgs e)
        {
            // Designer wires Load -> Form37_Load; start fade here as well to be safe.
            StartFadeForTargets();
        }

        private void StartFadeForTargets()
        {
            // Prevent starting twice
            if (fadeTimer != null) return;

            fadeTargets = new Control[] { guna2PictureBox1, guna2PictureBox2 };
            int n = fadeTargets.Length;

            originalImages = new Image?[n];
            tempFrames = new Image?[n];
            currentAlphas = new float[n];

            bool any = false;

            for (int i = 0; i < n; i++)
            {
                var ctrl = fadeTargets[i];
                if (ctrl == null || ctrl.IsDisposed) continue;

                // Using BackgroundImage (designer uses BackgroundImage for these controls)
                var src = ctrl.BackgroundImage;
                if (src == null) continue;

                any = true;
                // clone original to avoid modifying designer resource
                originalImages[i] = (Image)src.Clone();
                currentAlphas[i] = 0f;

                tempFrames[i] = CreateTransparentImage(originalImages[i], 0f);
                ctrl.BackgroundImage = tempFrames[i];
                ctrl.Visible = true;
            }

            if (!any) return;

            fadeTimer = new System.Windows.Forms.Timer { Interval = Math.Max(8, FadeIntervalMs) };
            fadeTimer.Tick += FadeTimer_Tick;
            fadeTimer.Start();
        }

        private void FadeTimer_Tick(object? sender, EventArgs e)
        {
            if (fadeTargets == null || fadeTargets.Length == 0)
            {
                StopAndCleanupFade();
                return;
            }

            bool anyRemaining = false;

            for (int i = 0; i < fadeTargets.Length; i++)
            {
                var ctrl = fadeTargets[i];
                var orig = (i < originalImages.Length) ? originalImages[i] : null;

                if (ctrl == null || ctrl.IsDisposed || orig == null) continue;

                anyRemaining = true;
                currentAlphas[i] += FadeStep;

                if (currentAlphas[i] >= 1f)
                {
                    try { tempFrames[i]?.Dispose(); } catch { }
                    tempFrames[i] = null;

                    // assign the cloned original as final image (do not dispose it)
                    ctrl.BackgroundImage = orig;
                    originalImages[i] = null; // mark finished
                    currentAlphas[i] = 1f;
                    continue;
                }

                Image next;
                try
                {
                    next = CreateTransparentImage(orig, currentAlphas[i]);
                }
                catch
                {
                    continue;
                }

                try
                {
                    try { tempFrames[i]?.Dispose(); } catch { }
                    tempFrames[i] = next;
                    ctrl.BackgroundImage = next;
                }
                catch
                {
                    try { next.Dispose(); } catch { }
                }
            }

            if (!anyRemaining)
                StopAndCleanupFade();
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

            // Dispose any leftover clones that were not applied
            if (originalImages != null)
            {
                foreach (var img in originalImages)
                {
                    try { img?.Dispose(); } catch { }
                }
            }

            originalImages = Array.Empty<Image?>();
            tempFrames = Array.Empty<Image?>();
            currentAlphas = Array.Empty<float>();
            fadeTargets = Array.Empty<Control>();
        }

        private static Image CreateTransparentImage(Image src, float alpha)
        {
            if (src == null) throw new ArgumentNullException(nameof(src));
            alpha = Math.Max(0f, Math.Min(1f, alpha));
            var bmp = new Bitmap(src.Width, src.Height, PixelFormat.Format32bppArgb);
            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Transparent);
                var cm = new ColorMatrix { Matrix33 = alpha };
                using var ia = new ImageAttributes();
                ia.SetColorMatrix(cm, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);
                g.DrawImage(src, new Rectangle(0, 0, bmp.Width, bmp.Height),
                    0, 0, src.Width, src.Height, GraphicsUnit.Pixel, ia);
            }
            return bmp;
        }

        private void guna2PictureBox1_Click(object sender, EventArgs e)
        {
            // optional click handling
        }

        private void guna2ImageButton1_Click(object sender, EventArgs e)
        {
            Form31 form31 = new Form31();
            form31.Show();
            this.Hide();
        }

        private void guna2PictureBox2_Click(object sender, EventArgs e)
        {
            // Event handler required by the Designer.
        }
    }
}
