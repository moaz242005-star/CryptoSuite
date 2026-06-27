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
    public partial class Vigenere_Encryption : UserControl
    {
        char[] Letters = { 'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i',
            'j', 'k', 'l', 'm','n', 'o', 'p', 'q', 'r', 's', 't', 'u',
            'v', 'w', 'x', 'y', 'z' };


        public Vigenere_Encryption()
        {
            InitializeComponent();
        }

        private void click_Click(object sender, EventArgs e)
        {
            string encryptedText = "";
            string pass = Text.Text;
            pass = pass.ToLower();
            char[] passconv = pass.ToCharArray();


            string key = Key.Text;
            if(!key.All(char.IsLetter))
            {
                MessageBox.Show("Key have to be string ONLY");
                return;
            }

            int y = 0;

            //repeat key
            for (int i = 0; i < pass.Length; i++)
            {

                if (y >= key.Length) { y = 0; }

                passconv[i] = key[y];
                y++;
            }

            //add letters
            for (int i = 0; i < pass.Length; i++)
            {
                int p1 = pass[i] - 'a';
                int p2 = passconv[i] + 'a';
                if (p1 < 0 || p2 < 0)
                {
                    encryptedText += pass[i];
                    continue;
                }
                int pos = (p1 + p2)%26;

                if (pos >= 26)
                {
                    pos = pos - 26;
                }
                encryptedText += Letters[pos];


            }
            Cipher.Text = encryptedText;
        }
    }
}
