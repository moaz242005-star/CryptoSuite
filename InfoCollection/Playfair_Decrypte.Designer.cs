namespace InfoCollection
{
    partial class Playfair_Decrypte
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
            Key = new TextBox();
            Text = new TextBox();
            click = new Button();
            textBox1 = new TextBox();
            SuspendLayout();
            // 
            // Cipher
            // 
            Cipher.Anchor = AnchorStyles.None;
            Cipher.BackColor = SystemColors.ButtonHighlight;
            Cipher.Font = new Font("Segoe UI", 13.8461533F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Cipher.Location = new Point(336, 329);
            Cipher.Name = "Cipher";
            Cipher.PlaceholderText = "Cipher";
            Cipher.ReadOnly = true;
            Cipher.Size = new Size(449, 41);
            Cipher.TabIndex = 14;
            // 
            // Key
            // 
            Key.Anchor = AnchorStyles.None;
            Key.Font = new Font("Segoe UI", 13.8461533F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Key.Location = new Point(215, 224);
            Key.Name = "Key";
            Key.PlaceholderText = "Key";
            Key.Size = new Size(377, 41);
            Key.TabIndex = 12;
            // 
            // Text
            // 
            Text.Anchor = AnchorStyles.None;
            Text.Font = new Font("Segoe UI", 13.8461533F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Text.Location = new Point(215, 180);
            Text.Name = "Text";
            Text.PlaceholderText = "Text";
            Text.Size = new Size(504, 41);
            Text.TabIndex = 11;
            // 
            // click
            // 
            click.Anchor = AnchorStyles.None;
            click.BackColor = SystemColors.AppWorkspace;
            click.Location = new Point(166, 331);
            click.Name = "click";
            click.Size = new Size(164, 44);
            click.TabIndex = 15;
            click.Text = "click";
            click.UseVisualStyleBackColor = false;
            click.Click += click_Click_1;
            // 
            // textBox1
            // 
            textBox1.Anchor = AnchorStyles.None;
            textBox1.BackColor = SystemColors.ButtonFace;
            textBox1.Enabled = false;
            textBox1.Font = new Font("Segoe UI", 23.8153839F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(292, 45);
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(382, 65);
            textBox1.TabIndex = 18;
            textBox1.Text = "Playfair Cipher";
            // 
            // Playfair_Decrypte
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(textBox1);
            Controls.Add(click);
            Controls.Add(Cipher);
            Controls.Add(Key);
            Controls.Add(Text);
            Name = "Playfair_Decrypte";
            Size = new Size(950, 550);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox Cipher;
        private TextBox Key;
        private TextBox Text;
        private Button click;
        private TextBox textBox1;
    }
}
