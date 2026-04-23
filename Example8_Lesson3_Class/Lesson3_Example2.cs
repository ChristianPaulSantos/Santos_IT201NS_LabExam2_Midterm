using System;
using System.Windows.Forms;

namespace Example8_Lesson3_Class
{
    public partial class Lesson3_Example2 : Form
    {
        Price_Item_Value price_item_value = new Price_Item_Value();
        Variables variables = new Variables();

        public Lesson3_Example2()
        {
            InitializeComponent();
        }

        private void quantityTxtbox()
        {
            quantitytxtbox.Clear();
            quantitytxtbox.Focus();
        }

        private void quantity_price_Convert()
        {
            variables.quantity = Convert.ToInt32(quantitytxtbox.Text);
            variables.price = Convert.ToDouble(pricetextbox.Text);
        }

        private void computation_Formula_and_DisplayData()
        {
            variables.discounted_amt = (variables.quantity * variables.price) - variables.discount_amt;
            discounttxtbox.Text = variables.discount_amt.ToString("n");
            discountedtxtbox.Text = variables.discounted_amt.ToString("n");
        }

        public void GetPriceItemValue()
        {
            itemnametxtbox.Text = (price_item_value.GetItemName());
            pricetextbox.Text = (price_item_value.GetPrice());
        }

        private void pictureBox1_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue(name1lbl.Text, "89.50"); GetPriceItemValue(); quantityTxtbox(); }
        private void pictureBox2_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue(name2lbl.Text, "101.50"); GetPriceItemValue(); quantityTxtbox(); }
        private void pictureBox3_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue(name3lbl.Text, "100.50"); GetPriceItemValue(); quantityTxtbox(); }
        private void pictureBox4_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue(name4lbl.Text, "111.50"); GetPriceItemValue(); quantityTxtbox(); }
        private void pictureBox5_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue(name5lbl.Text, "120.50"); GetPriceItemValue(); quantityTxtbox(); }
        private void pictureBox6_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue(name6lbl.Text, "90.50"); GetPriceItemValue(); quantityTxtbox(); }
        private void pictureBox7_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue(name7lbl.Text, "101.50"); GetPriceItemValue(); quantityTxtbox(); }
        private void pictureBox8_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue(name8lbl.Text, "123.50"); GetPriceItemValue(); quantityTxtbox(); }
        private void pictureBox9_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue(name9lbl.Text, "188.00"); GetPriceItemValue(); quantityTxtbox(); }
        private void pictureBox10_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue(name10lbl.Text, "680.50"); GetPriceItemValue(); quantityTxtbox(); }
        private void pictureBox11_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue(name11lbl.Text, "199.50"); GetPriceItemValue(); quantityTxtbox(); }
        private void pictureBox12_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue(name12lbl.Text, "99.00"); GetPriceItemValue(); quantityTxtbox(); }
        private void pictureBox13_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue(name13lbl.Text, "190.50"); GetPriceItemValue(); quantityTxtbox(); }
        private void pictureBox14_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue(name14lbl.Text, "121.50"); GetPriceItemValue(); quantityTxtbox(); }
        private void pictureBox15_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue(name15lbl.Text, "599.50"); GetPriceItemValue(); quantityTxtbox(); }
        private void pictureBox16_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue(name16lbl.Text, "91.50"); GetPriceItemValue(); quantityTxtbox(); }
        private void pictureBox17_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue(name17lbl.Text, "81.50"); GetPriceItemValue(); quantityTxtbox(); }
        private void pictureBox18_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue(name18lbl.Text, "71.50"); GetPriceItemValue(); quantityTxtbox(); }
        private void pictureBox19_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue(name19lbl.Text, "211.50"); GetPriceItemValue(); quantityTxtbox(); }
        private void pictureBox20_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue(name20lbl.Text, "576.00"); GetPriceItemValue(); quantityTxtbox(); }

        private void radioButton1_Click(object sender, EventArgs e)
        {
            try { quantity_price_Convert(); variables.discount_amt = (variables.quantity * variables.price) * 0.30; computation_Formula_and_DisplayData(); regularRbtn.Checked = false; EmployeeRdbtn.Checked = false; noTaxRdbtn.Checked = false; }
            catch (Exception) { MessageBox.Show("Input is invalid"); quantityTxtbox(); }
        }
        private void regularRbtn_Click(object sender, EventArgs e)
        {
            try { quantity_price_Convert(); variables.discount_amt = (variables.quantity * variables.price) * 0.10; computation_Formula_and_DisplayData(); radioButton1.Checked = false; EmployeeRdbtn.Checked = false; noTaxRdbtn.Checked = false; }
            catch (Exception) { MessageBox.Show("Input is invalid"); quantityTxtbox(); }
        }
        private void EmployeeRdbtn_Click(object sender, EventArgs e)
        {
            try { quantity_price_Convert(); variables.discount_amt = (variables.quantity * variables.price) * 0.15; computation_Formula_and_DisplayData(); radioButton1.Checked = false; regularRbtn.Checked = false; noTaxRdbtn.Checked = false; }
            catch (Exception) { MessageBox.Show("Invalid data input in quantity"); quantityTxtbox(); }
        }
        private void noTaxRdbtn_Click(object sender, EventArgs e)
        {
            try { quantity_price_Convert(); variables.discount_amt = (variables.quantity * variables.price) * 0; computation_Formula_and_DisplayData(); radioButton1.Checked = false; regularRbtn.Checked = false; EmployeeRdbtn.Checked = false; }
            catch (Exception) { MessageBox.Show("Invalid data input in quantity"); quantityTxtbox(); }
        }

        private void calculateBtn_Click(object sender, EventArgs e)
        {
            try
            {
                variables.qty_total += variables.quantity;
                variables.discount_totalgiven += variables.discount_amt;
                variables.discounted_total += variables.discounted_amt;
                variables.cash_given = Convert.ToDouble(cashrenderedtxtbox.Text);
                variables.change = variables.cash_given - variables.discounted_amt;
                totalQtytxtbox.Text = variables.qty_total.ToString();
                totalDiscounttxtbox.Text = variables.discount_totalgiven.ToString("n");
                totalDiscountedtxtbox.Text = variables.discounted_total.ToString("n");
                changetxtbox.Text = variables.change.ToString("n");
                cashrenderedtxtbox.Text = variables.cash_given.ToString("n");
            }
            catch (Exception) { MessageBox.Show("Invalid input."); }
        }

        private void newBtn_Click(object sender, EventArgs e)
        {
            itemnametxtbox.Text = ""; quantitytxtbox.Text = ""; pricetextbox.Text = "";
            discounttxtbox.Text = ""; discountedtxtbox.Text = ""; totalQtytxtbox.Text = "";
            totalDiscounttxtbox.Text = ""; totalDiscountedtxtbox.Text = "";
            cashrenderedtxtbox.Text = ""; changetxtbox.Text = "";
            radioButton1.Checked = false; regularRbtn.Checked = false;
            EmployeeRdbtn.Checked = false; noTaxRdbtn.Checked = false;
            variables.qty_total = 0; variables.discount_totalgiven = 0;
            variables.discounted_total = 0; variables.discount_amt = 0; variables.discounted_amt = 0;
        }
    }
}
