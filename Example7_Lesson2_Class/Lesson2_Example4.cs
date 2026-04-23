using System;
using System.Windows.Forms;

namespace Example7_Lesson2_Class
{
    public partial class Lesson2_Example4 : Form
    {
        Price_Item_Value price_item_value = new Price_Item_Value();
        Variables variables = new Variables();

        public Lesson2_Example4()
        {
            InitializeComponent();
        }

        private void quantityTxtbox()
        {
            qtyTxtbox.Clear();
            qtyTxtbox.Focus();
        }

        public void GetPriceItemValue()
        {
            itemnameTxtbox.Text = (price_item_value.GetItemName());
            priceTxtbox.Text = (price_item_value.GetPrice());
        }

        private void pictureBox1_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue("Meal A", "90.50"); GetPriceItemValue(); quantityTxtbox(); }
        private void pictureBox2_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue("Meal B", "120.50"); GetPriceItemValue(); quantityTxtbox(); }
        private void pictureBox3_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue("Meal C", "88.50"); GetPriceItemValue(); quantityTxtbox(); }
        private void pictureBox4_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue("Meal D", "100.50"); GetPriceItemValue(); quantityTxtbox(); }
        private void pictureBox5_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue("Meal 1", "95.00"); GetPriceItemValue(); quantityTxtbox(); }
        private void pictureBox6_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue("Meal 2", "120.50"); GetPriceItemValue(); quantityTxtbox(); }
        private void pictureBox7_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue("Meal 3", "120.50"); GetPriceItemValue(); quantityTxtbox(); }
        private void pictureBox8_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue("Meal 4", "120.50"); GetPriceItemValue(); quantityTxtbox(); }
        private void pictureBox9_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue("Meal Combo A", "120.50"); GetPriceItemValue(); quantityTxtbox(); }
        private void pictureBox10_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue("Meal Budget A", "110"); GetPriceItemValue(); quantityTxtbox(); }
        private void pictureBox11_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue("Meal Solo A", "190.50"); GetPriceItemValue(); quantityTxtbox(); }
        private void pictureBox12_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue("Meal Double A", "220.50"); GetPriceItemValue(); quantityTxtbox(); }
        private void pictureBox13_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue("Meal Couple A", "100.99"); GetPriceItemValue(); quantityTxtbox(); }
        private void pictureBox14_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue("Meal Friend A", "129.70"); GetPriceItemValue(); quantityTxtbox(); }
        private void pictureBox15_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue("Meal Combo D", "220.50"); GetPriceItemValue(); quantityTxtbox(); }

        private void calculateBtn_Click(object sender, EventArgs e)
        {
            try
            {
                variables.cash_given = Convert.ToDouble(cashGivenTxtbox.Text);
                variables.amount_paid = Convert.ToDouble(amountPaidTxtbox.Text == "" ? "0" : amountPaidTxtbox.Text);
                variables.change = variables.cash_given - variables.amount_paid;
                changeTxtbox.Text = variables.change.ToString("n");
                cashGivenTxtbox.Text = variables.cash_given.ToString("n");
            }
            catch (Exception) { MessageBox.Show("Invalid input."); }
        }

        private void qtyTxtbox_TextChanged(object sender, EventArgs e)
        {
            try
            {
                variables.price = Convert.ToDouble(priceTxtbox.Text);
                variables.quantity = Convert.ToInt32(qtyTxtbox.Text);
                variables.amount_paid = variables.price * variables.quantity;
                amountPaidTxtbox.Text = variables.amount_paid.ToString("n");
                cashGivenTxtbox.Focus();
            }
            catch (Exception) { }
        }

        private void newBtn_Click(object sender, EventArgs e)
        {
            itemnameTxtbox.Text = ""; priceTxtbox.Text = ""; qtyTxtbox.Text = "";
            amountPaidTxtbox.Text = ""; cashGivenTxtbox.Text = ""; changeTxtbox.Text = "";
        }
    }
}
