namespace FruitStand
{
    public partial class Form1 : Form
    {
        decimal totalAmount = 0.00m;

        public Form1()
        {
            InitializeComponent();
            // Declaring totalAmount
            labelTotalAmount.Text = totalAmount.ToString("C");
        }

        private void labelTotalAmount_Click(object sender, EventArgs e)
        {

        }

        private void pictureBanana_Click(object sender, EventArgs e)
        {
            totalAmount = totalAmount + 0.65m;
            labelTotalAmount.Text = totalAmount.ToString("C");
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void pictureApple_Click(object sender, EventArgs e)
        {
            totalAmount = totalAmount + 1.35m;
            labelTotalAmount.Text = totalAmount.ToString("C");
        }

        private void pictureOrange_Click(object sender, EventArgs e)
        {
            totalAmount = totalAmount + 1.60m;
            labelTotalAmount.Text = totalAmount.ToString("C");
        }

        private void picturePear_Click(object sender, EventArgs e)
        {
            totalAmount = totalAmount + 1.20m;
            labelTotalAmount.Text = totalAmount.ToString("C");
        }

        private void buttonReset_Click(object sender, EventArgs e)
        {
            totalAmount = 0.00m;
            labelTotalAmount.Text = totalAmount.ToString("C");
        }
    }
}
