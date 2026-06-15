using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SWAGUP_IM101_
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void guna2PictureBox1_Click(object sender, EventArgs e)
        {
            // handle picture box click if needed
        }

        private void guna2ImageButton1_Click(object sender, EventArgs e)
        {
            Form3 aboutUs = new Form3();
            aboutUs.Show();
            this.Hide();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            // optional: any runtime initialization you need for Form4
        }

        private void sidebarTimer_Tick(object sender, EventArgs e)
        {

        }

        private void guna2ImageButton1_Click_1(object sender, EventArgs e)
        {
            Form3 aboutUs = new Form3();
            aboutUs.Show();
            this.Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void guna2PictureBox2_Click(object sender, EventArgs e)
        {
            // TODO: handle click for guna2PictureBox2
        }

        private void guna2PictureBox4_Click(object sender, EventArgs e)
        {
            // TODO: handle click for guna2PictureBox4
        }

        private void guna2PictureBox3_Click(object sender, EventArgs e)
        {
            // TODO: handle click for guna2PictureBox3
        }
    }
}
