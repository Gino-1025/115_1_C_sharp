using System;
using System.Windows.Forms;

namespace Fuel_Economy
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void calculateButton_Click(object sender, EventArgs e)
        {
            double km;
            double liters;

            if (!double.TryParse(kmTextBox.Text, out km) || km <= 0)
            {
                MessageBox.Show("請輸入大於 0 的公里數。", "輸入錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                kmTextBox.Focus();
                return;
            }

            if (!double.TryParse(literTextBox.Text, out liters) || liters <= 0)
            {
                MessageBox.Show("請輸入大於 0 的公升數。", "輸入錯誤", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                literTextBox.Focus();
                return;
            }

            kmplLabel.Text = (km / liters).ToString("F2") + "公里/公升";
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // 關閉表單。
            this.Close();
        }
    }
}
