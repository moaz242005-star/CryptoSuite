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
    public partial class Autokey_Decryption : UserControl
    {
        public Autokey_Decryption()
        {
            InitializeComponent();
        }

        private void click_Click(object sender, EventArgs e)
        {
            //to not let continue if text null
            if (Text.Text == "" || Key.Text == "" ) return;

            if (!Text.Text.All(char.IsLetter))
            {
                MessageBox.Show("Cipher must only contain letters");
                return;
            }

            string key = "";
            string text = "";
            //to make sure the text box is only a number 
            if (Key.Text.All(char.IsLetter))
            {
                text = Text.Text.ToLower();
                key = Key.Text.ToLower();
            }
            else
            {
                MessageBox.Show("Key must only contain a string");
                return;
            }

            string Plain = "";

            //repeated key
            string repeatedkey = key;

            int index = 0;
            for (int i = 0; i < text.Length; i++)
            {

                if (char.IsLetter(text[i]))
                {
                    int Pos = ((text[i] - 'a') - (repeatedkey[index] - 'a') + 26) % 26;
                    Plain += (char)(Pos + 'a');
                    repeatedkey += (char)(Pos + 'a');
                    index++;
                }
                else
                {
                    Plain += text[i];
                }
            }

            Cipher.Text = Plain;
        }

        private void Autokey_Decryption_Load(object sender, EventArgs e)
        {

        }
    }
}

