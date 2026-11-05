namespace StringCompare
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label string1Label;
        private System.Windows.Forms.Label string2Label;
        private System.Windows.Forms.TextBox string1TextBox;
        private System.Windows.Forms.TextBox string2TextBox;
        private System.Windows.Forms.Button compareButton;
        private System.Windows.Forms.Button exitButton;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 設計工具產生的程式碼

        private void InitializeComponent()
        {
            this.string1Label = new System.Windows.Forms.Label();
            this.string2Label = new System.Windows.Forms.Label();
            this.string1TextBox = new System.Windows.Forms.TextBox();
            this.string2TextBox = new System.Windows.Forms.TextBox();
            this.compareButton = new System.Windows.Forms.Button();
            this.exitButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // string1Label
            // 
            this.string1Label.AutoSize = true;
            this.string1Label.Location = new System.Drawing.Point(45, 42);
            this.string1Label.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.string1Label.Name = "string1Label";
            this.string1Label.Size = new System.Drawing.Size(52, 18);
            this.string1Label.TabIndex = 0;
            this.string1Label.Text = "字串1";
            // 
            // string2Label
            // 
            this.string2Label.AutoSize = true;
            this.string2Label.Location = new System.Drawing.Point(45, 94);
            this.string2Label.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.string2Label.Name = "string2Label";
            this.string2Label.Size = new System.Drawing.Size(52, 18);
            this.string2Label.TabIndex = 1;
            this.string2Label.Text = "字串2";
            // 
            // string1TextBox
            // 
            this.string1TextBox.Location = new System.Drawing.Point(129, 38);
            this.string1TextBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.string1TextBox.Name = "string1TextBox";
            this.string1TextBox.Size = new System.Drawing.Size(320, 29);
            this.string1TextBox.TabIndex = 2;
            // 
            // string2TextBox
            // 
            this.string2TextBox.Location = new System.Drawing.Point(129, 90);
            this.string2TextBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.string2TextBox.Name = "string2TextBox";
            this.string2TextBox.Size = new System.Drawing.Size(320, 29);
            this.string2TextBox.TabIndex = 3;
            // 
            // compareButton
            // 
            this.compareButton.Location = new System.Drawing.Point(129, 144);
            this.compareButton.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.compareButton.Name = "compareButton";
            this.compareButton.Size = new System.Drawing.Size(129, 38);
            this.compareButton.TabIndex = 4;
            this.compareButton.Text = "比較";
            this.compareButton.UseVisualStyleBackColor = true;
            this.compareButton.Click += new System.EventHandler(this.compareButton_Click);
            // 
            // exitButton
            // 
            this.exitButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.exitButton.Location = new System.Drawing.Point(289, 144);
            this.exitButton.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.exitButton.Name = "exitButton";
            this.exitButton.Size = new System.Drawing.Size(129, 38);
            this.exitButton.TabIndex = 5;
            this.exitButton.Text = "離開";
            this.exitButton.UseVisualStyleBackColor = true;
            this.exitButton.Click += new System.EventHandler(this.exitButton_Click);
            // 
            // Form1
            // 
            this.AcceptButton = this.compareButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.exitButton;
            this.ClientSize = new System.Drawing.Size(501, 216);
            this.Controls.Add(this.exitButton);
            this.Controls.Add(this.compareButton);
            this.Controls.Add(this.string2TextBox);
            this.Controls.Add(this.string1TextBox);
            this.Controls.Add(this.string2Label);
            this.Controls.Add(this.string1Label);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "字串比較";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
    }
}

