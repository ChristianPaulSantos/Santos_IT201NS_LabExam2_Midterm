using System;
using System.Windows.Forms;

namespace Example4_Lesson2
{
    public partial class Lesson2_Example4 : Form
    {
        public Lesson2_Example4()
        {
            InitializeComponent();
        }

        private void displayTxtbox(string itemname, string price)
        {
            itemnameTxtbox.Text = itemname;
            priceTxtbox.Text = price;
        }

        private void quantityTxtbox()
        {
            qtyTxtbox.Clear();
            qtyTxtbox.Focus();
        }

        private void pictureBox1_Click(object sender, EventArgs e) { displayTxtbox("Meal A", "90.50"); quantityTxtbox(); }
        private void pictureBox2_Click(object sender, EventArgs e) { displayTxtbox("Meal B", "120.50"); quantityTxtbox(); }
        private void pictureBox3_Click(object sender, EventArgs e) { displayTxtbox("Meal C", "88.50"); quantityTxtbox(); }
        private void pictureBox4_Click(object sender, EventArgs e) { displayTxtbox("Meal D", "100.50"); quantityTxtbox(); }
        private void pictureBox5_Click(object sender, EventArgs e) { displayTxtbox("Meal 1", "95.00"); quantityTxtbox(); }
        private void pictureBox6_Click(object sender, EventArgs e) { displayTxtbox("Meal 2", "120.50"); quantityTxtbox(); }
        private void pictureBox7_Click(object sender, EventArgs e) { displayTxtbox("Meal 3", "120.50"); quantityTxtbox(); }
        private void pictureBox8_Click(object sender, EventArgs e) { displayTxtbox("Meal 4", "120.50"); quantityTxtbox(); }
        private void pictureBox9_Click(object sender, EventArgs e) { displayTxtbox("Meal Combo A", "120.50"); quantityTxtbox(); }
        private void pictureBox10_Click(object sender, EventArgs e) { displayTxtbox("Meal Budget A", "110"); quantityTxtbox(); }
        private void pictureBox11_Click(object sender, EventArgs e) { displayTxtbox("Meal Solo A", "190.50"); quantityTxtbox(); }
        private void pictureBox12_Click(object sender, EventArgs e) { displayTxtbox("Meal Double A", "220.50"); quantityTxtbox(); }
        private void pictureBox13_Click(object sender, EventArgs e) { displayTxtbox("Meal Couple A", "100.99"); quantityTxtbox(); }
        private void pictureBox14_Click(object sender, EventArgs e) { displayTxtbox("Meal Friend A", "129.70"); quantityTxtbox(); }
        private void pictureBox15_Click(object sender, EventArgs e) { displayTxtbox("Meal Combo D", "220.50"); quantityTxtbox(); }

        private void calculateBtn_Click(object sender, EventArgs e)
        {
            try
            {
                double price = Convert.ToDouble(priceTxtbox.Text);
                int qty = Convert.ToInt32(qtyTxtbox.Text);
                double amountPaid = price * qty;
                double cashGiven = Convert.ToDouble(cashGivenTxtbox.Text);
                double change = cashGiven - amountPaid;
                amountPaidTxtbox.Text = amountPaid.ToString("n");
                changeTxtbox.Text = change.ToString("n");
            }
            catch (Exception) { MessageBox.Show("Invalid input."); }
        }

        private void newBtn_Click(object sender, EventArgs e)
        {
            itemnameTxtbox.Text = "";
            priceTxtbox.Text = "";
            qtyTxtbox.Text = "";
            amountPaidTxtbox.Text = "";
            cashGivenTxtbox.Text = "";
            changeTxtbox.Text = "";
        }
    }
}
