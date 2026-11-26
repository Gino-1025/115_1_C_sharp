using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Total_Sales
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            // 建立並初始化表單上的所有元件。
            InitializeComponent();
        }

        private void calculateButton_Click(object sender, EventArgs e)
        {
            // 按下計算按鈕後，讀取銷售資料並計算總額。
            try
            {
                StreamReader inputFile;
                decimal total = 0m;// 儲存總銷售額
                decimal sales;
                //inputFile = File.OpenText("Sales.txt");

                if (openFile.ShowDialog() == DialogResult.OK)
                {
                    inputFile = File.OpenText(openFile.FileName);

                    while (!inputFile.EndOfStream)
                    {
                        if (decimal.TryParse(inputFile.ReadLine(), out sales))
                        {
                            total += sales;
                        }
                        else
                        {
                            MessageBox.Show("檔案中包含無效的銷售額數據");
                            inputFile.Close();
                            return;
                        }
                    }
                    inputFile.Close();
                    totalLabel.Text = total.ToString("c");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // 關閉目前的表單。
            this.Close();
        }

        private void openFileDialog1_FileOk(object sender, CancelEventArgs e)
        {

        }
    }
}
