namespace InfoCollection
{
    partial class Taijitu_Encryption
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
            Key1 = new TextBox();
            Text = new TextBox();
            Key2 = new TextBox();
            SuspendLayout();
            // 
            // click
            // 
            click.Anchor = AnchorStyles.None;
            click.BackColor = SystemColors.AppWorkspace;
            click.Location = new Point(338, 335);
            click.Name = "click";
            click.Size = new Size(198, 58);
            click.TabIndex = 17;
            click.Text = "click";
            click.UseVisualStyleBackColor = false;
            click.Click += click_Click;
            // 
            // Key1
            // 
            Key1.Anchor = AnchorStyles.None;
            Key1.Font = new Font("Segoe UI", 13.8461533F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Key1.Location = new Point(64, 209);
            Key1.Name = "Key1";
            Key1.PlaceholderText = "Cipher1";
            Key1.Size = new Size(606, 41);
            Key1.TabIndex = 16;
            Key1.TextChanged += Key_TextChanged;
            // 
            // Text
            // 
            Text.Anchor = AnchorStyles.None;
            Text.Font = new Font("Segoe UI", 13.8461533F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Text.Location = new Point(166, 162);
            Text.Name = "Text";
            Text.PlaceholderText = "Text";
            Text.Size = new Size(504, 41);
            Text.TabIndex = 15;
            // 
            // Key2
            // 
            Key2.Anchor = AnchorStyles.None;
            Key2.Font = new Font("Segoe UI", 13.8461533F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Key2.Location = new Point(64, 256);
            Key2.Name = "Key2";
            Key2.PlaceholderText = "Cipher2";
            Key2.Size = new Size(606, 41);
            Key2.TabIndex = 19;
            // 
            // Taijitu_Encryption
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            Controls.Add(Key2);
            Controls.Add(click);
            Controls.Add(Key1);
            Controls.Add(Text);
            Name = "Taijitu_Encryption";
            Size = new Size(950, 550);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button click;
        private TextBox Key1;
        private TextBox Text;
        private TextBox Key2;
    }
}
