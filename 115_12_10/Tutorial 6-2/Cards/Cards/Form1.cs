using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cards
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void showCardButton_Click(object sender, EventArgs e)
        {
            if (cardListBox.SelectedIndex >= 0)
            {
                switch (cardListBox.SelectedIndex)
                {
                    case 0:
                        ShowAceSpades();
                        break;
                    case 1:
                        ShowTenHearts();
                        break;
                    case 2:
                        ShowKingClubs();
                        break;
                    default:
                        MessageBox.Show("未知的牌", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                }
            }
            else
            {
                MessageBox.Show("請選擇一張牌", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void ShowAceSpades()
        {
            this.aceSpadesPictureBox.Visible = true;
            this.tenHeartsPictureBox.Visible = false;
            this.kingClubsPictureBox.Visible = false;
        }

        private void ShowTenHearts()
        {
            this.aceSpadesPictureBox.Visible = false;
            this.tenHeartsPictureBox.Visible = true;
            this.kingClubsPictureBox.Visible = false;
        }

        private void ShowKingClubs()
        {
            this.aceSpadesPictureBox.Visible = false;
            this.tenHeartsPictureBox.Visible = false;
            this.kingClubsPictureBox.Visible = true;
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // Close the form.
            this.Close();
        }
    }
}
