using System.Windows.Forms;

namespace PrintShop
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, System.EventArgs e)
        {
            errorProvider1.Clear();

            if (!int.TryParse(textBox1.Text, out int pages) || pages < 1 || pages > 100)
            {
                errorProvider1.SetError(textBox1, "請輸入 1 到 100 之間的整數。");
                printCostLabel.Text = "—";
                bindingCostLabel.Text = "—";
                totalCostLabel.Text = "—";
                textBox1.Focus();
                return;
            }

            int unitPrice = radioButton3.Checked ? 5 : 2;
            int printCost = pages * unitPrice;
            int bindingCost = checkBox1.Checked ? 10 : 0;

            printCostLabel.Text = $"{unitPrice} 元";
            bindingCostLabel.Text = $"{bindingCost} 元";
            totalCostLabel.Text = $"{printCost + bindingCost} 元";
        }

        private void button2_Click(object sender, System.EventArgs e)
        {
            textBox1.Clear();
            radioButton1.Checked = true;
            checkBox1.Checked = false;
            errorProvider1.Clear();
            printCostLabel.Text = "—";
            bindingCostLabel.Text = "—";
            totalCostLabel.Text = "—";
            textBox1.Focus();
        }

        private void label1_Click(object sender, System.EventArgs e)
        {

        }
    }
}
