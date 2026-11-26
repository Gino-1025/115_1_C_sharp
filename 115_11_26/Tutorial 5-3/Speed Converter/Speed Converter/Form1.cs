using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Speed_Converter
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void displayButton_Click(object sender, EventArgs e)
        {
            // 設定速度範圍、間隔與英里換算係數。
            const int START_SPEED = 60;
            const int END_SPEED = 130;
            const int INTERVAL = 10;
            const double CONVERSION_FACTOR = 0.6214;

            // 清除上一次的結果，避免重複顯示。
            outputListBox.Items.Clear();

            // 逐一換算速度，並將結果加入清單。
            for (int kilometerPerHour = START_SPEED;
                 kilometerPerHour <= END_SPEED;
                 kilometerPerHour += INTERVAL)
            {
                double milePerHour = kilometerPerHour * CONVERSION_FACTOR;
                outputListBox.Items.Add(
                    string.Format("{0} 公里/小時 = {1:F2} 英里/小時",
                        kilometerPerHour, milePerHour));
            }
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // 關閉目前的表單。
            this.Close();
        }
    }
}