using System;
using CoffeeBiznes;
using NUnit.Framework;
using Assert = NUnit.Framework.Assert;

namespace TestCoffe
{
    [Parallelizable(ParallelScope.Self)]
    [TestFixture]
    public class Tests
    {
        [Test]
        public void Test1()
        {
            var db = DB.Drinks;
            for (int i = 0; i < db.Count; i++)
            {
                switch (db[i].Title)
                {
                    case "Экспрессо":
                        if (db[i].Price != 50)
                        {
                            Assert.IsTrue(false);
                        }
                        break;
                    case "Американо":
                        if (db[i].Price != 60)
                        {
                            Assert.IsTrue(false);
                        }
                        break;
                    case "Капучино":
                        if (db[i].Price != 80)
                        {
                            Assert.IsTrue(false);
                        }
                        break;
                    case "Латте":
                        if (db[i].Price != 85)
                        {
                            Assert.IsTrue(false);
                        }
                        break;
                    case "Чай":
                        if (db[i].Price != 40)
                        {
                            Assert.IsTrue(false);
                        }
                        break;
                    default:
                        Assert.IsTrue(false);
                        break;
                }

            }
            Assert.IsTrue(true);
        }
        [Test]
        public void Test2()
        {
            var db = DB.Additions;
            for (int i = 0; i < db.Count; i++)
            {
                switch (db[i].Title)
                {
                    case "Молоко":
                        if (db[i].Price != 10)
                        {
                            Assert.IsTrue(false);
                        }
                        break;
                    case "Сахар":
                        if (db[i].Price != 0)
                        {
                            Assert.IsTrue(false);
                        }
                        break;
                    case "Сироп ванильный":
                        if (db[i].Price != 15)
                        {
                            Assert.IsTrue(false);
                        }
                        break;
                    case "Сироп карамельный":
                        if (db[i].Price != 15)
                        {
                            Assert.IsTrue(false);
                        }
                        break;
                    case "Взбитые сливки":
                        if (db[i].Price != 20)
                        {
                            Assert.IsTrue(false);
                        }
                        break;
                    case "Корица":
                        if (db[i].Price != 5)
                        {
                            Assert.IsTrue(false);
                        }
                        break;
                    default:
                        Assert.IsTrue(false);
                        break;
                }
            }
            Assert.IsTrue(true);
        }
        [Test]
        public void Test2_1()
        {
            List<Addition> list = new List<Addition>();
            if (Program.IsOneAddition("Молоко", list) && Program.IsOneAddition("Молоко", list))
            {
                Assert.IsTrue(false);
            }

            Assert.IsTrue(true);
        }
        [Test]
        public void Test5()
        {
            if(Program.Check(1,2) == 1)
                Assert.IsTrue(true);
            else
                Assert.IsTrue(false);
        }
        [Test]
        public void Test5_1()
        {
            if(Program.Check(1,1) == 2)
                Assert.IsTrue(true);
            else
                Assert.IsTrue(false);
        }
        [Test]
        public void Test5_2()
        {
            if(Program.Check(2,1) == 0)
                Assert.IsTrue(true);
            else
                Assert.IsTrue(false);
        }
        [Test]
        public void Test6()
        {
            double a = Program.AllPays;
            Program.CesAll(1);
            double b = Program.AllPays;
            if (a != b)
                Assert.IsTrue(true);
            else
                Assert.IsTrue(false);
        }
    }
}
