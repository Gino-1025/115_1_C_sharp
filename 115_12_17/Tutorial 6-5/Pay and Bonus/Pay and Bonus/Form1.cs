using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pay_and_Bonus
{
    public partial class Form1 : Form
    {
        // 設定退休金提撥比例為 5%。
        private const decimal CONTRIB_RATE = 0.05m;

        public Form1()
        {
            // 初始化表單上的所有控制項。
            InitializeComponent();
        }

        private void calculateButton_Click(object sender, EventArgs e)
        {
            decimal grossPay=0m,bonus=0m;

            if(InputIsValid(ref grossPay, ref bonus))
            {
                // 依總薪資與獎金計算退休金提撥金額。
                decimal contribution = CalculateContribution(grossPay, bonus);
                contributionLabel.Text = contribution.ToString("C");
            }
        }


        private bool InputIsValid(ref decimal grossPay, ref decimal bonus)
        {
            bool isValid = true;
            if(decimal.TryParse(grossPayTextBox.Text, out grossPay))
            {
                if(decimal.TryParse(bonusTextBox.Text, out bonus))
                {
                    isValid = true;
                }
                else
                {
                    isValid = false;
                    MessageBox.Show("獎金格式錯誤");
                }
            }
            else
            {
                isValid = false;
                    MessageBox.Show("總薪資格式錯誤");
            }
            return isValid;
        }

        private void clearInterface()
        {
            grossPayTextBox.Clear();
            bonusTextBox.Clear();
            contributionLabel.Text = string.Empty;

            grossPayTextBox.Focus();
        }

        // 將總薪資與獎金相加，再乘以退休金提撥比例。
        private decimal CalculateContribution(decimal grossPay, decimal bonus)
        {
            return (grossPay + bonus) * CONTRIB_RATE;
        }
        private void exitButton_Click(object sender, EventArgs e)
        {
            // 關閉目前的表單。
            this.Close();
        }
    }
}
