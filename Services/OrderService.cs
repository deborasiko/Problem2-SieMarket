class OrderService
{
    public static Customer GetHighestSpendingCustomer(List<Order> orders)
    { //2.3 finding the customer that paid the highest highest amount of money across all orders
        int totalPriceOfCustomer = 0;
        int maximumPrice = 0;
        string topCustomerName = "";
        Customer bestCustomer = null;
        var topCustomers = orders.GroupBy(o => o.Customer);
        foreach(var group in topCustomers){
            totalPriceOfCustomer = 0;
            foreach(var order in group){
                totalPriceOfCustomer += order.CalculateFinalPrice();
            }
            if(totalPriceOfCustomer > maximumPrice){
                maximumPrice = totalPriceOfCustomer;
                topCustomerName = group.Key.Name;
                bestCustomer = group.Key;
            }
        }
        return bestCustomer;
    }

    public static string GetMostPopularProduct(List<Order> orders) //2.4.1 most popular product based on highest total quantity sold
    {
        var products = orders.SelectMany(o => o.Items).GroupBy(i => i.ProductName);
        string mostPopularProduct = "";
        int maxQuantitySold = 0;
        foreach(var group in products){
            int totalQuantityOfProduct = group.Sum(i => i.Quantity);
            if(totalQuantityOfProduct > maxQuantitySold){
                maxQuantitySold = totalQuantityOfProduct;
                mostPopularProduct = group.Key;
            }
        }
        return mostPopularProduct;
    }

    public static string GetMostPopularProductByCustomer(List<Order> orders) //2.4.2 this is the product that has been ordered by the most customers
    {
        var products = orders.SelectMany(o => o.Items, (o, i) => new { i.ProductName, o.Customer}).GroupBy(x => x.ProductName);
        int maxNumberOfCustomers = 0;
        string mostPopularProductByCustomer = "";
        foreach(var group in products){
            int numberOfCustomers = group.Select(c => c.Customer.Id).Distinct().Count();
            if(numberOfCustomers > maxNumberOfCustomers){
                maxNumberOfCustomers = numberOfCustomers;
                mostPopularProductByCustomer = group.Key;
            }
        }
        return mostPopularProductByCustomer;
    }
}