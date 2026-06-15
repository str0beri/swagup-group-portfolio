using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Guna.UI2.Native.WinApi;

namespace SWAGUP_IM101_
{
    public partial class Form38 : Form
    {
        public Form38(string message)
        {
            InitializeComponent();

            message = message;
            label2.Text = message;
        }

        public static DialogResult Show(string message, string title)
        {
            using (var msgBox = new Form38(message))
            {
                return msgBox.ShowDialog();
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void guna2ControlBox1_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
