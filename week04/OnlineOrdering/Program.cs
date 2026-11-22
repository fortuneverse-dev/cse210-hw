using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello World! This is the OnlineOrdering Project.");
        // Order 1: customer in the USA
        Address address1 = new Address("123 Main St", "Rexburg", "ID", "USA");
        Customer customer1 = new Customer("John Smith", address1);
        Order order1 = new Order(customer1);
        order1.AddProduct(new Product("Keyboard", "K100", 25.00, 2));
        order1.AddProduct(new Product("Mouse", "M200", 12.50, 1));

        // Order 2: customer outside the USA
        Address address2 = new Address("45 Rue Delmas", "Port-au-Prince", "Ouest", "Haiti");
        Customer customer2 = new Customer("Marie Joseph", address2);
        Order order2 = new Order(customer2);
        order2.AddProduct(new Product("Notebook", "N300", 3.00, 5));
        order2.AddProduct(new Product("Pen Set", "P400", 8.00, 2));
        order2.AddProduct(new Product("Backpack", "B500", 30.00, 1));

        Order[] orders = { order1, order2 };

        foreach (Order order in orders)
        {
            Console.WriteLine(order.GetPackingLabel());
            Console.WriteLine(order.GetShippingLabel());
            Console.WriteLine($"Total Price: ${order.GetTotalCost():F2}");
            Console.WriteLine("----------------------------------------\n");
        }
    
    
    
    
    
    
    
    }
}