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
    public partial class Autokey_Encryption : UserControl
    {
        public Autokey_Encryption()
        {
            InitializeComponent();
        }

        private void click_Click(object sender, EventArgs e)
        {
            //to not let continue if text null
            if (Text.Text == "" || Key.Text == "") return;

            if (!Text.Text.All(char.IsLetter))
            {
                MessageBox.Show("Text must only contain letters");
                return;
            }

            string key = "";
            string text = "";
            //to make sure the text box is only a number 
            if (Key.Text.All(char.IsLetter) && Key.Text != "")
            {
                text = Text.Text.ToLower();
                key = Key.Text.ToLower();
            }
            else
            {
                MessageBox.Show("Key must only contain letters");
                return;
            }

            string repeatedkey = key;
            string cipher = "";
            
            //repeat key from Text
            for (int i = 0; i < text.Length - key.Length; i++)
            {
                if(char.IsLetter(text[i]))
                    repeatedkey += text[i];
            }

            int index = 0;
            for (int i = 0; i < text.Length; i++)
            {
                char v = text[i];
                char c = repeatedkey[index];

                if (char.IsLetter(v))
                {
                    int postext = v - 'a';
                    int poskey = c - 'a';

                    int kew = (postext + poskey) % 26;

                    cipher += (char)(kew + 'a');
                    index++;
                }
                else
                {
                    cipher += v;
                }
                
            }
            Cipher.Text = cipher;
        }
    }
}

