using System;
using System.Windows.Forms;

namespace Example9_Lesson4
{
    public partial class Lesson4_Example3 : Form
    {
        Variables variables = new Variables();
        Price_Item_Value price_item_value = new Price_Item_Value();
        Price_Item_Value price_discountamount_value = new Price_Item_Value();

        public Lesson4_Example3()
        {
            InitializeComponent();
        }

        private void quantityTxtbox()
        {
            qtyTxtbox.Text = "0";
            qtyTxtbox.Focus();
        }

        private void foodradiobtn()
        {
            foodARdbtn.Checked = false;
            foodBRdbtn.Checked = false;
        }

        private void GetPriceDiscountAmount()
        {
            priceTxtBox.Text = (price_discountamount_value.GetPriceItem());
            discounttxtbox.Text = (price_discountamount_value.GetDiscountAmount());
            variables.price = Convert.ToDouble(priceTxtBox.Text);
        }

        public void GetPriceItemValue()
        {
            itemnametxtbox.Text = (price_item_value.GetItemName());
            priceTxtBox.Text = (price_item_value.GetPrice());
        }

        private void quantity_price_Convert()
        {
            variables.quantity = Convert.ToInt32(qtyTxtbox.Text);
            variables.price = Convert.ToDouble(priceTxtBox.Text);
        }

        private void computation_Formula_and_DisplayData()
        {
            variables.discounted_amt = (variables.quantity * variables.price) - variables.discount_amt;
            discounttxtbox.Text = variables.discount_amt.ToString("n");
            discountedtxtbox.Text = variables.discounted_amt.ToString("n");
        }

        private void item_priceValue(string discount_amt, string price)
        {
            price_discountamount_value.SetPriceDiscountAmountValue(discount_amt, price);
            GetPriceDiscountAmount();
        }

        private void checkBox1_Click(object sender, EventArgs e) { item_priceValue("0.00", "500.99"); displayListbox.Items.Add(checkBox1.Text + "  " + priceTxtBox.Text); quantityTxtbox(); }
        private void checkBox2_Click(object sender, EventArgs e) { item_priceValue("0.00", "550.00"); quantityTxtbox(); }
        private void checkBox3_Click(object sender, EventArgs e) { item_priceValue("0.00", "600.99"); quantityTxtbox(); }
        private void checkBox4_Click(object sender, EventArgs e) { item_priceValue("0.00", "700.50"); quantityTxtbox(); }
        private void checkBox5_Click(object sender, EventArgs e) { item_priceValue("0.00", "500.00"); quantityTxtbox(); }
        private void checkBox6_Click(object sender, EventArgs e) { item_priceValue("0.00", "750.00"); quantityTxtbox(); }
        private void checkBox7_Click(object sender, EventArgs e) { item_priceValue("0.00", "700.00"); quantityTxtbox(); }
        private void checkBox8_Click(object sender, EventArgs e) { item_priceValue("0.00", "850.00"); quantityTxtbox(); }
        private void checkBox9_Click(object sender, EventArgs e) { item_priceValue("0.00", "450.00"); quantityTxtbox(); }
        private void checkBox10_Click(object sender, EventArgs e) { item_priceValue("0.00", "650.00"); quantityTxtbox(); }
        private void checkBox11_Click(object sender, EventArgs e) { item_priceValue("0.00", "575.00"); quantityTxtbox(); }
        private void checkBox12_Click(object sender, EventArgs e) { item_priceValue("0.00", "575.00"); quantityTxtbox(); }
        private void checkBox13_Click(object sender, EventArgs e) { item_priceValue("0.00", "575.00"); quantityTxtbox(); }
        private void checkBox14_Click(object sender, EventArgs e) { item_priceValue("0.00", "575.00"); quantityTxtbox(); }
        private void checkBox15_Click(object sender, EventArgs e) { item_priceValue("0.00", "575.00"); quantityTxtbox(); }
        private void checkBox16_Click(object sender, EventArgs e) { item_priceValue("0.00", "575.00"); quantityTxtbox(); }
        private void checkBox17_Click(object sender, EventArgs e) { item_priceValue("0.00", "575.00"); quantityTxtbox(); }
        private void checkBox18_Click(object sender, EventArgs e) { item_priceValue("0.00", "575.00"); quantityTxtbox(); }
        private void checkBox19_Click(object sender, EventArgs e) { item_priceValue("0.00", "575.00"); quantityTxtbox(); }
        private void checkBox20_Click(object sender, EventArgs e) { item_priceValue("0.00", "575.00"); quantityTxtbox(); }

