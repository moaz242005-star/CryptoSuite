using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InfoCollection
{
    public partial class Hill_Decryption : UserControl
    {
        static int[] DetInv(int[] arrkey)
        {
            int a = arrkey[0];
            int b = arrkey[1];
            int c = arrkey[2];
            int d = arrkey[3];

            int det = (a * d - b * c) % 26;
            if (det < 0) det += 26;

            int detinv = -1;
            for (int i = 0; i < 26; i++)
            {
                if ((det * i) % 26 == 1)
                {
                    detinv = i;
                    break;
                }
            }

            int z = a;
            a = (d * detinv) % 26;
            d = (z * detinv) % 26;
            b = ((-b + 26) * detinv) % 26;
            c = ((-c + 26) * detinv) % 26;

            int[] arrDet = { a, b, c, d };
            return arrDet;
        }
        public Hill_Decryption()
        {
            InitializeComponent();
        }

        private void Hill_Decryption_Load(object sender, EventArgs e)
        {
            



        }

        private void click_Click(object sender, EventArgs e)
        {
            string cipher = Text.Text;
            string key = Key.Text;

            int[] arrcipher = Utils.StrToInt(cipher);
            int[] arrkey = Utils.StrToInt(key);

            int[] detinv = DetInv(arrkey);
            Cipher.Text = Utils.IntToStr(Utils.multi(detinv, arrcipher));
        }
    }
}
