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

namespace Friend_File
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            // 建立表單上的所有控制項。
            InitializeComponent();
        }

        private void writeNameButton_Click(object sender, EventArgs e)
        {
            // 將輸入的姓名附加寫入文字檔案。
            try
            {
                StreamWriter outputFile;
                //outputFile=File.CreateText("Friend.txt");
                outputFile = File.AppendText("Friends.txt");
                outputFile.WriteLine(nameTextBox.Text);
                outputFile.Close();
                MessageBox.Show("姓名已寫入Friends.txt檔案");
            }
            catch (Exception ex)
            {
                // 顯示寫入檔案時發生的錯誤。
                MessageBox.Show("發生錯誤:"+ex.Message);
            }
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // 關閉目前的表單。
            this.Close();
        }
    }
}