        private void pictureBox1_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue("Combo Meal A", "89.50"); GetPriceItemValue(); quantityTxtbox(); }
        private void pictureBox2_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue("Jolly Shake", "101.50"); GetPriceItemValue(); quantityTxtbox(); }
        private void pictureBox3_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue("KFC Burger Combo Meal 1", "100.50"); GetPriceItemValue(); quantityTxtbox(); }
        private void pictureBox4_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue("Chicken Group Meal", "111.50"); GetPriceItemValue(); quantityTxtbox(); }
        private void pictureBox5_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue("KFC Family Meal A", "120.50"); GetPriceItemValue(); quantityTxtbox(); }
        private void pictureBox6_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue("Pizza Special A", "90.50"); GetPriceItemValue(); quantityTxtbox(); }
        private void pictureBox7_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue("Pizza Special B", "101.50"); GetPriceItemValue(); quantityTxtbox(); }
        private void pictureBox8_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue("Pizza Special C", "123.50"); GetPriceItemValue(); quantityTxtbox(); }
        private void pictureBox9_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue("Pizza Special D", "188.00"); GetPriceItemValue(); quantityTxtbox(); }
        private void pictureBox10_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue("Pizza Barbeque", "680.50"); GetPriceItemValue(); quantityTxtbox(); }
        private void pictureBox11_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue("Pizza 1", "199.50"); GetPriceItemValue(); quantityTxtbox(); }
        private void pictureBox12_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue("Pizza 2", "99.00"); GetPriceItemValue(); quantityTxtbox(); }
        private void pictureBox13_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue("Pizza 3", "190.50"); GetPriceItemValue(); quantityTxtbox(); }
        private void pictureBox14_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue("Pizza 4", "121.50"); GetPriceItemValue(); quantityTxtbox(); }
        private void pictureBox15_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue("Pizza 5", "599.50"); GetPriceItemValue(); quantityTxtbox(); }
        private void pictureBox16_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue("Pizza 6", "91.50"); GetPriceItemValue(); quantityTxtbox(); }
        private void pictureBox17_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue("Pizza 7", "81.50"); GetPriceItemValue(); quantityTxtbox(); }
        private void pictureBox18_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue("Pizza 8", "71.50"); GetPriceItemValue(); quantityTxtbox(); }
        private void pictureBox19_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue("Pizza 9", "211.50"); GetPriceItemValue(); quantityTxtbox(); }
        private void pictureBox20_Click(object sender, EventArgs e) { price_item_value.SetPriceItemValue("Amanee Pizza", "576.00"); GetPriceItemValue(); quantityTxtbox(); }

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
                variables.quantity = Convert.ToInt32(qtyTxtbox.Text);
                variables.discount_amt = Convert.ToDouble(discounttxtbox.Text);
                variables.discounted_amt = Convert.ToDouble(discountedtxtbox.Text);
                variables.cash_given = Convert.ToDouble(cashre_renderedtxtbox.Text);
                variables.qty_total += variables.quantity;
                variables.discount_totalgiven += variables.discount_amt;
                variables.discounted_total += variables.discounted_amt;
                variables.change = variables.cash_given - variables.discounted_amt;
                qty_totaltxtbox.Text = variables.qty_total.ToString();
                discount_totaltxtbox.Text = variables.discount_totalgiven.ToString("n");
                disconted_totaltxtbox.Text = variables.discounted_total.ToString("n");
                changetxtbox.Text = variables.change.ToString("n");
                cashre_renderedtxtbox.Text = variables.cash_given.ToString("n");
            }
            catch (Exception) { MessageBox.Show("Invalid data input in quantity"); quantityTxtbox(); }
        }

        private void removeOrderBtn_Click(object sender, EventArgs e)
        {
            if (displayListbox.SelectedIndex >= 0)
                displayListbox.Items.RemoveAt(displayListbox.SelectedIndex);
        }

        private void newBtn_Click(object sender, EventArgs e)
        {
            itemnametxtbox.Text = ""; priceTxtBox.Text = ""; qtyTxtbox.Text = "";
            discounttxtbox.Text = ""; discountedtxtbox.Text = ""; qty_totaltxtbox.Text = "";
            discount_totaltxtbox.Text = ""; disconted_totaltxtbox.Text = "";
            cashre_renderedtxtbox.Text = ""; changetxtbox.Text = "";
            displayListbox.Items.Clear();
            variables.qty_total = 0; variables.discount_totalgiven = 0;
            variables.discounted_total = 0; variables.discount_amt = 0; variables.discounted_amt = 0;
            radioButton1.Checked = false; regularRbtn.Checked = false;
            EmployeeRdbtn.Checked = false; noTaxRdbtn.Checked = false;
            foodARdbtn.Checked = false; foodBRdbtn.Checked = false;
            checkBox1.Checked = false; checkBox2.Checked = false; checkBox3.Checked = false;
            checkBox4.Checked = false; checkBox5.Checked = false; checkBox6.Checked = false;
            checkBox7.Checked = false; checkBox8.Checked = false; checkBox9.Checked = false;
            checkBox10.Checked = false; checkBox11.Checked = false; checkBox12.Checked = false;
            checkBox13.Checked = false; checkBox14.Checked = false; checkBox15.Checked = false;
            checkBox16.Checked = false; checkBox17.Checked = false; checkBox18.Checked = false;
            checkBox19.Checked = false; checkBox20.Checked = false;
        }

        private void exitBtn_Click(object sender, EventArgs e) { Application.Exit(); }
        private void foodARdbtn_Click(object sender, EventArgs e) { foodradiobtn(); foodARdbtn.Checked = true; }
        private void foodBRdbtn_Click(object sender, EventArgs e) { foodradiobtn(); foodBRdbtn.Checked = true; }
    }
}
