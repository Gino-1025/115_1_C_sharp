using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StringCompare
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void exitButton_Click(object sender, System.EventArgs e)
        {
            Close();
        }

        private void compareButton_Click(object sender, EventArgs e)
        {
            string string1, strung2;

            string1 = string1TextBox.Text;
            strung2 = string2TextBox.Text;

            if (String.Compare(string1, strung2) == 0)
            {
                MessageBox.Show("兩個字串相同");
            }
            else if (String.Compare(string1, strung2) < 0)
            {
                MessageBox.Show($"{string1}小於{strung2}");
            }
            else
            {
                MessageBox.Show($"{string1}大於{strung2}");
            }
        }
    }
}
