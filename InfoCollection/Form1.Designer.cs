namespace InfoCollection
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            click = new Button();
            user = new TextBox();
            pass = new TextBox();
            warning = new TextBox();
            perc = new TextBox();
            cool = new TextBox();
            showb = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            skip = new Button();
            SuspendLayout();
            // 
            // click
            // 
            click.Anchor = AnchorStyles.None;
            click.Location = new Point(335, 347);
            click.Name = "click";
            click.Size = new Size(268, 55);
            click.TabIndex = 0;
            click.Text = "click";
            click.UseVisualStyleBackColor = true;
            click.Click += click_Click;
            // 
            // user
            // 
            user.Anchor = AnchorStyles.None;
            user.Font = new Font("Segoe UI", 13.8461533F, FontStyle.Regular, GraphicsUnit.Point, 0);
            user.Location = new Point(253, 110);
            user.Name = "user";
            user.PlaceholderText = "Username";
            user.Size = new Size(449, 41);
            user.TabIndex = 1;
            // 
            // pass
            // 
            pass.Anchor = AnchorStyles.None;
            pass.Font = new Font("Segoe UI", 13.8461533F, FontStyle.Regular, GraphicsUnit.Point, 0);
            pass.Location = new Point(253, 188);
            pass.Name = "pass";
            pass.PlaceholderText = "Password";
            pass.Size = new Size(449, 41);
            pass.TabIndex = 2;
            pass.TextChanged += pass_TextChanged;
            // 
            // warning
            // 
            warning.Anchor = AnchorStyles.None;
            warning.BackColor = Color.LightCoral;
            warning.Location = new Point(335, 278);
            warning.Name = "warning";
            warning.Size = new Size(342, 29);
            warning.TabIndex = 3;
            // 
            // perc
            // 
            perc.Anchor = AnchorStyles.None;
            perc.Location = new Point(240, 278);
            perc.Name = "perc";
            perc.Size = new Size(60, 29);
            perc.TabIndex = 4;
            // 
            // cool
            // 
            cool.Anchor = AnchorStyles.None;
            cool.BackColor = Color.FromArgb(128, 255, 128);
            cool.Location = new Point(335, 278);
            cool.Name = "cool";
            cool.Size = new Size(342, 29);
            cool.TabIndex = 5;
            // 
            // showb
            // 
            showb.Anchor = AnchorStyles.None;
            showb.Location = new Point(670, 191);
            showb.Name = "showb";
            showb.Size = new Size(32, 38);
            showb.TabIndex = 6;
            showb.Text = "👁️";
            showb.UseVisualStyleBackColor = true;
            showb.Click += showb_Click;
            // 
            // timer1
            // 
            timer1.Interval = 2500;
            timer1.Tick += timer1_Tick;
            // 
            // skip
            // 
            skip.Location = new Point(17, 180);
            skip.Name = "skip";
            skip.Size = new Size(116, 179);
            skip.TabIndex = 7;
            skip.Text = "skip";
            skip.UseVisualStyleBackColor = true;
            skip.Click += skip_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(972, 541);
            Controls.Add(skip);
            Controls.Add(showb);
            Controls.Add(cool);
            Controls.Add(perc);
            Controls.Add(warning);
            Controls.Add(pass);
            Controls.Add(user);
            Controls.Add(click);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button click;
        private TextBox user;
        private TextBox pass;
        private TextBox warning;
        private TextBox perc;
        private TextBox cool;
        private Button showb;
        private System.Windows.Forms.Timer timer1;
        private Button skip;
    }
}
