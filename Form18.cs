using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace SWAGUP_IM101_
{
    public partial class Form18 : Form
    {
        private const int FadeIntervalMs = 12;   // timer tick (ms)
        private const float FadeStep = 0.06f;    // alpha increment per tick

        private System.Windows.Forms.Timer? fadeTimer;
        private Image? originalImage;   // clone of the source image we draw from
        private Image? tempFrame;       // last temporary frame assigned (so we can dispose it)
        private float currentAlpha;

        public Form18()
        {
            InitializeComponent();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            StartGuna2PictureBox2FadeIn();
        }

        private void guna2ImageButton1_Click(object sender, EventArgs e)
        {
            Form17 form17 = new Form17();
            form17.Show();
            this.Hide();
        }

        private void Form18_Load(object sender, EventArgs e)
        {
            // Designer wires Load -> Form18_Load; start the fade here as well.
            StartGuna2PictureBox2FadeIn();
        }

        private void StartGuna2PictureBox2FadeIn()
        {
            if (fadeTimer != null) return;

            var src = guna2PictureBox2?.BackgroundImage;
            if (src == null) return;

            originalImage = (Image)src.Clone();
            currentAlpha = 0f;

            tempFrame = CreateTransparentImage(originalImage, 0f);
            guna2PictureBox2.BackgroundImage = tempFrame;

            fadeTimer = new System.Windows.Forms.Timer { Interval = FadeIntervalMs };
            fadeTimer.Tick += FadeTimer_Tick;
            fadeTimer.Start();
        }

        private void FadeTimer_Tick(object? sender, EventArgs e)
        {
            if (originalImage == null || guna2PictureBox2 == null || guna2PictureBox2.IsDisposed)
            {
                StopAndCleanupFade();
                return;
            }

            currentAlpha += FadeStep;

            if (currentAlpha >= 1f)
            {
                try { tempFrame?.Dispose(); } catch { }
                tempFrame = null;

                guna2PictureBox2.BackgroundImage = originalImage;
                originalImage = null;

                StopAndCleanupFade();
                return;
            }

            Image next = CreateTransparentImage(originalImage, currentAlpha);

            try
            {
                try { tempFrame?.Dispose(); } catch { }
                tempFrame = next;
                guna2PictureBox2.BackgroundImage = next;
            }
            catch
            {
                try { next.Dispose(); } catch { }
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

            try { originalImage?.Dispose(); } catch { }
            originalImage = null;
            tempFrame = null;
            currentAlpha = 0f;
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
    }
}