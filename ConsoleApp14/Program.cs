using Microsoft.IdentityModel.Tokens;
using ConsoleApp14.Data;
using ConsoleApp14.Models;


namespace ConsoleApp14
{
    public class Program
    {
       public static void Main(string[] args)
        {
            var dbContext = new AppDbContext();

            //for (int i=1; i <= 10; i++)
            //{
            //    var user = new User
            //    {
            //        Name = $"User {i+1}",

            //    };
            //    var product = new Product
            //    {
            //        Name = $"Product {i+1}",
            //        Price = (i + 1) * 10
            //    };
            //    var order = new Order
            //    {
            //        ProductName = product.Name,
            //        Quantity = i + 1,
            //        User = user
            //    };
            //dbContext.Users.Add(user);
            //dbContext.Products.Add(product);
            //dbContext.Orders.Add(order);
            //dbContext.SaveChanges();
            //dbContext.Users.ToList().ForEach(u => Console.WriteLine($"User Id: {u.Id}, Name: {u.Name}"));
            using var context = new AppDbContext();

            context.Orders.RemoveRange(context.Orders);
            context.Products.RemoveRange(context.Products);
            context.Users.RemoveRange(context.Users);

            context.SaveChanges();

            Console.WriteLine("All data deleted.");

        }
        }
    }

