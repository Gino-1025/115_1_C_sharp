namespace PrintShop
{
    partial class Form1
    {
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            textBox1 = new System.Windows.Forms.TextBox();
            radioButton1 = new System.Windows.Forms.RadioButton();
            checkBox1 = new System.Windows.Forms.CheckBox();
            button1 = new System.Windows.Forms.Button();
            button2 = new System.Windows.Forms.Button();
            label2 = new System.Windows.Forms.Label();
            radioButton3 = new System.Windows.Forms.RadioButton();
            label3 = new System.Windows.Forms.Label();
            label4 = new System.Windows.Forms.Label();
            label5 = new System.Windows.Forms.Label();
            printCostLabel = new System.Windows.Forms.Label();
            bindingCostLabel = new System.Windows.Forms.Label();
            totalCostLabel = new System.Windows.Forms.Label();
            errorProvider1 = new System.Windows.Forms.ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new System.Drawing.Point(221, 170);
            textBox1.Name = "textBox1";
            textBox1.Size = new System.Drawing.Size(150, 30);
            textBox1.TabIndex = 0;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Checked = true;
            radioButton1.Location = new System.Drawing.Point(38, 257);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new System.Drawing.Size(71, 27);
            radioButton1.TabIndex = 1;
            radioButton1.TabStop = true;
            radioButton1.Text = "黑白";
            radioButton1.UseVisualStyleBackColor = true;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new System.Drawing.Point(38, 325);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new System.Drawing.Size(194, 27);
            checkBox1.TabIndex = 3;
            checkBox1.Text = "加購裝訂(每筆10元)";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.ForeColor = System.Drawing.Color.Black;
            button1.Location = new System.Drawing.Point(38, 396);
            button1.Name = "button1";
            button1.Size = new System.Drawing.Size(112, 34);
            button1.TabIndex = 4;
            button1.Text = "試算";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new System.Drawing.Point(221, 396);
            button2.Name = "button2";
            button2.Size = new System.Drawing.Size(112, 34);
            button2.TabIndex = 5;
            button2.Text = "清除";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new System.Drawing.Point(38, 170);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(147, 23);
            label2.TabIndex = 7;
            label2.Text = "列印張數(1~100)";
            // 
            // radioButton3
            // 
            radioButton3.AutoSize = true;
            radioButton3.Location = new System.Drawing.Point(199, 257);
            radioButton3.Name = "radioButton3";
            radioButton3.Size = new System.Drawing.Size(71, 27);
            radioButton3.TabIndex = 8;
            radioButton3.TabStop = true;
            radioButton3.Text = "彩色";
            radioButton3.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new System.Drawing.Point(38, 470);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(82, 23);
            label3.TabIndex = 9;
            label3.Text = "每張單價";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new System.Drawing.Point(38, 505);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(64, 23);
            label4.TabIndex = 10;
            label4.Text = "裝訂費";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new System.Drawing.Point(38, 540);
            label5.Name = "label5";
            label5.Size = new System.Drawing.Size(82, 23);
            label5.TabIndex = 11;
            label5.Text = "應付金額";
            // 
            // printCostLabel
            // 
            printCostLabel.AutoSize = true;
            printCostLabel.Location = new System.Drawing.Point(221, 470);
            printCostLabel.Name = "printCostLabel";
            printCostLabel.Size = new System.Drawing.Size(29, 23);
            printCostLabel.TabIndex = 12;
            printCostLabel.Text = "—";
            // 
            // bindingCostLabel
            // 
            bindingCostLabel.AutoSize = true;
            bindingCostLabel.Location = new System.Drawing.Point(221, 505);
            bindingCostLabel.Name = "bindingCostLabel";
            bindingCostLabel.Size = new System.Drawing.Size(29, 23);
            bindingCostLabel.TabIndex = 13;
            bindingCostLabel.Text = "—";
            // 
            // totalCostLabel
            // 
            totalCostLabel.AutoSize = true;
            totalCostLabel.Location = new System.Drawing.Point(221, 540);
            totalCostLabel.Name = "totalCostLabel";
            totalCostLabel.Size = new System.Drawing.Size(29, 23);
            totalCostLabel.TabIndex = 14;
            totalCostLabel.Text = "—";
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // Form1
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(11F, 23F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1257, 690);
            Controls.Add(radioButton3);
            Controls.Add(totalCostLabel);
            Controls.Add(bindingCostLabel);
            Controls.Add(printCostLabel);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(checkBox1);
            Controls.Add(radioButton1);
            Controls.Add(textBox1);
            Margin = new System.Windows.Forms.Padding(5);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RadioButton radioButton3;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label printCostLabel;
        private System.Windows.Forms.Label bindingCostLabel;
        private System.Windows.Forms.Label totalCostLabel;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.ComponentModel.IContainer components;
    }
}
