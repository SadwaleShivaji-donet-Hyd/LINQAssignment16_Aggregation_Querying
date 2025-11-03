using LINQAssignment16_Aggregation_Querying;

internal class Program
{
  static  List<Customer> customers = new List<Customer>()
    {
        new Customer { Id = 1, Name = "Alice", Age = 30, Email = "alice@example.com" },
        new Customer { Id = 2, Name = "Bob", Age = 25, Email = "bob@example.com" },
        new Customer { Id = 3, Name = "Charlie", Age = 35, Email = "charlie@example.com" },
                new Customer { Id = 4, Name = "Diana", Age = 40, Email = "diana@example.com" }

    };
   static List<Order> orders = new List<Order>()
    { new Order{OrderId=1,PersonId=1,Amount=100,OrderDate=new DateTime(2025,01,15)},
     new Order{OrderId=2,PersonId=2,Amount=50,OrderDate=new DateTime(2025,02,20)},
      new Order{OrderId=3,PersonId=1,Amount=75,OrderDate=new DateTime(2025,03,05)},
      new Order{OrderId=4,PersonId=3,Amount=120,OrderDate=new DateTime(2025,03,15)},
      new Order{OrderId=5,PersonId=4,Amount=200,OrderDate=new DateTime(2025,04,10)},
      new Order{OrderId=6,PersonId=4,Amount=150,OrderDate=new DateTime(2025,04,10)}
     };


    private static void Main(string[] args)
    {
        //display total no of orders and sum of amount for each person
        Console.WriteLine("\n");
        Console.WriteLine("display total no of orders and sum of amount for each person");
        var orderSummary = customers
       .GroupJoin(orders,
           c => c.Id,
           o => o.PersonId,
           (c, oGroup) => new
           {
               CustomerName = c.Name,
               TotalOrders = oGroup.Count(),
               TotalAmount = oGroup.Sum(o => o.Amount)
           });

        foreach (var summary in orderSummary)
        {
            Console.WriteLine($"{summary.CustomerName}: Orders = {summary.TotalOrders}, Total Amount = {summary.TotalAmount}");
        }

        Console.WriteLine("\n");
        Console.WriteLine("Calculate and display the average order amount for people order than 30");
        var res = customers.Where(c => c.Age > 30).GroupJoin(orders, c => c.Id, o => o.PersonId, (c, o) => new { CustomerName = c.Name, avgorder = o.Average(c => c.Amount), Age = c.Age });
        foreach (var summary in res)
        {
            Console.WriteLine($"{summary.CustomerName}: Average Order Value = {summary.avgorder}, Age = {summary.Age}");
        }
        Console.WriteLine("\n");
        Console.WriteLine("Min max and avg order value for each person");
        var res1 = customers.GroupJoin(orders, c => c.Id, o => o.PersonId, (c, o) => new { CustomerName = c.Name, MinOrder = o.Min(o => o.Amount), MaxOrder = o.Max(c => c.Amount), Avg = o.Average(c => c.Amount) });
        //var res1 = customers.Where(c => c.Age > 30).GroupJoin(orders, c => c.Id, o => o.PersonId, (c, o) => new { CustomerName = c.Name, avgorder = o.Average(c => c.Amount), Age = c.Age });
        foreach (var summary in res1)
        {
            Console.WriteLine($"{summary.CustomerName}: Average Order Value = {summary.Avg}, Max = {summary.MaxOrder},Max = {summary.MinOrder}");
        }

        //single order placed on specified date
        Console.WriteLine("\n");
        var singleorder = orders.FirstOrDefault(o => o.OrderDate == new DateTime(2025, 03, 05));
        Console.WriteLine("single order placed on specified date");
        Console.WriteLine("orderId:" + singleorder.OrderId);
        Console.WriteLine("ordered PersonId:" + singleorder.PersonId); Console.WriteLine("orderAmount:" + singleorder.Amount); Console.WriteLine("ordered Date:" + singleorder.OrderDate);

        Console.WriteLine("\n");

        //var orderGreaterthan150 = orders.FirstOrDefault(c => c.Amount > 150 ?c:"No order");

        var orderGreaterthan150 = orders.FirstOrDefault(c => c.Amount > 150);
        Console.WriteLine("order amount greater than 150");

        if (orderGreaterthan150 != null)
        {
            Console.WriteLine("OrderId:" + orderGreaterthan150.OrderId);
            Console.WriteLine("PersonId:" + orderGreaterthan150.PersonId);
            Console.WriteLine("Amount:" + orderGreaterthan150.Amount);
            Console.WriteLine("OrderDate:" + orderGreaterthan150.OrderDate);
        }
        else
        {
            Console.WriteLine("No order found with amount greater than 150.");
        }
        Console.WriteLine("\n");
        var result = customers.All(c => orders.Any(o => o.PersonId == c.Id));
        Console.WriteLine("checking if all customer placed atleast one order:");
        if (result != null)
        { Console.WriteLine("All customer Placed Atleast One order"); }
        else
        {
            Console.WriteLine("All the customer havenot placed atleast one order");
        }
        Console.WriteLine("\n");
       bool  OrderGreaterThan250 = orders.Any(o => o.Amount > 250);
        Console.WriteLine("Checking order Greater than 250:"+ OrderGreaterThan250);
        //converting 



        var ordersByPerson = customers
     .ToDictionary(
         c => c.Name,
         c => orders.Where(o => o.PersonId == c.Id).ToList()
     );
        Console.WriteLine("\n");
        Console.WriteLine("dictionary Format");
        foreach(var kvp in ordersByPerson)
        {
            Console.WriteLine($"Person: {kvp.Key}");
            foreach (var order in kvp.Value)
            {
                Console.WriteLine($"   OrderId: {order.OrderId}, Amount: {order.Amount}, Date: {order.OrderDate}");
            }
            Console.WriteLine($"Total Orders: {kvp.Value.Count}");
        }
        //display no of order each person has
        Console.WriteLine("\n");
        Console.WriteLine("No of order each person has");

        foreach (var kvp in ordersByPerson)
        {
            Console.WriteLine($"{kvp.Key} has {kvp.Value.Count} orders.");
        }

    }
}