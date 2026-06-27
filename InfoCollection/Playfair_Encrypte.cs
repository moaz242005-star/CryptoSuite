using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InfoCollection
{
    public partial class Playfair_Encrypte : UserControl
    {
        private char[] alpha = {
             'a', 'b', 'c', 'd', 'e',
             'f', 'g', 'h', 'i', 'k',
             'l', 'm','n', 'o', 'p',
             'q', 'r', 's', 't', 'u',
             'v', 'w', 'x', 'y', 'z'
        };
        //to not repeat the key letters in key matrix
        public string distinctA = "";

        //new matrix
        private char[,] AlphaAfterkey = new char[5, 5];

        //printing method
        private string Printy(char[,] arr)
        {
            string printy = "";
            for (int i = 0; i < arr.GetLength(0); i++)
            {
                for (int j = 0; j < arr.GetLength(1); j++)
                {
                    printy += arr[i, j] + " ";
                }
                printy += "\n";
            }
            return printy;
        }
        private string cipher = "";

        public Playfair_Encrypte()
        {
            InitializeComponent();
        }

        private void click_Click(object sender, EventArgs e)
        {
            if (Text.Text == "" || Key.Text == "") return;

            if (!Text.Text.All(char.IsLetter))
            {
                MessageBox.Show("Text must only contain letters");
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
            cipher = "";

            string uniqueKey = "";
            foreach (char c in key)
            {
                if (!uniqueKey.Contains(c))
                {
                    uniqueKey += c;
                }
            }

            distinctA = "";
            for (int k = 0; k < alpha.Length; k++)
            {
                if (!uniqueKey.Contains(alpha[k]))
                {
                    distinctA += alpha[k];
                }
            }

            int Kindex = 0;
            int distinctindex = 0;
            for (int k = 0; k < 5; k++)
            {
                for (int j = 0; j < 5; j++)
                {
                    if (Kindex < uniqueKey.Length)
                    {
                        AlphaAfterkey[k, j] = uniqueKey[Kindex];
                        Kindex++;
                    }
                    else
                    {
                        AlphaAfterkey[k, j] = distinctA[distinctindex];
                        distinctindex++;
                    }
                }
            }

            string Mes = Text.Text;
            Mes = Mes.ToLower();
            Mes = Mes.Replace(" ", "");
            Mes = Mes.Replace('j', 'i');

            string filteredMes = "";
            foreach (char c in Mes)
            {
                if (alpha.Contains(c))
                {
                    filteredMes += c;
                }
            }
            Mes = filteredMes;

            if (string.IsNullOrEmpty(Mes))
            {
                Cipher.Text = "Message contains no valid characters";
                return;
            }

            string MesAfterFixing = "";
            int i = 0;
            while (i < Mes.Length)
            {
                char current = Mes[i];

                if (i == Mes.Length - 1)
                {
                    MesAfterFixing += current;
                    MesAfterFixing += 'x';
                    i++;
                }
                else
                {
                    char next = Mes[i + 1];

                    if (current == next)
                    {
                        MesAfterFixing += current;
                        MesAfterFixing += 'x';
                        i++;
                    }
                    else
                    {
                        MesAfterFixing += current;
                        MesAfterFixing += next;
                        i += 2;
                    }
                }
            }

            if (MesAfterFixing.Length % 2 != 0)
            {
                MesAfterFixing += 'x';
            }

            for (i = 0; i < MesAfterFixing.Length - 1; i += 2)
            {
                int p1_1 = -1, p1_2 = -1, p2_1 = -1, p2_2 = -1;

                for (int j = 0; j < 5; j++)
                {
                    for (int k = 0; k < 5; k++)
                    {
                        if (MesAfterFixing[i] == AlphaAfterkey[j, k])
                        {
                            p1_1 = j;
                            p1_2 = k;
                        }
                        if (MesAfterFixing[i + 1] == AlphaAfterkey[j, k])
                        {
                            p2_1 = j;
                            p2_2 = k;
                        }
                    }
                }

                if (p1_1 == p2_1)
                {
                    cipher += AlphaAfterkey[p1_1, (p1_2 + 1) % 5];
                    cipher += AlphaAfterkey[p1_1, (p2_2 + 1) % 5];
                }
                else if (p1_2 == p2_2)
                {
                    cipher += AlphaAfterkey[(p1_1 + 1) % 5, p1_2];
                    cipher += AlphaAfterkey[(p2_1 + 1) % 5, p2_2];
                }
                else
                {
                    cipher += AlphaAfterkey[p1_1, p2_2];
                    cipher += AlphaAfterkey[p2_1, p1_2];
                }
            }
            Cipher.Text = cipher;

            
        }

        private void Playfair_Encrypte_Load(object sender, EventArgs e)
        {

        }
    }
}