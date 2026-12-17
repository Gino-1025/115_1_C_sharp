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

namespace North_America
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void getCountriesButton_Click(object sender, EventArgs e)
        {
            string filename;
            GetFileName(out filename);

            GetCountries(filename);
        }

        private void GetFileName(out string filename)
        {
            if (openFile.ShowDialog() == DialogResult.OK) 
            {
                filename = openFile.FileName;
            }
            else
            {
                filename = string.Empty;
            }
        }

        private void GetCountries(string filename)
        {
            try
            {
                string countryName;
                StreamReader inputFile = File.OpenText(filename);

                countriesListBox.Items.Clear();

                while (!inputFile.EndOfStream)
                {
                    countryName = inputFile.ReadLine();
                    countriesListBox.Items.Add(countryName);
                }
                inputFile.Close();
            }
            catch(Exception ex)
            {
                MessageBox.Show($"發生錯誤:{ex.Message}","錯誤",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }
        private void exitButton_Click(object sender, EventArgs e)
        {
            // 關閉目前的表單。
            this.Close();
        }

    }
}
