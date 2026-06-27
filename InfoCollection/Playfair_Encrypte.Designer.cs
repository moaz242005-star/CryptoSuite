namespace InfoCollection
{
    partial class Playfair_Encrypte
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
            Key = new TextBox();
            mtext = new TextBox();
            SuspendLayout();
            // 
            // Cipher
            // 
            Cipher.Anchor = AnchorStyles.None;
            Cipher.BackColor = SystemColors.ButtonHighlight;
            Cipher.Font = new Font("Segoe UI", 13.8461533F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Cipher.Location = new Point(317, 321);
            Cipher.Name = "Cipher";
            Cipher.PlaceholderText = "Cipher";
            Cipher.ReadOnly = true;
            Cipher.Size = new Size(449, 41);
            Cipher.TabIndex = 10;
            // 
            // click
            // 
            click.Anchor = AnchorStyles.None;
            click.BackColor = SystemColors.AppWorkspace;
            click.Location = new Point(147, 318);
            click.Name = "click";
            click.Size = new Size(164, 44);
            click.TabIndex = 9;
            click.Text = "click";
            click.UseVisualStyleBackColor = false;
            click.Click += click_Click;
            // 
            // Text
            // 
            Text.Anchor = AnchorStyles.None;
            Text.Font = new Font("Segoe UI", 13.8461533F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Text.Location = new Point(196, 172);
            Text.Name = "Text";
            Text.PlaceholderText = "Text";
            Text.Size = new Size(504, 41);
            Text.TabIndex = 7;
            // 
            // Key
            // 
            Key.Anchor = AnchorStyles.None;
            Key.Font = new Font("Segoe UI", 13.8461533F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Key.Location = new Point(196, 216);
            Key.Name = "Key";
            Key.PlaceholderText = "Key";
            Key.Size = new Size(377, 41);
            Key.TabIndex = 8;
            // 
            // mtext
            // 
            mtext.Location = new Point(15, 172);
            mtext.Multiline = true;
            mtext.Name = "mtext";
            mtext.ReadOnly = true;
            mtext.Size = new Size(175, 137);
            mtext.TabIndex = 11;
            // 
            // Playfair_Encrypte
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            Controls.Add(mtext);
            Controls.Add(Cipher);
            Controls.Add(click);
            Controls.Add(Key);
            Controls.Add(Text);
            Name = "Playfair_Encrypte";
            Size = new Size(950, 550);
            Load += Playfair_Encrypte_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox Cipher;
        private Button click;
        private TextBox Text;
        private TextBox Key;
        private TextBox mtext;
    }
}
