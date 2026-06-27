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
    public partial class Playfair_Decrypte : UserControl
    {
        private char[] alpha = {
            'a', 'b', 'c', 'd', 'e',
            'f', 'g', 'h', 'i', 'k',
            'l', 'm', 'n', 'o', 'p',
            'q', 'r', 's', 't', 'u',
            'v', 'w', 'x', 'y', 'z'
        };

        private string remainingLetters = "";
        private char[,] MatrixAfterKey = new char[5, 5];
        private string decrypted = "";

        public Playfair_Decrypte()
        {
            InitializeComponent();
        }

        private void click_Click_1(object sender, EventArgs e)
        {
            if (Text.Text == "" || Key.Text == "") return;
            if (!Text.Text.All(char.IsLetter))
            {
                MessageBox.Show("Cipher must only contain letters");
                return;
            }

                string key = "";
            if (Key.Text.All(char.IsLetter) && Key.Text != "")
                key = Key.Text.ToLower();
            else
            {
                MessageBox.Show("Key must only contain letters");
                return;
            }


            key = key.ToLower();
            key = key.Replace('j', 'i');

            decrypted = "";

            //make ditinct key
            string uniqueKey = "";
            foreach (char c in key)
            {
                if (!uniqueKey.Contains(c))
                {
                    uniqueKey += c;
                }
            }

            //make the playfair matrix
            remainingLetters = "";
            for (int i = 0; i < alpha.Length; i++)
            {
                if (!uniqueKey.Contains(alpha[i]))
                {
                    remainingLetters += alpha[i];
                }
            }

            int Kindex = 0;
            int distinctindex = 0;
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    if (Kindex < uniqueKey.Length)
                    {
                        MatrixAfterKey[i, j] = uniqueKey[Kindex];
                        Kindex++;
                    }
                    else
                    {
                        MatrixAfterKey[i, j] = remainingLetters[distinctindex];
                        distinctindex++;
                    }
                }
            }

            string cipherText = Text.Text;
            cipherText = cipherText.ToLower();
            cipherText = cipherText.Replace(" ", "");
            cipherText = cipherText.Replace('j', 'i');

            string filteredCipher = "";
            foreach (char c in cipherText)
            {
                if (alpha.Contains(c))
                {
                    filteredCipher += c;
                }
            }
            cipherText = filteredCipher;


            for (int i = 0; i < cipherText.Length - 1; i += 2)
            {
                int p1_1 = -1, p1_2 = -1, p2_1 = -1, p2_2 = -1;

                for (int j = 0; j < 5; j++)
                {
                    for (int k = 0; k < 5; k++)
                    {
                        if (cipherText[i] == MatrixAfterKey[j, k])
                        {
                            p1_1 = j;
                            p1_2 = k;
                        }
                        if (cipherText[i + 1] == MatrixAfterKey[j, k])
                        {
                            p2_1 = j;
                            p2_2 = k;
                        }
                    }
                }

                if (p1_1 == p2_1)
                { // +4 is the same meanig with p1_2 - 1 + 5, to avoid negative number
                    decrypted += MatrixAfterKey[p1_1, (p1_2 + 4) % 5];
                    decrypted += MatrixAfterKey[p1_1, (p2_2 + 4) % 5];
                }
                else if (p1_2 == p2_2)
                {
                    decrypted += MatrixAfterKey[(p1_1 + 4) % 5, p1_2];
                    decrypted += MatrixAfterKey[(p2_1 + 4) % 5, p2_2];
                }
                else
                {
                    decrypted += MatrixAfterKey[p1_1, p2_2];
                    decrypted += MatrixAfterKey[p2_1, p1_2];
                }
            }

            if (decrypted.Length > 0 && decrypted[decrypted.Length - 1] == 'x')
            {
                decrypted = decrypted.Substring(0, decrypted.Length - 1);
            }

            Cipher.Text = decrypted;
        }
    }
}