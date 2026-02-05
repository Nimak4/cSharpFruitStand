namespace FruitStand
{
    public partial class Form1 : Form
    {
        // Declaring totalAmount
        decimal totalAmount = 0.00m;

        public Form1()
        {
            InitializeComponent();
            // Changing the "total amount" label to a string of the decimal of totalAmount, it shouuuld be $0.00 by default (cause of "C" setting it to currency!)
            labelTotalAmount.Text = totalAmount.ToString("C");
        }

        private void labelTotalAmount_Click(object sender, EventArgs e)
        {
            // <.< an accident
        }

        private void pictureBanana_Click(object sender, EventArgs e)
        {
            // the picture(fruit)_Clicks are all events that happen when you click on a fruit! They should add the corresponding number to totalAmount and then update the display!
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
            // sets totalAmount to 0!
            totalAmount = 0.00m;
            labelTotalAmount.Text = totalAmount.ToString("C");
        }
    }
}
