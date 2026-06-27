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
    public partial class Taijitu_Decryption : UserControl
    {
        public static string XOR(string text, string text2)
        {
            string key = "";
            key += text2[0] + text2[0] + text2[0];

            byte[] data = Encoding.UTF8.GetBytes(text);
            byte[] keybyte = Encoding.UTF8.GetBytes(key);

            byte[] result = new byte[data.Length];

            for (int i = 0; i < data.Length; i++)
            {
                result[i] = (byte)(data[i] ^ key[i % key.Length]);
            }
            return Encoding.UTF8.GetString(result);
        }
        public Taijitu_Decryption()
        {
            InitializeComponent();
        }

        private void click_Click(object sender, EventArgs e)
        {
            string cipher1 = Key1.Text;
            string cipher2 = Key2.Text;
            cipher2 = XOR(cipher2, cipher1);
            string plain = "";
            for(int i = 0; i< Key1.Text.Length; i++)
            {
                if (cipher1[i] == cipher2[i])
                {
                    plain += cipher1[i];
                }
            }
            Text.Text = plain;
        }
    }
}
