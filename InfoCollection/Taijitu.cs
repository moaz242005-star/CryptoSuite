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
    public partial class Taijitu : Form
    {
        public Taijitu()
        {
            InitializeComponent();
        }

        private void Encrypte_Click(object sender, EventArgs e)
        {
            taijitu_Encryption1.Visible = true;
            taijitu_Decryption1.Visible = false;
        }

        private void Decrypte_Click(object sender, EventArgs e)
        {
            taijitu_Decryption1.Visible = true;
            taijitu_Encryption1.Visible = false;
        }

        private void shift_Click(object sender, EventArgs e)
        {
            Collection frm2 = new Collection();
            frm2.Show();
            this.Hide();
        }
    }
}
