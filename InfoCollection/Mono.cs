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
    public partial class Mono : Form
    {
        public Mono()
        {
            InitializeComponent();
        }

        private void Decrypte_Click(object sender, EventArgs e)
        {
            mono_Encryption1.Visible = false;
            mono_Decrypte1.Visible = true;
        }

        private void Encrypte_Click(object sender, EventArgs e)
        {
            mono_Encryption1.Visible = true;
            mono_Decrypte1.Visible = false;
        }

        private void shift_Click(object sender, EventArgs e)
        {
            Collection frm2 = new Collection();
            frm2.Show();
            this.Hide();
        }

        private void mono_Decrypte1_Load(object sender, EventArgs e)
        {

        }

        private void Mono_Load(object sender, EventArgs e)
        {
            mono_Encryption1.Visible = true;
            mono_Decrypte1.Visible = false;
        }
    }
}
