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

        }
    }
}
public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void btnStart_Click(object sender, EventArgs e)
    {
        int inputValue;

        if (int.TryParse(txtOriginalValue.Text, out inputValue))
        {
            modifyValue(ref inputValue);

            lblModifiedValue.Text = inputValue.ToString();
        }
        else
        {
            MessageBox.Show("請輸入有效的整數值。");
        }
    }

    private void modifyValue(ref int inputValue)
    {
        inputValue *= 10;

        lblModifiedValue.Text = inputValue.ToString();
    }
}