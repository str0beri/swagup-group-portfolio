using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace SWAGUP_IM101_
{
    public partial class Form1 : Form
    {
        //animation
        private bool showSignup = false;       
        private bool isAnimating = false;

        private int animationDurationMs = 10;
        private int animationIntervalMs = 8;

        private void EnableDoubleBuffer(Control c)
        {
            var prop = typeof(Control).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            prop?.SetValue(c, true);
        }
        private int animationSteps;
        private int animationStepIndex;
        private int loginStartX, loginTargetX;
        private int signupStartX, signupTargetX;
        private int shiftDelta; 

        private Point pictureStart;
        private Point pictureTarget;

        public Form1()
        {
            InitializeComponent();

            this.DoubleBuffered = true;
            EnableDoubleBuffer(panelLogIn);
            EnableDoubleBuffer(panelSignUp);
            EnableDoubleBuffer(pboxGif);

            timer1.Interval = animationIntervalMs;
            animationSteps = Math.Max(1, animationDurationMs / animationIntervalMs);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

            panelLogIn.FillColor = Color.Black;
            panelSignUp.FillColor = Color.Black;

            label1.BackColor = Color.Transparent;
            label2.BackColor = Color.Transparent;
            label4.BackColor = Color.Transparent;
            label5.BackColor = Color.Transparent;
            label6.BackColor = Color.Transparent;
            label7.BackColor = Color.Transparent;
            label8.BackColor = Color.Transparent;
            label9.BackColor = Color.Transparent;
            label11.BackColor = Color.Transparent;
            btnSign.BackColor = Color.Transparent;
            pictureBox1.BackColor = Color.Transparent;
            pictureBox2.BackColor = Color.Transparent;

            txtSUUsername.FillColor = Color.LavenderBlush;
            txtSUPassword.FillColor = Color.LavenderBlush;
            txtLIUSername.FillColor = Color.LavenderBlush;
            txtLIPassword.FillColor = Color.LavenderBlush;
            guna2GradientButton1.FillColor = Color.DeepPink;
            guna2GradientButton1.FillColor2 = Color.CornflowerBlue;
            btnLogIn.FillColor = Color.DeepPink;
            btnLogIn.FillColor2 = Color.CornflowerBlue;

            timer1.Interval = animationIntervalMs;
            animationSteps = Math.Max(1, animationDurationMs / animationIntervalMs);

            loginTargetX = panelLogIn.Left;
            signupTargetX = panelSignUp.Left;

            shiftDelta = loginTargetX - signupTargetX;

            panelLogIn.Left = loginTargetX;
            panelSignUp.Left = signupTargetX;
            panelLogIn.Visible = true;
            panelSignUp.Visible = false;

            timer1.Stop();
        }

        //sign up
        private void label10_Click(object sender, EventArgs e)
        {
            if (isAnimating || showSignup) return;
            showSignup = true;
            StartSlideAnimation(toSignup: true);
        }

        //login
        private void label8_Click(object sender, EventArgs e)
        {
            if (isAnimating || !showSignup) return;
            showSignup = false;
            StartSlideAnimation(toSignup: false);
        }

        private void timer1_tick(object sender, EventArgs e)
        {
            if (!isAnimating)
            {
                timer1.Stop();
                return;
            }

            animationStepIndex++;
            double t = (double)animationStepIndex / animationSteps;
            if (t > 1.0) t = 1.0;

            double progress = t * t * (3.0 - 2.0 * t);

            int newLoginX = (int)Math.Round(loginStartX + (loginTargetX - loginStartX) * progress);
            int newSignupX = (int)Math.Round(signupStartX + (signupTargetX - signupStartX) * progress);
            panelLogIn.Left = newLoginX;
            panelSignUp.Left = newSignupX;

            int newPicX = (int)Math.Round(pictureStart.X + (pictureTarget.X - pictureStart.X) * progress);
            int newPicY = (int)Math.Round(pictureStart.Y + (pictureTarget.Y - pictureStart.Y) * progress);
            pboxGif.Location = new Point(newPicX, newPicY);

            if (animationStepIndex >= animationSteps)
            {
                panelLogIn.Left = loginTargetX;
                panelSignUp.Left = signupTargetX;
                pboxGif.Location = pictureTarget;

                panelLogIn.Visible = !showSignup;
                panelSignUp.Visible = showSignup;

                isAnimating = false;
                timer1.Stop();
            }
        }
        private void StartSlideAnimation(bool toSignup)
        {
            isAnimating = true;
            animationStepIndex = 0;

            // record start positions
            loginStartX = panelLogIn.Left;
            signupStartX = panelSignUp.Left;

            // PictureBox current location
            pictureStart = pboxGif.Location;

            if (toSignup)
            {
                panelSignUp.Visible = true;

                loginTargetX = loginStartX - shiftDelta;
                signupTargetX = signupStartX;

                // PictureBox target
                pictureTarget = new Point(710, 116); // SignUp position
            }
            else
            {
                loginTargetX = loginStartX + shiftDelta;
                signupTargetX = signupStartX;

                pictureTarget = new Point(220, 116); // Login position
            }

            timer1.Start();
        }


        private void label1_Click(object sender, EventArgs e)
        {
            txtLIUSername.Focus();
        }

        // ===== Sign Up button handler (wired in Designer) =====
        private void guna2GradientButton1_Click(object sender, EventArgs e)
        {
            string username = txtSUUsername.Text.Trim();
            string password = txtSUPassword.Text.Trim();

            if (username == "" || password == "")
            {
                MessageBox.Show("Please enter both Username and Password");
                return;
            }

            string connectionString = @"Data Source=STROBERI\SQLEXPRESS;Initial Catalog=UserDB;Integrated Security=True;TrustServerCertificate=True";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    //Check if username already exists
                    string CheckUser = "SELECT COUNT(*) FROM Users WHERE Username = @un";
                    SqlCommand cmdCheck = new SqlCommand(CheckUser, conn);
                    cmdCheck.Parameters.AddWithValue("@un", username);

                    int exist = (int)cmdCheck.ExecuteScalar();
                    if (exist > 0)
                    {
                        MessageBox.Show("Username already exists");
                        return;
                    }

                    // Insert new user
                    string query = "INSERT INTO Users (Username, Password) VALUES (@un, @pw)";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@un", username);
                    cmd.Parameters.AddWithValue("@pw", password);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Account created successfully!");

                    txtSUUsername.Clear();
                    txtSUPassword.Clear();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnLogIn_Click(object sender, EventArgs e)
        {
            string Username = txtLIUSername.Text.Trim();
            string Password = txtLIPassword.Text.Trim();

            if (Username == "" || Password == "")
            {
                Form38 errorBox = new Form38("Please input both fields!");
                errorBox.ShowDialog();
            }

            using (SqlConnection conn = new SqlConnection(
                "Data Source=STROBERI\\SQLEXPRESS;Initial Catalog=UserDB;Integrated Security=True;TrustServerCertificate=True"))
            {
                try
                {
                    conn.Open();

                    string query = "SELECT COUNT(*) FROM Users WHERE Username=@un AND Password=@pw";
                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@un", Username);
                    cmd.Parameters.AddWithValue("@pw", Password);

                    int userFound = (int)cmd.ExecuteScalar();

                    if (userFound > 0)
                    {
                        string successMsg = "Log In Successful!";
                        Form38 msg = new Form38(successMsg);
                        msg.ShowDialog();

                        Form2 homepage = new Form2();
                        homepage.Show();

                        this.Hide();
                    }
                    else
                    {
                        Form38 errorBox = new Form38("Invalid Username or Password!");
                        errorBox.ShowDialog();

                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }

            }
        }

        private void guna2PictureBox1_Click(object sender, EventArgs e)
        {
            if (txtLIPassword.PasswordChar == '•')
            {
                txtLIPassword.PasswordChar = '\0';
                eyeOpen.BackgroundImage = Properties.Resources.eyeOpen;
            }
            else
            {

                txtLIPassword.PasswordChar = '•';
                eyeOpen.BackgroundImage = Properties.Resources.eyeClose;
            }
        }

        private void openEye_Click(object sender, EventArgs e)
        {
            if (txtSUPassword.PasswordChar == '•')
            {
                txtSUPassword.PasswordChar = '\0';
                openEye.BackgroundImage = Properties.Resources.eyeOpen;
            }
            else
            {

                txtSUPassword.PasswordChar = '•';
                openEye.BackgroundImage = Properties.Resources.eyeClose;
            }
        }

        private void togswitchRmbrMe_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}