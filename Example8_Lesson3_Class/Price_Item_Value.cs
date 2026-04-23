namespace Example8_Lesson3_Class
{
    public class Price_Item_Value
    {
        public string price, itemname, discount_amount;

        public void SetPriceItemValue(string item_name, string item_price)
        {
            this.itemname = item_name;
            this.price = item_price;
        }

        public string GetItemName()
        {
            return itemname;
        }

        public string GetPrice()
        {
            return price;
        }

        public void SetPriceDiscountAmountValue(string discount_amt, string priceItem)
        {
            this.price = priceItem;
            this.discount_amount = discount_amt;
        }

        public string GetPriceItem()
        {
            return price;
        }

        public string GetDiscountAmount()
        {
            return discount_amount;
        }
    }
}
