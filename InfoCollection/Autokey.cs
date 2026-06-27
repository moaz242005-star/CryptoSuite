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
    public partial class Autokey : Form
    {
        public Autokey()
        {
            InitializeComponent();
        }

        private void Encrypte_Click(object sender, EventArgs e)
        {
            autokey_Encryption1.Visible = true;
            autokey_Decryption1.Visible = false;
        }

        private void Decrypte_Click(object sender, EventArgs e)
        {
            autokey_Encryption1.Visible = false;
            autokey_Decryption1.Visible = true;
        }

        private void shift_Click(object sender, EventArgs e)
        {
            Collection frm2 = new Collection();
            frm2.Show();
            this.Hide();

        }

        private void Autokey_Load(object sender, EventArgs e)
        {
            autokey_Encryption1.Visible = true;
            autokey_Decryption1.Visible = false;
        }
    }
}
