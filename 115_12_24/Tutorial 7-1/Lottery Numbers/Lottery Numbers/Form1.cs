using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lottery_Numbers
{
    public partial class Form1 : Form
    {
        private TextBox name1TextBox;
        private TextBox name2TextBox;
        private TextBox name3TextBox;

        public Form1()
        {
            
            InitializeComponent();
        }

        private void generateButton_Click(object sender, EventArgs e)
        {
           
            int[] lotteryNumber = new int[5];
            Label[] showLables = new Label[] { firstLabel, secondLabel, thirdLabel, fourthLabel, fifthLabel };

            Random random = new Random();
            for (int i = 0; i < lotteryNumber.Length; i++)
            {
                // 這裡應該有指派或其他有效的陳述式，例如產生亂數
                lotteryNumber[i] = random.Next(1, 50); // 假設樂透號碼範圍為 1~49
            }
            for (int i = 0; i < lotteryNumber.Length; i++)
            {
                showLables[i].Text = lotteryNumber[i].ToString();
            }

            // 下方這段程式碼缺少 inputNames 和 names 的宣告，請確認這些變數已正確宣告與初始化
            // for (int index = 0; index < 3; index++)
            // {
            //     names[index] = inputNames[index].Text;
            // }
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            
            this.Close();
        }

        private void thirdLabel_Click(object sender, EventArgs e)
        {
        
        }
    }
}
