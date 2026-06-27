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
    public partial class Playfair : Form
    {
        public Playfair()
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

            playfair_Decrypte1.Visible = true;
            playfair_Encrypte2.Visible = false;
        }

        private void Encrypte_Click(object sender, EventArgs e)
        {
            foreach (Form frm in Application.OpenForms)
            {
                frm.Hide();
            }
            this.Show();

            playfair_Encrypte2.Visible = true;
            playfair_Decrypte1.Visible = false;

        }

        private void shift_Click(object sender, EventArgs e)
        {
            Collection frm2 = new Collection();
            frm2.Show();
            this.Hide();
        }

        private void playfair_Decrypte1_Load(object sender, EventArgs e)
        {

        }

        private void Playfair_Load(object sender, EventArgs e)
        {
            playfair_Decrypte1.Visible = false;
            playfair_Encrypte2.Visible = true;
        }

        private void playfair_Encrypte2_Load(object sender, EventArgs e)
        {

        }
    }
}
