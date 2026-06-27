namespace InfoCollection
{
    partial class Caesar_Decrypte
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
            Key = new TextBox();
            Text = new TextBox();
            SuspendLayout();
            // 
            // Cipher
            // 
            Cipher.Anchor = AnchorStyles.None;
            Cipher.BackColor = SystemColors.ButtonHighlight;
            Cipher.Font = new Font("Segoe UI", 13.8461533F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Cipher.Location = new Point(249, 271);
            Cipher.Name = "Cipher";
            Cipher.PlaceholderText = "PlainText";
            Cipher.ReadOnly = true;
            Cipher.Size = new Size(449, 41);
            Cipher.TabIndex = 11;
            // 
            // click
            // 
            click.Anchor = AnchorStyles.None;
            click.Location = new Point(342, 335);
            click.Name = "click";
            click.Size = new Size(268, 55);
            click.TabIndex = 10;
            click.Text = "click";
            click.UseVisualStyleBackColor = true;
            click.Click += click_Click;
            // 
            // Key
            // 
            Key.Anchor = AnchorStyles.None;
            Key.Font = new Font("Segoe UI", 13.8461533F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Key.Location = new Point(633, 183);
            Key.Name = "Key";
            Key.PlaceholderText = "Key";
            Key.Size = new Size(65, 41);
            Key.TabIndex = 9;
            // 
            // Text
            // 
            Text.Anchor = AnchorStyles.None;
            Text.Font = new Font("Segoe UI", 13.8461533F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Text.Location = new Point(252, 182);
            Text.Name = "Text";
            Text.PlaceholderText = "Cipher";
            Text.Size = new Size(449, 41);
            Text.TabIndex = 8;
            // 
            // Caesar_Decrypte
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(Cipher);
            Controls.Add(click);
            Controls.Add(Key);
            Controls.Add(Text);
            Name = "Caesar_Decrypte";
            Size = new Size(950, 550);
            Load += Caesar_Decrypte_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox Cipher;
        private Button click;
        private TextBox Key;
        private TextBox Text;
    }
}
