using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SWAGUP_IM101_
{
    public partial class Form10 : Form
    {
        private System.Windows.Forms.Timer? fadeTimer;
        private Image? originalImage;
        private float currentAlpha;
        private const int FadeIntervalMs = 25;
        private const float FadeStep = 0.05f;

        // Transition used for control fade-in
        private Guna.UI2.WinForms.Guna2Transition? panelTransition;

        public Form10()
        {
            InitializeComponent();

            panelTransition = new Guna.UI2.WinForms.Guna2Transition
            {
                AnimationType = Guna.UI2.AnimatorNS.AnimationType.Transparent,
                Interval = 15
            };

            var anim = new Guna.UI2.AnimatorNS.Animation
            {
                AnimateOnlyDifferences = true,
                TimeCoeff = 1.0f,
                MaxTime = 1.2f,
                MinTime = 0f,
                TransparencyCoeff = 1f,
                ScaleCoeff = new System.Drawing.PointF(0f, 0f),
                SlideCoeff = new System.Drawing.PointF(0f, 0f)
            };
            panelTransition.DefaultAnimation = anim;
        }

        private async void Form10_Load(object sender, EventArgs e)
        {
            // start picture fade and control sequence
            StartPictureFadeIn();
            await StartControlsFadeAsync();
        }

        private void StartPictureFadeIn()
        {
            if (pictureBox1 == null || pictureBox1.Image == null)
                return;

            originalImage = (Image)pictureBox1.Image.Clone();
            currentAlpha = 0f;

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
                pictureBox1.Image?.Dispose();
                pictureBox1.Image = originalImage;
                originalImage = null;
                return;
            }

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

        private async Task StartControlsFadeAsync()
        {
            var controlsToFade = new Control[]
            {
                djCard,
                guna2GradientButton1,
                guna2GradientButton2,
                guna2GradientButton3,
                guna2GradientButton4,
                guna2GradientButton5
            };

            foreach (var c in controlsToFade)
                if (c != null) c.Visible = false;

            await Task.Delay(120);

            const int panelFadeMs = 700;
            const int staggerMs = 220;

            foreach (var c in controlsToFade)
            {
                if (c == null) continue;
                try
                {
                    if (c.Parent != null && !c.Parent.Visible)
                        c.Parent.Visible = true;

                    panelTransition?.Show(c);
                }
                catch
                {
                    c.Visible = true;
                }

                await Task.Delay(panelFadeMs + staggerMs);
            }
        }

        private void userControl11_Load(object sender, EventArgs e)
        {

        }

        private void guna2ImageButton1_Click(object sender, EventArgs e)
        {
            Form2 homepage = new Form2();
            homepage.ShowDialog();
            this.Hide();
        }

        private void guna2GradientButton6_Click(object sender, EventArgs e)
        {
            Form15 form15 = new Form15();
            form15.Show();
            this.Hide();
        }

        private void guna2GradientButton7_Click(object sender, EventArgs e)
        {
            Form14 form14 = new Form14();
            form14.Show();
            this.Hide();
        }

        private void guna2GradientButton8_Click(object sender, EventArgs e)
        {
            Form11 form11 = new Form11();
            form11.Show();
            this.Hide();
        }

        private void guna2GradientButton9_Click(object sender, EventArgs e)
        {
            Form16 form16 = new Form16();
            form16.Show();
            this.Hide();
        }

        private void guna2GradientButton10_Click(object sender, EventArgs e)
        {
            Form12 form12 = new Form12();
            form12.Show();
            this.Hide();
        }

        private void guna2GradientButton11_Click(object sender, EventArgs e)
        {
            Form13 form13 = new Form13();
            form13.Show();
            this.Hide();
        }
    }
}
