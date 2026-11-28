using System;
using System.Collections.Generic;
using System.Net.WebSockets;

namespace OnlineOrdering
{
class Program

{
    static void Main(string[] args)
    {
        List<Order> orders = new List<Order>();

        Address address1 = new Address("35 Warwick Road", "Greystone Park", "Harare", "Zimbabwe");
        Customer customer1 = new Customer("Trish Chibira", address1);
        Order order1 = new Order(customer1);
        order1.AddProduct(new Product("Grey Tablet", "WM-104", 235.90, 2));
        order1.AddProduct(new Product("USB-C Hub", "UCH-209", 35.90, 1));
        order1.AddProduct(new Product("Desk Mat", "GH-025", 23.72, 1));
        orders.Add(order1);
    

        Address address2 = new Address("555 Walton", "Austin", "TX", "USA");
        Customer customer2 = new Customer("Mary Knowles", address2);
        Order order2 = new Order(customer2);
        order2.AddProduct(new Product("Mechanical Keyboard", "GY-164", 20.90, 1));
        order2.AddProduct(new Product("Web Cam ", "WC-302", 50.90, 2));
        orders.Add(order2);

        int orderNumber = 1;
        foreach (Order order in orders)
            {
                Console.WriteLine($"============Order {orderNumber}===============");
                Console.WriteLine(order.GetPackingLabel());
                Console.WriteLine();
                Console.WriteLine(order.GetShippingLabel());
                Console.WriteLine();
                Console.WriteLine($"Total Price: ${order.CalculateTotalCost():F2}");
                Console.WriteLine();
                orderNumber++;
            }
            
        }

    }
}