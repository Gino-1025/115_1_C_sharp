using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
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
            const int SIZE = 3;
            string[] names = new string[SIZE];
            TextBox[] inputNames = new TextBox[SIZE] { name1TextBox, name2TextBox, name3TextBox };

            for (int index = 0; index < SIZE; index++)
            {
                names[index] = inputNames[index].Text;
            }
            for (int index = 0; index < SIZE; index++)
            {
                MessageBox.Show(names[index]);
            }

        

        }
    }
}
