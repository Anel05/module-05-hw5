using hw5.Builder;
using hw5.Prototype;
using hw5.Singleton;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace hw5
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("SINGLETON TEST");

            Thread t1 = new Thread(() =>
            {
                var config = ConfigurationManager.GetInstance();
                Console.WriteLine("Поток 1. Хэш объекта: " + config.GetHashCode());
            });

            Thread t2 = new Thread(() =>
            {
                var config = ConfigurationManager.GetInstance();
                Console.WriteLine("Поток 2. Хэш объекта: " + config.GetHashCode());
            });

            t1.Start();
            t2.Start();
            t1.Join();
            t2.Join();

            var manager = ConfigurationManager.GetInstance();
            manager.SetSetting("Тема", "Темная");
            manager.SaveToFile("config.txt");

            Console.WriteLine("\n BUILDER TEST");

            ReportDirector director = new ReportDirector();

            IReportBuilder textBuilder = new TextReportBuilder();
            director.ConstructReport(textBuilder);
            Console.WriteLine("\nТЕКСТОВЫЙ ОТЧЕТ:");
            Console.WriteLine(textBuilder.GetReport());

            IReportBuilder htmlBuilder = new HtmlReportBuilder();
            director.ConstructReport(htmlBuilder);
            Console.WriteLine("\nHTML-ОТЧЕТ:");
            Console.WriteLine(htmlBuilder.GetReport());

            Console.WriteLine("\n PROTOTYPE TEST");

            Order template = new Order();
            template.Products.Add(new Product { Name = "Наушники", Price = 4590, Quantity = 1 });
            template.Discounts.Add(new Discount { Description = "Весенняя скидка", Amount = 100 });
            template.DeliveryCost = 40;
            template.PaymentMethod = "Банковская карта";

            Order clonedOrder = (Order)template.Clone();
            clonedOrder.Products[0].Quantity = 3;

            Console.WriteLine("Количество товара в оригинале: " + template.Products[0].Quantity);
            Console.WriteLine("Количество товара в клоне: " + clonedOrder.Products[0].Quantity);
        }
    }
}
