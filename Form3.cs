using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SWAGUP_IM101_
{
    public partial class Form3 : Form
    {
        private System.Windows.Forms.Timer? fadeTimer;
        private Image? originalImage;
        private float currentAlpha;
        private const int FadeIntervalMs = 25;   // timer tick
        private const float FadeStep = 0.05f;

        // Transition used for control fade-in
        private Guna.UI2.WinForms.Guna2Transition? panelTransition;

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            StartPictureFadeIn();
        }

        public Form3()
        {
            InitializeComponent();

            // configure a transition for fading controls (transparency-targeted, slightly slower)
            panelTransition = new Guna.UI2.WinForms.Guna2Transition
            {
                AnimationType = Guna.UI2.AnimatorNS.AnimationType.Transparent,
                Interval = 15
            };

            var anim = new Guna.UI2.AnimatorNS.Animation
            {
                AnimateOnlyDifferences = true,
                TimeCoeff = 1.0f,
                MaxTime = 1.4f,              // increase to slow the visual effect
                MinTime = 0f,
                TransparencyCoeff = 1f,      // ensure transparency (fade) is applied
                ScaleCoeff = new System.Drawing.PointF(0f, 0f),
                SlideCoeff = new System.Drawing.PointF(0f, 0f)
            };
            panelTransition.DefaultAnimation = anim;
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

        private async void Form3_Load(object sender, EventArgs e)
        {
            // controls to fade in, in the requested order
            var controlsToFade = new Control[]
            {
                djCard,
                guna2GradientButton1,
                guna2GradientButton2,
                guna2GradientButton3,
                guna2GradientButton4,
                guna2GradientButton5
            };

            // hide all targets initially
            foreach (var c in controlsToFade)
            {
                if (c != null) c.Visible = false;
            }

            // give the form a short moment to render
            await Task.Delay(120);

            // tuned timing: increase panelFadeMs to slow fades, increase staggerMs to separate them more
            const int panelFadeMs = 600; // duration to wait for each fade (ms)
            const int staggerMs = 180;   // extra stagger between fades (ms)

            foreach (var c in controlsToFade)
            {
                if (c == null) continue;

                // start fade: Show will animate transparency for the control
                try
                {
                    // Ensure the parent is visible so child animation can run
                    if (c.Parent != null && !c.Parent.Visible)
                        c.Parent.Visible = true;

                    panelTransition?.Show(c);
                }
                catch
                {
                    // fallback - immediate show if transition fails
                    c.Visible = true;
                }

                // wait for the visual fade to complete before starting the next
                await Task.Delay(panelFadeMs);

                // small stagger before next control
                await Task.Delay(staggerMs);
            }
        }

        private void guna2ImageButton1_Click(object sender, EventArgs e)
        {
            Form2 homepage = new Form2();
            homepage.Show();

            this.Hide();
        }

        private void guna2GradientButton9_Click(object sender, EventArgs e)
        {
            Form4 abtmeShane = new Form4();
            abtmeShane.Show();
            this.Hide();
        }

        private void guna2GradientButton6_Click(object sender, EventArgs e)
        {
            Form9 dj = new Form9();
            dj.Show();
            this.Hide();
        }

        private void guna2GradientButton7_Click(object sender, EventArgs e)
        {
            Form7 sean = new Form7();
            sean.Show();
            this.Hide();
        }

        private void guna2GradientButton8_Click(object sender, EventArgs e)
        {
            Form6 mariuz = new Form6();
            mariuz.Show();
        }

        private void guna2GradientButton10_Click(object sender, EventArgs e)
        {
            Form5 miguel = new Form5();
            miguel.Show();
            this.Hide();
        }

        private void guna2GradientButton11_Click(object sender, EventArgs e)
        {
            Form8 simpao = new Form8();
            simpao.Show();
            this.Hide();
        }
    }
}
