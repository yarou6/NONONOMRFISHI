using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace CoffeeBiznes
{
    // Класс для представления заказа.
    public class Drink
    {
        public string Title { get; set; }
        public int Price { get; set; }
    }
    public class Addition
    {
        public string Title { get; set; }
        public int Price { get; set; }
    }
    public static class DB
    {
        public static List<Drink> Drinks = new List<Drink>() 
        {
            new Drink { Title = "Экспрессо", Price = 50},
            new Drink { Title = "Американо", Price = 60},
            new Drink { Title = "Капучино", Price = 80},
            new Drink { Title = "Латте", Price = 85},
            new Drink { Title = "Чай", Price = 40}
        };
        public static List<Addition> Additions  = new List<Addition>() 
        {
            new Addition { Title = "Молоко", Price = 10},
            new Addition { Title = "Сахар", Price = 0},
            new Addition { Title = "Сироп ванильный", Price = 15},
            new Addition { Title = "Сироп карамельный", Price = 15},
            new Addition { Title = "Взбитые сливки", Price = 20},
            new Addition { Title = "Корица", Price = 5},
        };
    }

    public class Order
    {
        public string CustomerName { get; set; }
        public Drink Drink { get; set; }
        public List<Addition> Additions { get; set; }
        public string Size { get; set; }
        public string Status { get; set; }

        // Конструктор с параметрами для создания новых заказов.
        public Order(string customerName, Drink drink, List<Addition> additions, string size)
        {
            CustomerName = customerName;
            Drink = drink;
            Additions = additions;
            Size = size;
            Status = "В процессе";
        }

        public override string ToString()
        {
            return $"Имя клиента: {CustomerName}, Напиток: {Drink}, Добавки: {Additions}, Размер: {Size}, Статус: {Status}";
        }
    }

    public class Program
    {
        public static double AllPays;

        public static List<Order> orders = new List<Order>();

        public static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("Добро пожаловать в CoffeeOrderManager!");
                Console.WriteLine("1. Добавить Новый Заказ");
                Console.WriteLine("2. Просмотр Заказов");
                Console.WriteLine("3. Изменить Статус Заказа");
                Console.WriteLine("4. Удалить Заказ");
                Console.WriteLine("5. Выручка");
                Console.WriteLine("6. Выйти");
                int choice = int.Parse(Console.ReadLine());

                if (choice == 1)
                {
                    Console.WriteLine("");
                    AddOrder();
                    Console.WriteLine("");

                }
                else if (choice == 2)
                {
                    Console.WriteLine("");
                    ViewOrders();
                    Console.WriteLine("");

                }
                else if (choice == 3)
                {
                    Console.WriteLine("");

                    ChangeOrderStatus();
                    Console.WriteLine("");
                }
                else if (choice == 4)
                {
                    Console.WriteLine("");
                    DeleteOrder();
                    Console.WriteLine("");

                }
                else if (choice == 5)
                {
                    Console.WriteLine("");
                    Report();
                    Console.WriteLine("");
                }
                else if (choice == 6)
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Неправильный выбор!");
                }
            }
        }

        

        public static void Report()
        {
            Console.WriteLine(AllPays);
        }
        public static void AddOrder()
        {


            Console.WriteLine("Введите Имя клиента:");
            string customerName = Console.ReadLine();
            if (customerName == "Выйти" || customerName == "Отмена")
            {
                return;
            }

            Drink drink = Drincs();
            if (drink.Title == null) 
                return;

            List<Addition> additions = Additions();
            if (additions == null)
                return;
            Console.WriteLine("");

            Console.WriteLine("Укажите Размер:");
            string size = Console.ReadLine();
            if (size == "Выйти" || size == "Отмена")
            {
                return;
            }
            Console.WriteLine("");

            Console.WriteLine("Готово: да/нет");
            
            Console.WriteLine("");
            string v = Console.ReadLine();
            if (v == "Выйти" || v == "Отмена")
            {
                return;
            }
            int price = 0;
            if (v == "да")
            {
                Order order = new Order(customerName, drink, additions, size);
                    string a = "";
                if(additions.Count > 0)
                {
                    for(int i = 0; i < additions.Count; i++)
                    {
                        a += $"\n+ {additions[i].Title} - {additions[i].Price} руб.";
                        price += additions[i].Price;
                    }

                }
                Console.WriteLine("");

                Console.WriteLine($"=== ЧЕК ===\nНапиток: {drink.Title} - {drink.Price} руб.{a}\n---------------\nИтого: {price} руб.");

                Console.WriteLine("");

                Console.WriteLine("-----Оплата заказа-----");
                string sumstr = Console.ReadLine();
                if(sumstr == "Выйти" || sumstr == "Отмена")
                    {
                    return;
                }
                else
                {
                    int.TryParse(sumstr, out int sum);

                    if (Check(sum,price) == 1)
                    {
                        Console.WriteLine("Недостаточно средств");
                    }
                    else if (Check(sum, price) == 2)
                    {
                        Console.WriteLine("Спасибо за покупку!");
                    }
                    else
                    {
                        Console.WriteLine($"Спасибо за покупку! Ваша сдача: {sum - price} руб.");
                    }
                    Console.WriteLine("");
                }

                orders.Add(order);
                price += drink.Price;
                CesAll(price);
                
            }
        }
        public static void CesAll(double price)
        {
            AllPays += price;
        }
        public static int Check(int sum, int price)
        {
            if (sum < price)
            {
                return 1;
            }
            else if (sum == price)
            {
                return 2;
            }
            else
            {
                return 0;
            }
        }

        public static Drink Drincs()
        {
            Drink drink = new Drink();
            while (true)
            {
                Console.WriteLine("Выберите напиток:");
                for (int i = 0; i < DB.Drinks.Count; i++)
                    Console.WriteLine($"{DB.Drinks[i].Title} - {DB.Drinks[i].Price}");
                string drinkName = Console.ReadLine();
                if (drinkName != "Выйти" && drinkName != "Отмена")
                {
                    if (DB.Drinks.FirstOrDefault(s => s.Title == drinkName) != null)
                    {
                        drink = DB.Drinks.FirstOrDefault(s => s.Title == drinkName);
                        break;
                    }
                    Console.WriteLine("Такого напитка нет");
                }
                else { break; }
            }
            return drink;
        } 
        public static bool IsOneAddition(string additionName, List<Addition> additions)
        {
            if (DB.Additions.FirstOrDefault(s => s.Title == additionName) != null && additions.FirstOrDefault(s => s.Title == additionName) == null)
            {
                additions.Add(DB.Additions.FirstOrDefault(s => s.Title == additionName));
                return false;
            }
            return true;
        }
        public static List<Addition> Additions()
        {
            List<Addition> additions = new List<Addition>();
            Console.WriteLine("Выберите количество добавок");
            string s = Console.ReadLine();
            if (s == "Выйти" || s == "Отмена")
            {
                return null;
            }
            int.TryParse(s, out int n);
            if (n > 0)
            {

                for (int i = 0; i < DB.Additions.Count; i++)
                    Console.WriteLine($"{DB.Additions[i].Title} - {DB.Additions[i].Price}");
                for (int j = 0; j < n; j++)
                {
                    while (true)
                    {
                        Console.WriteLine($"Добавка номер: {j + 1}");
                        Console.WriteLine("Выберите добавку");

                        string additionName = Console.ReadLine();
                        Console.WriteLine("Выберите напиток:");
                        if (additionName == "Выйти" || additionName == "Отмена")
                        {
                            return null;
                        }
                        if(!IsOneAddition(additionName, additions))
                            break;

                        Console.WriteLine("Такой добавки нет");
                    }
                }
            }

            return additions;
        }
        public static void ViewOrders()
        {
            int k = 0;
            foreach (var order in orders)
            {
                k++;
                string a = "";
                for(int i = 0; i < order.Additions.Count; i++)
                {
                    a += order.Additions[i].Title + ", ";
                }

                Console.WriteLine($"Заказ номер {k}" + order.CustomerName.ToString() + ", " + order.Drink.Title.ToString() + ", " + a + order.Size.ToString() + ", " + order.Status.ToString());

            }
        }

        public static void ChangeOrderStatus()
        {
            Console.WriteLine("Введите Имя клиента для смены статуса заказа:");
            string customerName = Console.ReadLine();
            foreach (var order in orders)
            {
                if (order.CustomerName == customerName)
                {
                    Console.WriteLine("Укажите новый статус:");
                    order.Status = Console.ReadLine();
                    Console.WriteLine("Статус заказа успешно изменён!");
                    return;
                }
            }
            Console.WriteLine("Заказ не найден!");
        }

        public static void DeleteOrder()
        {
            Console.WriteLine("Введите Имя клиента для удаления заказа:");
            string customerName = Console.ReadLine();
            for (int i = 0; i < orders.Count; i++)
            {
                if (orders[i].CustomerName == customerName)
                {
                    orders.RemoveAt(i);
                    Console.WriteLine("Заказ успешно удалён!");
                    return;
                }
            }
            Console.WriteLine("Заказ не найден!");
        }
    }
}

