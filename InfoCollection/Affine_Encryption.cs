using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace InfoCollection
{
    public partial class Affine_Encryption : UserControl
    {

        static char[] cipherText;


        static int GCD(int a, int modds)
        {
            int x = modds;
            int y = a;


            while (y > 0)
            {
                int z = y;
                y = x % y;
                x = z;
                z = y;
            }
            return x;
        }


        public Affine_Encryption()
        {
            InitializeComponent();
        }

        private void Affine_Encryption_Load(object sender, EventArgs e)
        {
            Alarm.Hide();
        }

        private void click_Click(object sender, EventArgs e)
        {

            Alarm.Hide();
            Cipher.Text = "";
            string mes = Text.Text;

            //to not let continue if key any was null
            if (Affine_a.Text == "" || Affine_b.Text == "" || Text.Text == "") return;


            int a = -1;
            int b = -1;
            //to make sure the text box is only a number 
            if (Affine_a.Text.All(char.IsDigit) && Affine_b.Text.All(char.IsDigit))
            {
                a = int.Parse(Affine_a.Text);
                b = int.Parse(Affine_b.Text);
            }
            else
            {
                MessageBox.Show("Key must only contain a number");
                return;
            }

            cipherText = new char[mes.Length];

            if (GCD(a, 26) == 1)
            {

                for (int i = 0; i < mes.Length; i++)
                {
                    if (!char.IsLetter(mes[i]))
                    {
                        cipherText[i] = mes[i];
                        continue;
                    }
                    int index = ((mes[i] - 'a') * a + b) % 26;
                    cipherText[i] = (char)(index + 'a');
                }
                string result = new string(cipherText);
                Cipher.Text = result;
            }
            else
            {
                Alarm.Show();
                Alarm.Text = "number not valid";
            }
        }
    }
}
