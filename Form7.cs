using System;
using System.Drawing;
using System.Windows.Forms;

namespace SWAGUP_IM101_
{
    public partial class Form7 : Form
    {
        public Form7()
        {
            InitializeComponent();
        }

        private void guna2ImageButton1_Click(object sender, EventArgs e)
        {
            Form3 aboutUs = new Form3();
            aboutUs.Show();
            this.Hide();
        }
    }
}
