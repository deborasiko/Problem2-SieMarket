namespace SieMarket;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Welcome to SieMarket!");
        Customer customer1 = new Customer(1, "Jane Doe", "jane.doe@example.com", "Germany");
        Customer customer2 = new Customer(2, "John Smith", "john.smith@example.com", "Sweden");
        Customer customer3 = new Customer(3, "Alice Johnson", "alice.johnson@example.com", "France");
        Item item1 = new Item(1, "Laptop", 1, 1000);
        Item item2 = new Item(2, "Smartphone", 2, 500);
        Item item3 = new Item(3, "Headphones", 15, 150);
        List<Item> items = new List<Item> { item1, item2 };
        Order order1 = new Order(1, customer1, items);
        Order order2 = new Order(2, customer2, new List<Item> { item1, item3 });
        Order order3 = new Order(3, customer3, new List<Item> { item1, item2, item3 });
        Order order4 = new Order(4, customer1, new List<Item> { item2, item3 });
        Console.WriteLine($"Customer: {order1.Customer.Name}");
        Console.WriteLine($"Total Price with Discount: {order1.CalculateFinalPrice()}");
        order2.CalculateFinalPrice();
        order3.CalculateFinalPrice();
        order4.CalculateFinalPrice();

        List<Order> orders = new List<Order> { order1, order2, order3, order4 };
        //var topCostumer = OrderService.GetHighestSpendingCustomer(orders);
        var mostPopularProduct = OrderService.GetMostPopularProduct(orders);
        Console.WriteLine($"Most Popular Product: {mostPopularProduct}");
        var mostPopularProductByCustomer = OrderService.GetMostPopularProductByCustomer(orders);
        Console.WriteLine($"Most Popular Product by Customer: {mostPopularProductByCustomer}");
    }
}



