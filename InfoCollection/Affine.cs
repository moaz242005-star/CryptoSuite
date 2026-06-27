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
    public partial class Affine : Form
    {
        public Affine()
        {
            InitializeComponent();
        }

        private void Affine_Load(object sender, EventArgs e)
        {
            affine_Decryption1.Visible = false;
            affine_Encryption1.Visible = true;
        }

        private void Decrypte_Click(object sender, EventArgs e)
        {
            foreach (Form frm in Application.OpenForms)
            {
                frm.Hide();
            }
            this.Show();

            affine_Decryption1.Visible = true;
            affine_Encryption1.Visible = false;
        }

        private void Encrypte_Click(object sender, EventArgs e)
        {
            foreach (Form frm in Application.OpenForms)
            {
                frm.Hide();
            }
            this.Show();

            affine_Decryption1.Visible = false;
            affine_Encryption1.Visible = true;
        }

        private void shift_Click(object sender, EventArgs e)
        {
            Collection frm2 = new Collection();
            frm2.Show();
            this.Hide();


        }

        private void affine_Decryption1_Load(object sender, EventArgs e)
        {

        }
    }
}
