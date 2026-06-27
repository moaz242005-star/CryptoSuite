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
    public partial class Mono_Decrypte : UserControl
    {
        static char[] Letters = { 'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j',
                    'k', 'l', 'm', 'n', 'o', 'p', 'q', 'r', 's', 't', 'u', 'v',
                'w', 'x', 'y', 'z' };
        private string decrypted = "";

        //static public string alpha()
        //{
        //    char[] temp = new char[26];

        //    int j = 0;
        //    while (j<26)
        //    {
        //        bool ist = false;
        //        char rand = (char)rnd.Next('a', 'z' + 1);
        //        for (int i = 0; i < 26; i++)
        //        {
        //            if (rand == temp[i])
        //            {
        //                ist = true;
        //            }
        //        }
        //        if (!ist)
        //        {
        //            temp[j] = rand;
        //            j++;
        //        }

        //    }
        //    string word = new string(temp);
        //    return word;
        //}
        public Mono_Decrypte()
        {
            InitializeComponent();
        }

        private void click_Click(object sender, EventArgs e)
        {
            decrypted = "";

            //to not let continue if text null
            if (Text.Text == "" || Key.Text == "" ) return;

            string key = Key.Text.ToLower();

            
            string cipherText = Text.Text.ToLower();


            for (int i = 0; i < cipherText.Length; i++)
            {
                if (!char.IsLetter(cipherText[i]))
                {
                    decrypted += cipherText[i];
                    continue;
                }

                decrypted += (char)(key.IndexOf(cipherText[i]) + 'a');
            }

            Cipher.Text = decrypted;
        }
    }
}
