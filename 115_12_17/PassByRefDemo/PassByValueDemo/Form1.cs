namespace PassByValueDemo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonStart_Click(object sender, EventArgs e)
        {
            int inputValue;
            if (int.TryParse(textBoxOriginal.Text, out inputValue))
            {
                ModifyValue(ref inputValue);
                labelModifiedValue.Text = inputValue.ToString();
            }
            else
            {
                MessageBox.Show("請輸入有效的整數值。");
            }
        }

        private void ModifyValue(ref int value)
        {
            value *= 10;
            labelModifyingValue.Text = value.ToString();
            // 在此處修改值的邏輯
        }
    }
}
