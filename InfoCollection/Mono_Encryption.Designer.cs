namespace InfoCollection
{
    partial class Mono_Encryption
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
            Chan = new Button();
            SuspendLayout();
            // 
            // Cipher
            // 
            Cipher.Anchor = AnchorStyles.None;
            Cipher.BackColor = SystemColors.ButtonHighlight;
            Cipher.Font = new Font("Segoe UI", 13.8461533F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Cipher.Location = new Point(336, 328);
            Cipher.Name = "Cipher";
            Cipher.PlaceholderText = "Cipher";
            Cipher.ReadOnly = true;
            Cipher.Size = new Size(449, 41);
            Cipher.TabIndex = 18;
            // 
            // click
            // 
            click.Anchor = AnchorStyles.None;
            click.BackColor = SystemColors.AppWorkspace;
            click.Location = new Point(166, 325);
            click.Name = "click";
            click.Size = new Size(164, 44);
            click.TabIndex = 17;
            click.Text = "click";
            click.UseVisualStyleBackColor = false;
            click.Click += click_Click;
            // 
            // Key
            // 
            Key.Anchor = AnchorStyles.None;
            Key.Font = new Font("Segoe UI", 13.8461533F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Key.Location = new Point(169, 235);
            Key.Name = "Key";
            Key.PlaceholderText = "Key";
            Key.Size = new Size(463, 41);
            Key.TabIndex = 16;
            // 
            // Text
            // 
            Text.Anchor = AnchorStyles.None;
            Text.Font = new Font("Segoe UI", 13.8461533F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Text.Location = new Point(166, 182);
            Text.Name = "Text";
            Text.PlaceholderText = "Text";
            Text.Size = new Size(520, 41);
            Text.TabIndex = 15;
            // 
            // Chan
            // 
            Chan.Anchor = AnchorStyles.None;
            Chan.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Chan.Font = new Font("Segoe UI", 18.2769222F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Chan.ImageAlign = ContentAlignment.TopCenter;
            Chan.Location = new Point(635, 226);
            Chan.Margin = new Padding(0);
            Chan.Name = "Chan";
            Chan.Size = new Size(51, 52);
            Chan.TabIndex = 19;
            Chan.Text = "🔄️";
            Chan.TextAlign = ContentAlignment.TopCenter;
            Chan.UseVisualStyleBackColor = true;
            Chan.Click += Chan_Click;
            // 
            // Mono_Encryption
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackColor = SystemColors.ActiveCaption;
            Controls.Add(Chan);
            Controls.Add(Cipher);
            Controls.Add(click);
            Controls.Add(Key);
            Controls.Add(Text);
            Name = "Mono_Encryption";
            Size = new Size(950, 550);
            Load += Mono_Encryption_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox Cipher;
        private Button click;
        private TextBox Key;
        private TextBox Text;
        private Button Chan;
    }
}
