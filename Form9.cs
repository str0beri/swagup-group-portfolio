using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SWAGUP_IM101_
{
    public partial class Form9 : Form
    {
        public Form9()
        {
            InitializeComponent();
        }

        private void guna2ImageButton1_Click(object sender, EventArgs e)
        {
            Form aboutUs = new Form3();
            aboutUs.Show();
            this.Hide();
        }
    }
}
