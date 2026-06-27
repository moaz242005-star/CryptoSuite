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
    public partial class Hill : Form
    {
        public Hill()
        {
            InitializeComponent();
        }

        private void Encrypte_Click(object sender, EventArgs e)
        {
            hill_Encryption1.Visible = true;
            hill_Decryption11.Visible = false;
        }

        private void Decrypte_Click(object sender, EventArgs e)
        {
            hill_Encryption1.Visible = false;
            hill_Decryption11.Visible = true;
        }

        private void shift_Click(object sender, EventArgs e)
        {
            Collection frm2 = new Collection();
            frm2.Show();
            this.Hide();
        }

        private void Hill_Load(object sender, EventArgs e)
        {
            hill_Encryption1.Visible = true;
            hill_Decryption11.Visible = false;
        }
    }
    public static class Utils
    {
        public static int GCD(int index, int modds = 26)
        {
            int x = modds;
            int y = index;


            while (y > 0)
            {
                int z = y;
                y = x % y;
                x = z;
                z = y;
            }
            return x;
        }

        public static int[] StrToInt(string key)
        {
            int[] strint = new int[key.Length];
            for (int i = 0; i < key.Length; i++)
            {
                strint[i] = (char)(key[i] - 'a');
            }
            return strint;
        }

        public static string IntToStr(int[] num)
        {
            string intstr = "";
            for (int i = 0; i < num.Length; i++)
            {
                intstr += (char)(num[i] + 'a');
            }
            return intstr;
        }
        public static int[] multi(int[] arrkey, int[] text)
        {
            int[] intcipher = new int[text.Length];
            for (int i = 0; i < text.Length; i += 2)
            {
                intcipher[i] = (arrkey[0] * text[i] + arrkey[1] * text[i + 1]) % 26;
                intcipher[i + 1] = (arrkey[2] * text[i] + arrkey[3] * text[i + 1]) % 26;

            }
            return intcipher;
        }
    }
}
