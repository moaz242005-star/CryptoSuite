namespace InfoCollection
{
    partial class Affine_Encryption
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Cipher = new TextBox();
            click = new Button();
            Text = new TextBox();
            Affine_a = new TextBox();
            Affine_b = new TextBox();
            Alarm = new TextBox();
            SuspendLayout();
            // 
            // Cipher
            // 
            Cipher.Anchor = AnchorStyles.None;
            Cipher.BackColor = SystemColors.ButtonHighlight;
            Cipher.Font = new Font("Segoe UI", 13.8461533F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Cipher.Location = new Point(220, 257);
            Cipher.Name = "Cipher";
            Cipher.PlaceholderText = "Cipher";
            Cipher.ReadOnly = true;
            Cipher.Size = new Size(492, 41);
            Cipher.TabIndex = 14;
            // 
            // click
            // 
            click.Anchor = AnchorStyles.None;
            click.BackColor = SystemColors.AppWorkspace;
            click.Location = new Point(338, 355);
            click.Name = "click";
            click.Size = new Size(270, 50);
            click.TabIndex = 13;
            click.Text = "click";
            click.UseVisualStyleBackColor = false;
            click.Click += click_Click;
            // 
            // Text
            // 
            Text.Anchor = AnchorStyles.None;
            Text.Font = new Font("Segoe UI", 13.8461533F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Text.Location = new Point(220, 156);
            Text.Name = "Text";
            Text.PlaceholderText = "Text";
            Text.Size = new Size(440, 41);
            Text.TabIndex = 11;
            // 
            // Affine_a
            // 
            Affine_a.Anchor = AnchorStyles.None;
            Affine_a.Location = new Point(691, 137);
            Affine_a.Name = "Affine_a";
            Affine_a.PlaceholderText = "A";
            Affine_a.Size = new Size(62, 29);
            Affine_a.TabIndex = 15;
            // 
            // Affine_b
            // 
            Affine_b.Anchor = AnchorStyles.None;
            Affine_b.Location = new Point(691, 196);
            Affine_b.Name = "Affine_b";
            Affine_b.PlaceholderText = "B";
            Affine_b.Size = new Size(62, 29);
            Affine_b.TabIndex = 16;
            // 
            // Alarm
            // 
            Alarm.Anchor = AnchorStyles.None;
            Alarm.BackColor = Color.IndianRed;
            Alarm.Location = new Point(287, 320);
            Alarm.Name = "Alarm";
            Alarm.Size = new Size(354, 29);
            Alarm.TabIndex = 17;
            // 
            // Affine_Encryption
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            Controls.Add(Alarm);
            Controls.Add(Affine_b);
            Controls.Add(Affine_a);
            Controls.Add(Cipher);
            Controls.Add(click);
            Controls.Add(Text);
            Name = "Affine_Encryption";
            Size = new Size(950, 550);
            Load += Affine_Encryption_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox Cipher;
        private Button click;
        private TextBox Text;
        private TextBox Affine_a;
        private TextBox Affine_b;
        private TextBox Alarm;
    }
}
