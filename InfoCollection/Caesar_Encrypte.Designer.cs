namespace InfoCollection
{
    partial class Caesar_Encrypte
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
            Key = new TextBox();
            Text = new TextBox();
            click = new Button();
            Cipher = new TextBox();
            SuspendLayout();
            // 
            // Key
            // 
            Key.Anchor = AnchorStyles.None;
            Key.Font = new Font("Segoe UI", 13.8461533F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Key.Location = new Point(636, 182);
            Key.Name = "Key";
            Key.PlaceholderText = "Key";
            Key.Size = new Size(65, 41);
            Key.TabIndex = 4;
            Key.TextChanged += Key_TextChanged;
            // 
            // Text
            // 
            Text.Anchor = AnchorStyles.None;
            Text.Font = new Font("Segoe UI", 13.8461533F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Text.Location = new Point(252, 182);
            Text.Name = "Text";
            Text.PlaceholderText = "Text";
            Text.Size = new Size(449, 41);
            Text.TabIndex = 3;
            // 
            // click
            // 
            click.Anchor = AnchorStyles.None;
            click.Location = new Point(345, 334);
            click.Name = "click";
            click.Size = new Size(268, 55);
            click.TabIndex = 5;
            click.Text = "click";
            click.UseVisualStyleBackColor = true;
            click.Click += click_Click;
            // 
            // Cipher
            // 
            Cipher.Anchor = AnchorStyles.None;
            Cipher.BackColor = SystemColors.ButtonHighlight;
            Cipher.Font = new Font("Segoe UI", 13.8461533F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Cipher.Location = new Point(252, 270);
            Cipher.Name = "Cipher";
            Cipher.PlaceholderText = "Cipher";
            Cipher.ReadOnly = true;
            Cipher.Size = new Size(449, 41);
            Cipher.TabIndex = 6;
            // 
            // Caesar_Encrypte
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            Controls.Add(Cipher);
            Controls.Add(click);
            Controls.Add(Key);
            Controls.Add(Text);
            Name = "Caesar_Encrypte";
            Size = new Size(950, 550);
            Load += Caesar_Encrypte_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox Key;
        private TextBox Text;
        private Button click;
        private TextBox Cipher;
    }
}
