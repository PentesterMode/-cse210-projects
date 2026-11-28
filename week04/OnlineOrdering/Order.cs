using System;
using System.Collections.Generic;
using System.Text;

namespace OnlineOrdering
{
    public class Order
    {
        private List<Product> _products;
        private Customer _customer;

        public Order(Customer customer)
        {
            _customer = customer;
            _products = new List<Product>();
        }
        public void AddProduct(Product product)
        {
            _products.Add(product);
        }
        public double CalculateTotalCost()
        {
            double productsTotal = 0;
            foreach (Product product in _products)
            {
                productsTotal += product.GetTotalCost();
            }

            double shippingCost = _customer.LivesInZim() ? 35.0 : 5.0;
            return productsTotal + shippingCost;
        }
        public string GetPackingLabel()
        {
            StringBuilder label = new StringBuilder();
            label.AppendLine("Packing Label: ");
            
            foreach(Product product in _products)
            {
                label.AppendLine($" - {product.GetName()} (ID: {product.GetProductId()})");
            }

            return label.ToString().TrimEnd();

        }
        public string GetShippingLabel()
        {
            StringBuilder label = new StringBuilder();
            label.AppendLine("Shipping Label:");
            label.AppendLine($" {_customer.GetName()}");
            label.AppendLine($" {_customer.GetAddress().GetFullAddressString().Replace("\n", "\n ")}");

            return label.ToString().TrimEnd();
            
        }

    
    }
    
}