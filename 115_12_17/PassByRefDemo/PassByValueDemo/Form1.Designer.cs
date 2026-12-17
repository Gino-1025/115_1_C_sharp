namespace PassByValueDemo
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private Label labelOriginal;
        private Label labelModified;
        private TextBox textBoxOriginal;
        private Label labelModifiedValue;
        private Button buttonStart;
        private Label labelModifying;
        private Label labelModifyingValue;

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
            labelOriginal = new Label();
            labelModified = new Label();
            textBoxOriginal = new TextBox();
            labelModifiedValue = new Label();
            buttonStart = new Button();
            labelModifying = new Label();
            labelModifyingValue = new Label();
            SuspendLayout();
            // 
            // labelOriginal
            // 
            labelOriginal.AutoSize = true;
            labelOriginal.Location = new Point(80, 80);
            labelOriginal.Name = "labelOriginal";
            labelOriginal.Size = new Size(100, 23);
            labelOriginal.TabIndex = 0;
            labelOriginal.Text = "原本的值：";
            // 
            // labelModified
            // 
            labelModified.AutoSize = true;
            labelModified.Location = new Point(80, 140);
            labelModified.Name = "labelModified";
            labelModified.Size = new Size(136, 23);
            labelModified.TabIndex = 1;
            labelModified.Text = "修改過後的值：";
            // 
            // textBoxOriginal
            // 
            textBoxOriginal.Location = new Point(250, 76);
            textBoxOriginal.Name = "textBoxOriginal";
            textBoxOriginal.Size = new Size(250, 30);
            textBoxOriginal.TabIndex = 2;
            // 
            // labelModifiedValue
            // 
            labelModifiedValue.BorderStyle = BorderStyle.FixedSingle;
            labelModifiedValue.Location = new Point(250, 136);
            labelModifiedValue.Name = "labelModifiedValue";
            labelModifiedValue.Size = new Size(250, 27);
            labelModifiedValue.TabIndex = 3;
            // 
            // buttonStart
            // 
            buttonStart.Location = new Point(250, 231);
            buttonStart.Name = "buttonStart";
            buttonStart.Size = new Size(100, 35);
            buttonStart.TabIndex = 4;
            buttonStart.Text = "開始";
            buttonStart.UseVisualStyleBackColor = true;
            buttonStart.Click += buttonStart_Click;
            // 
            // labelModifying
            // 
            labelModifying.AutoSize = true;
            labelModifying.Location = new Point(80, 180);
            labelModifying.Name = "labelModifying";
            labelModifying.Size = new Size(100, 23);
            labelModifying.TabIndex = 5;
            labelModifying.Text = "修改中的值";
            // 
            // labelModifyingValue
            // 
            labelModifyingValue.BorderStyle = BorderStyle.FixedSingle;
            labelModifyingValue.Location = new Point(250, 176);
            labelModifyingValue.Name = "labelModifyingValue";
            labelModifyingValue.Size = new Size(250, 27);
            labelModifyingValue.TabIndex = 6;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(600, 340);
            Controls.Add(buttonStart);
            Controls.Add(labelModifyingValue);
            Controls.Add(labelModifying);
            Controls.Add(labelModifiedValue);
            Controls.Add(textBoxOriginal);
            Controls.Add(labelModified);
            Controls.Add(labelOriginal);
            Name = "Form1";
            Text = "Pass By Value Demo";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
