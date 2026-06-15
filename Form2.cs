using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace SWAGUP_IM101_
{
    public partial class Form2 : Form
    {
        private System.Windows.Forms.Timer? fadeTimer;
        private Image? originalImage;
        private float currentAlpha;
        private const int FadeIntervalMs = 25;   // timer tick
        private const float FadeStep = 0.05f;

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            StartPictureFadeIn();
        }

        public Form2()
        {
            InitializeComponent();
        }

        private void StartPictureFadeIn()
        {
            if (pictureBox1 == null || pictureBox1.Image == null)
                return;

            // Keep a clone of the original image to draw from
            originalImage = (Image)pictureBox1.Image.Clone();
            currentAlpha = 0f;

            // Set the initial fully-transparent image
            pictureBox1.Image?.Dispose();
            pictureBox1.Image = CreateTransparentImage(originalImage, currentAlpha);

            fadeTimer = new System.Windows.Forms.Timer { Interval = FadeIntervalMs };
            fadeTimer.Tick += FadeTimer_Tick;
            fadeTimer.Start();
        }

        private void FadeTimer_Tick(object? sender, EventArgs e)
        {
            currentAlpha += FadeStep;

            if (currentAlpha >= 1f)
            {
                StopAndCleanupFade();
                // restore original image (fully opaque)
                pictureBox1.Image?.Dispose();
                pictureBox1.Image = originalImage;
                originalImage = null;
                return;
            }

            // Replace image with next-alpha image
            var next = CreateTransparentImage(originalImage!, currentAlpha);
            pictureBox1.Image?.Dispose();
            pictureBox1.Image = next;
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
        }

        private static Image CreateTransparentImage(Image src, float alpha)
        {
            if (src == null) throw new ArgumentNullException(nameof(src));
            int w = src.Width, h = src.Height;
            var bmp = new Bitmap(w, h);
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

        // Keep this a plain event handler (not async) - wired in Designer
        private void Form2_Load(object sender, EventArgs e)
        {
            // optional: logic to run after transitions finish
        }

        private void guna2GradientPanel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            Form3 hpAboutUs = new Form3();
            hpAboutUs.Show();
            this.Hide();
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            Form10 form10 = new Form10();
            form10.Show();
            this.Hide();
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            Form30 form30 = new Form30();
            form30.Show();
            this.Hide();
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            Form17 form17 = new Form17();
            form17.Show();
            this.Hide();
        }

        private void guna2Button5_Click(object sender, EventArgs e)
        {
            Form31 form31 = new Form31();
            form31.Show();
            this.Hide();
        }
    }
}