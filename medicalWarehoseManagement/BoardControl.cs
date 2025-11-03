using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace medicalWarehoseManagement
{
    public partial class BoardControl : System.Windows.Forms.Form
    {
        public BoardControl()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
        private void BoardControl_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void BoardControl_Resize(object sender, EventArgs e)
        {

        }

        private void الموردونToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormMangerSpris formMangerSpris = new FormMangerSpris();
            formMangerSpris.ShowDialog();
        }
    }
}
