using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace InfoCollection
{
    public partial class Vigenere_Decryption : UserControl
    {
        public Vigenere_Decryption()
        {
            InitializeComponent();
        }

        private void Vigenere_Decryption_Load(object sender, EventArgs e)
        {

        }

        private void click_Click(object sender, EventArgs e)
        {
            string uncryptedText = "";
            string pass = Text.Text;
            pass = pass.ToLower();
            char[] keyrepeat = pass.ToCharArray();

            string key = Key.Text;
            int y = 0;


            for (int i = 0; i < pass.Length; i++)
            {

                if (y >= key.Length) { y = 0; }

                keyrepeat[i] = key[y];
                y++;

            }


            for (int i = 0; i < pass.Length; i++)
            {
                int p1 = pass[i] - 'a';
                int p2 = keyrepeat[i] - 'a';
                if (p1 < 0 || p2 < 0)
                {
                    uncryptedText += pass[i];
                    continue;
                }
                int pos = p1 - p2;

                if (pos < 0)
                {
                    pos = pos + 26;
                }
                uncryptedText += (char)(pos + 'a');


            }
            Cipher.Text = uncryptedText;
        }
    }
}
