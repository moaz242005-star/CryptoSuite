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
    public partial class Collection : Form
    {
        public Collection()
        {
            InitializeComponent();
        }

        private void Caesar_Click(object sender, EventArgs e)
        {
            Caesar frm2 = new Caesar();
            frm2.Show();
            this.Hide();
        }

        private void Collection_Load(object sender, EventArgs e)
        {

        }

        private void Playfair_Click(object sender, EventArgs e)
        {
            Playfair frm3 = new Playfair();
            frm3.Show();
            this.Hide();
        }

        private void Affine_Click(object sender, EventArgs e)
        {
            Affine frm4 = new Affine();
            frm4.Show();
            this.Hide();
        }

        private void Vigenere_Click(object sender, EventArgs e)
        {
            Vigenere frm5 = new Vigenere();
            frm5.Show();
            this.Hide();
        }

        private void Mono_Click(object sender, EventArgs e)
        {
            Mono frm6 = new Mono();
            frm6.Show();
            this.Hide();
        }

        private void Hill_Click(object sender, EventArgs e)
        {
            Hill frm7 = new Hill();
            frm7.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Autokey frm8 = new Autokey();
            frm8.Show();
            this.Hide();

        }

        private void Hill_Click_1(object sender, EventArgs e)
        {
            Taijitu frm9 = new Taijitu();
            frm9.Show();
            this.Close();
        }
    }
}
