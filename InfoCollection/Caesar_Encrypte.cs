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
    public partial class Caesar_Encrypte : UserControl
    {
        static string code = "";
        public Caesar_Encrypte()
        {
            InitializeComponent();
        }

        private void Caesar_Encrypte_Load(object sender, EventArgs e)
        {

        }

        private void click_Click(object sender, EventArgs e)
        {
            //to make the code empty after each click
            code = "";

            //to not let continue if text null
            if (Text.Text == "" || Key.Text == "") return;

            int key =-1;
            //to make sure the text box is only a number 
            if (Key.Text.All(char.IsDigit) && Key.Text !="" )
                key = int.Parse(Key.Text);
            else
            {
                MessageBox.Show("Key must only contain a number");
                return;
            }
            string mes = Text.Text;
            

            for (int i = 0; i < mes.Length; i++)
            {
                if (!char.IsLetter(mes[i]))
                {
                    code += mes[i];
                    continue;
                }

                int newPos = ((mes[i]-'a') + key) % 26;

                code += (char)(newPos + 'a');
            }
            Cipher.Text = code;
        }

        private void shift_Click(object sender, EventArgs e)
        {

        }

        private void Key_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
