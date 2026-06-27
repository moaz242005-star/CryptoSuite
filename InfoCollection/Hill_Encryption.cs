using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InfoCollection
{
    public partial class Hill_Encryption : UserControl
    {
        public Hill_Encryption()
        {
            InitializeComponent();
        }

        private void Hill_Encryption_Load(object sender, EventArgs e)
        {

        }

        private void click_Click(object sender, EventArgs e)
        {

            //to not let continue if text null
            if (Text.Text == "" || Key.Text == "") return;

            if (!Text.Text.All(char.IsLetter))
            {
                MessageBox.Show("Cipher must only contain letters");
                return;
            }

            string key = "";
            //to make sure the text box is only a number 
            if (Key.Text.All(char.IsLetter))
                key = Key.Text.ToLower();

            else
            {
                MessageBox.Show("Key must only contain a number");
                return;
            }

            int[] arrkey = Utils.StrToInt(key);

            int index = (arrkey[0] * arrkey[3] - arrkey[1] * arrkey[2]) % 26;
            if (index < 0) index += 26;

            if (key.Length != 4)
            {
                MessageBox.Show("Key must contain exactly 4 characters!");
                return;
            }

            if (Utils.GCD(index) != 1)
            {
                MessageBox.Show("Invalid Key");
                return;
            }

            //message defination
            string mes = Text.Text;
            mes = mes.ToLower();

            if (mes.Length % 2 == 1) mes += 'x';
            int[] arrmes = Utils.StrToInt(mes);

            Cipher.Text = Utils.IntToStr(Utils.multi(arrkey, arrmes));
        }
    }
}
