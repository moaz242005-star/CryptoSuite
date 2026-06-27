using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InfoCollection
{
    public partial class Caesar : Form
    {
        public Caesar()
        {
            InitializeComponent();
        }

        private void Decrypte_Click(object sender, EventArgs e)
        {
            foreach (Form frm in Application.OpenForms)
            {
                frm.Hide();
            }
            this.Show();
            caesar_Decrypte1.Visible = true;
            caesar_Encrypte1.Visible = false;
        }

        private void Encrypte_Click_1(object sender, EventArgs e)
        {
            foreach (Form frm in Application.OpenForms)
            {
                frm.Hide();
            }
            this.Show();
            caesar_Decrypte1.Visible = false;
            caesar_Encrypte1.Visible = true;
        }

        private void caesar_Decrypte1_Load(object sender, EventArgs e)
        {

        }

        private void shift_Click(object sender, EventArgs e)
        {
            Collection frm2 = new Collection();
            frm2.Show();
            this.Hide();
        }

        private void Caesar_Load(object sender, EventArgs e)
        {
            caesar_Encrypte1.Visible = true;
        }
    }
}
