class Order
{
    public int Id { get; set;}
    public Customer Customer { get; set; }
    public List<Item> Items { get; set; }

    public Order(int id, Customer customer, List<Item> items)
    {
        Id = id;
        Customer = customer;
        Items = items;
    }

    public int GetInitialPrice()
    {
        int totalPrice = 0;
        foreach (var item in Items)
        {
            totalPrice += item.GetTotalPrice();
        }
        return totalPrice;
    }

    public int CalculateFinalPrice(){ //2.2 calculating the total price applying the discount if applies
        int totalPrice = GetInitialPrice();
        if(totalPrice > 500){
            return (int)(totalPrice * 0.9);
        }
        else{
            return totalPrice;
        }
    }
}