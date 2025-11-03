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
    public partial class viewItem : System.Windows.Forms.Form
    {
        public viewItem()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel8_Paint(object sender, PaintEventArgs e)
        {

        }

        private void الموردونToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void عرضالمخازنToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormMnegerStoring formMnegerStoring = new FormMnegerStoring();
            formMnegerStoring.ShowDialog();
        }

        private void عرضالموردينToolStripMenuItem_Click(object sender, EventArgs e)
        {

            FormMangerSpris formMangerSpris = new FormMangerSpris();
            formMangerSpris.ShowDialog();
        }

        private void اضافةموردToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormAddSupri supri = new FormAddSupri();
            supri.ShowDialog();
        }

        private void اضافةمخزنToolStripMenuItem_Click(object sender, EventArgs e)
        {

            FormAddStore formAddStore = new FormAddStore();
            formAddStore.ShowDialog();
        
    
    }
}
}
