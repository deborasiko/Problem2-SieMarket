class Item
{
    public int Id { get; set; }
    public string ProductName { get; set; }
    public int Quantity { get; set; }
    public int UnitPrice { get; set; }

    public Item(int id, string productName, int quantity, int unitPrice)
    {
        Id = id;
        ProductName = productName;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }

    public int GetTotalPrice(){
        return Quantity * UnitPrice;
    }
}