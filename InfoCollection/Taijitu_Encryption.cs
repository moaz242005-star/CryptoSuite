using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic.Devices;

namespace InfoCollection
{
    public partial class Taijitu_Encryption : UserControl
    {
        public static string XOR(string text, string keypicker)
        {
            string key = "";
            key += keypicker[0]+keypicker[0]+keypicker[0];

            byte[] data = Encoding.UTF8.GetBytes(text);
            byte[] keybyte = Encoding.UTF8.GetBytes(key);

            byte[] result = new byte[data.Length];

            for (int i = 0; i < data.Length; i++)
            {
                result[i] = (byte)(data[i] ^ key[i % key.Length]);
            }
            return Encoding.UTF8.GetString(result);
        }


        private string cipher1 = "";
        private string cipher2 = "";
        public Taijitu_Encryption()
        {
            InitializeComponent();
        }

        private void Key_TextChanged(object sender, EventArgs e)
        {
        }

        private void click_Click(object sender, EventArgs e)
        {
            cipher1 = "";
            cipher2 = "";

            //Random number
            Random rnd = new Random();

            //Creating cipher
            for (int j = 0; j < Text.Text.Length; j++)
            {
                int CharsNum = rnd.Next(10);

                char letter1, letter2;
                //make noise
                for (int i = 0; i < CharsNum; i++)
                {
                    letter1 = (char)rnd.Next('a', 'z' + 1);
                    
                    do
                    {
                        letter2 = (char)rnd.Next('a', 'z' + 1);
                    }
                    while (letter1==letter2);


                    cipher1 += letter1;
                    cipher2 += letter2;
                }
                //add a new letter
                cipher1 += Text.Text[j];
                cipher2 += Text.Text[j];

                //make extra noise at the end
                if (j == Text.Text.Length - 1)
                {
                    int CharsNum2 = rnd.Next(30);
                    for (int i = 0; i < CharsNum2; i++)
                    {

                        letter1 = (char)rnd.Next('a', 'z' + 1);
                        do
                        {
                            letter2 = (char)rnd.Next('a', 'z' + 1);
                        }
                        while (letter1 == letter2);


                        cipher1 += letter1;
                        cipher2 += letter2;
                    }
                }

            }
            string encrypted = XOR(cipher2, cipher1);

            Key1.Text = cipher1;
            Key2.Text = encrypted;

            
            
            

        }
    }
}

