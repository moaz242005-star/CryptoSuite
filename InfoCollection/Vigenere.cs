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
    public partial class Vigenere : Form
    {
        public Vigenere()
        {
            InitializeComponent();
        }

        private void Vigenere_Load(object sender, EventArgs e)
        {

        }

        private void Encrypte_Click(object sender, EventArgs e)
        {

            vigenere_Decryption1.Visible = false;
            vigenere_Encryption1.Visible = true;
        }

        private void Decrypte_Click(object sender, EventArgs e)
        {
            vigenere_Decryption1.Visible = true;
            vigenere_Encryption1.Visible = false;
        }

        private void shift_Click(object sender, EventArgs e)
        {
            Collection frm2 = new Collection();
            frm2.Show();
            this.Hide();
        }

        private void vigenere_Decryption1_Load(object sender, EventArgs e)
        {

        }

        private void vigenere_Encryption1_Load(object sender, EventArgs e)
        {

        }
    }
}
