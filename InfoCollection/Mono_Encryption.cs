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
    public partial class Mono_Encryption : UserControl
    {

        private string cipher = "";
        //to make a random alphabetic list
        static Random rnd = new Random();      
        static public string alpha()
        {
            
            char[] temp = new char[26];

            int j = 0;
            while (j<26)
            {
                bool ist = false;
                char rand = (char)rnd.Next('a', 'z' + 1);
                for (int i = 0; i < 26; i++)
                {
                    if (rand == temp[i])
                    {
                        ist = true;
                    }
                }
                if (!ist)
                {
                    temp[j] = rand;
                    j++;
                }

            }
            string word = new string(temp);
            return word;
        }
        public Mono_Encryption()
        {
            InitializeComponent();
        }

        private void Chan_Click(object sender, EventArgs e)
        {
            Key.Text = alpha();
        }

        private void click_Click(object sender, EventArgs e)
        {
            //to not let continue if text null
            if (Text.Text == "" || Key.Text == "" ) return;


            string key = Key.Text.ToLower();

            cipher = "";
            string mes = Text.Text;
            for (int i = 0; i<mes.Length; i++)
            {
                if (!char.IsLetter(mes[i]))
                {
                    cipher += mes[i];
                    continue;
                }

                cipher += key[(mes[i] - 'a')];
            }
            Cipher.Text = cipher;

        }

        private void Mono_Encryption_Load(object sender, EventArgs e)
        {
            Key.Text = alpha();
        }
    }
}
