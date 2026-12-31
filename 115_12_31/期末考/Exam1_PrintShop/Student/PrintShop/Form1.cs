using System.Windows.Forms;

namespace PrintShop
{
    public partial class Form1 : Form
    {
        private const int BindingPrice = 10;

        public Form1()
        {
            InitializeComponent();
        }

        private void calculateButton_Click(object sender, System.EventArgs e)
        {
            if (!int.TryParse(pageCountTextBox.Text, out int pageCount) || pageCount < 1 || pageCount > 100)
            {
                errorLabel.Text = "請輸入 1 到 100 之間的整數。";
                ResetResults();
                return;
            }

            int pricePerPage;
            if (blackWhiteRadioButton.Checked)
            {
                if (pageCount >= 30)
                {
                    pricePerPage = 1;
                }
                else
                {
                    pricePerPage = 2;
                }
            }
            else
            {
                pricePerPage = 5;
            }



            int bindingFee; if (bindingCheckBox.Checked)
            {
                bindingFee = BindingPrice;
            }
            else
            {
                bindingFee = 0;
              
            }

            errorLabel.Text = string.Empty;
            pagePriceResultLabel.Text = $"{pricePerPage} 元";
            bindingFeeResultLabel.Text = $"{bindingFee} 元";
            totalResultLabel.Text = $"{pageCount * pricePerPage + bindingFee} 元";
        }

        private void clearButton_Click(object sender, System.EventArgs e)
        {
            pageCountTextBox.Clear();
            errorLabel.Text = string.Empty;
            blackWhiteRadioButton.Checked = true;
            bindingCheckBox.Checked = false;
            ResetResults();
        }

        private void ResetResults()
        {
            pagePriceResultLabel.Text = "—";
            bindingFeeResultLabel.Text = "—";
            totalResultLabel.Text = "—";
        }
    }
}
