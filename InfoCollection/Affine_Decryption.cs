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
    public partial class Affine_Decryption : UserControl
    {
        static int ModInverse(int a, int m =26)
        {
            for (int x = 1; x < m; x++)
                if ((a * x) % m == 1)
                    return x;

            return -1;

        }
        static string AffineDecrypt(string cipher, int a, int b)
        {
            int a_inv = ModInverse(a, 26);

            if (a_inv == -1)
                return "";

            char[] result = new char[cipher.Length];

            for (int i = 0; i < cipher.Length; i++)
            {
                char ch = cipher[i];

                if (char.IsLetter(ch))
                {
                    int y = ch - 'a';

                    int x = (a_inv * (y - b + 26)) % 26;

                    result[i] = (char)(x + 'a');
                }
                else
                {
                    result[i] = ch;
                }
            }

            return new string(result);
        }
        public Affine_Decryption()
        {
            InitializeComponent();
        }

        private void Affine_Decryption_Load(object sender, EventArgs e)
        {

        }

        private void click_Click(object sender, EventArgs e)
        {
            //to not let continue if key any was null
            if (Affine_a.Text == "" || Affine_b.Text == "" || Text.Text == "") return;


            int a = -1;
            int b = -1;
            //to make sure the text box is only a number 
            if (Affine_a.Text.All(char.IsDigit) && Affine_b.Text.All(char.IsDigit))
            {
                a = int.Parse(Affine_a.Text) %26;
                b = int.Parse(Affine_b.Text) %26;
            }
            else
            {
                MessageBox.Show("Key must only contain a number");
                return;
            }

            string mes = Text.Text;

            string result = AffineDecrypt(mes, a, b);
            Cipher.Text = result;

        }
    }
}

