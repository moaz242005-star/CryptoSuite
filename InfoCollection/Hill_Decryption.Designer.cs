namespace InfoCollection
{
    partial class Hill_Decryption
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
            click = new Button();
            Cipher = new TextBox();
            Key = new TextBox();
            Text = new TextBox();
            SuspendLayout();
            // 
            // click
            // 
            click.Anchor = AnchorStyles.None;
            click.BackColor = SystemColors.AppWorkspace;
            click.Location = new Point(166, 325);
            click.Name = "click";
            click.Size = new Size(164, 44);
            click.TabIndex = 23;
            click.Text = "click";
            click.UseVisualStyleBackColor = false;
            click.Click += click_Click;
            // 
            // Cipher
            // 
            Cipher.Anchor = AnchorStyles.None;
            Cipher.BackColor = SystemColors.ButtonHighlight;
            Cipher.Font = new Font("Segoe UI", 13.8461533F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Cipher.Location = new Point(336, 327);
            Cipher.Name = "Cipher";
            Cipher.PlaceholderText = "PlainText";
            Cipher.ReadOnly = true;
            Cipher.Size = new Size(449, 41);
            Cipher.TabIndex = 22;
            // 
            // Key
            // 
            Key.Anchor = AnchorStyles.None;
            Key.Font = new Font("Segoe UI", 13.8461533F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Key.Location = new Point(166, 225);
            Key.Name = "Key";
            Key.PlaceholderText = "Key";
            Key.Size = new Size(377, 41);
            Key.TabIndex = 21;
            // 
            // Text
            // 
            Text.Anchor = AnchorStyles.None;
            Text.Font = new Font("Segoe UI", 13.8461533F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Text.Location = new Point(166, 181);
            Text.Name = "Text";
            Text.PlaceholderText = "Cipher";
            Text.Size = new Size(504, 41);
            Text.TabIndex = 20;
            // 
            // Hill_Decryption
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(click);
            Controls.Add(Cipher);
            Controls.Add(Key);
            Controls.Add(Text);
            Name = "Hill_Decryption";
            Size = new Size(950, 550);
            Load += Hill_Decryption_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button click;
        private TextBox Cipher;
        private TextBox Key;
        private TextBox Text;
    }
}
