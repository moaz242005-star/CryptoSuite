namespace InfoCollection
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void pass_TextChanged(object sender, EventArgs e)
        {

        }

        private void click_Click(object sender, EventArgs e)
        {
            bool LengthR = false;
            string name = user.Text;
            string password = pass.Text;
            int x = 0;
            cool.Hide();
            warning.Show();
            perc.Show();
            perc.Text = x.ToString() + "/10";
            warning.Width = 332;

            if (password.Length >= 8)
            {
                LengthR = true;
                x += 1;
            }



            bool BigR = false;
            bool smallR = false;
            bool specialR = false;
            bool spaceR = false;
            bool ZedR = false;
            bool nameR = false;
            bool numberR = false;
            int countR = 0;

            char[] special = {
    '!', '@', '#', '$', '%', '^', '&', '*', '(', ')',
    '-', '_', '=', '+', '[', ']', '{', '}', ';', ':',
    '\'', '"', ',', '.', '<', '>', '/', '?', '\\', '|', '`', '~'};


            char[] number = { '1', '2', '3', '4', '5', '6', '7', '8', '9', '0' };

            for (int i = 0; i < password.Length; i++)
            {
                //conditions
                //special char rule
                if (special.Contains(password[i]))
                {
                    specialR = true;
                }

                //number rule
                if (number.Contains(password[i]))
                {
                    numberR = true;
                }

                //bif rule
                if (password[i] == char.ToUpper(password[i]) &&
                char.ToUpper(password[i]) != char.ToLower(password[i]))
                {
                    BigR = true;
                }

                //lower rule
                if (password[i] == char.ToLower(password[i]) &&
                char.ToUpper(password[i]) != char.ToLower(password[i]))
                {
                    smallR = true;
                }
                //space rule
                if (password[i] == ' ') { spaceR = true; }


                if (password[i] == 'z' || password[i] == 'Z')
                {
                    ZedR = true;
                }
                if (number.Contains(password[i]))
                {
                    countR += int.Parse(password[i].ToString());
                }

            }
            if (password.Contains(name))
            {
                nameR = true;
                x++;
            }

            //rate
            if (!spaceR) x++;
            if (BigR) x++;
            if (smallR) x++;
            if (nameR) x++;
            if (ZedR) x++;
            if (numberR) x++;
            if (specialR) x++;
            if (countR == 25) x++;

            perc.Text = x.ToString() + "/10";
            //Implementation
            if (!LengthR)
            {
                warning.Text = "Your password must contain at least 8 letters";
                return;
            }
            if (!BigR)
            {
                warning.Text = "Your password must contain upper letter";
                return;
            }
            if (!smallR)
            {
                warning.Text = "Your password must contain lower letter";
                return;
            }


            if (!specialR)
            {
                warning.Text = "Your password must contain a special character @#$%...";
                return;
            }


            if (!numberR)
            {
                warning.Text = "Your password must contain a number";
                return;
            }


            if (!nameR)
            {
                warning.Text = "your password must contain your name";
                return;
            }


            if (spaceR)
            {
                warning.Text = "your password mustn't contain a space";
                return;
            }


            if (!ZedR)
            {
                warning.Text = "your password must contain Z or z letter";
                return;
            }

            if (countR != 25)
            {
                warning.Width += 100;
                warning.Text = "The sum of the numbers in your password must equal 25";
                return;
            }



            if (LengthR && BigR && smallR && specialR && numberR && nameR && !spaceR && ZedR && countR == 25)
            {
                warning.Hide();
                cool.Show();
                cool.Text = "your password is perfect !!";
                timer1.Start();


            }


        }

        private void Form1_Load(object sender, EventArgs e)
        {

            this.WindowState = FormWindowState.Maximized;
            warning.Hide();
            cool.Hide();
            perc.Hide();
            pass.UseSystemPasswordChar = true;


            click.BackColor = Color.MediumSlateBlue;
            click.ForeColor = Color.White;
            click.FlatStyle = FlatStyle.Flat;
            click.FlatAppearance.BorderSize = 0;
            pass.Height = 50;

        }

        private void showb_Click(object sender, EventArgs e)
        {


            if (pass.UseSystemPasswordChar)
            {
                pass.UseSystemPasswordChar = false;
                showb.Text = "👁";
            }
            else
            {
                pass.UseSystemPasswordChar = true;
                showb.Text = "🚫";
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();
            Collection frm2 = new Collection();
            frm2.Show();
            this.Hide();
        }

        private void skip_Click(object sender, EventArgs e)
        {
            Collection frm2 = new Collection();
            frm2.Show();
            this.Hide();
        }
    }
}
