using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            public void TestClainIProps()
        {
            Console.WriteLine("Объект класса Clain вызывает открытые методы!");
            Clain clain = new Clain();
            clain.Prop1(" свойство 1 объекта");
            clain.Prop2("Владимир", 44);
            Console.WriteLine("Объект класса IProps вызывает открытые методы!");
            IProps ip = (IProps)clain;
            ip.Prop1("интерфейс: свойство");
            ip.Prop2("интерфейс: свойство", 77);
            Console.WriteLine("Объект класса ClainP вызывает открытые методы!");
            ClainP clainp = new ClainP();
            clainp.MyProp1(" свойство 1 объекта");
            clainp.MyProp2("Владимир", 44);
            Console.WriteLine("Объект класса IProps вызывает закрытые методы!");
            IProps ipp = (IProps)clainp;
            ipp.Prop1("интерфейс: свойство");
            ipp.Prop2("интерфейс: свойство", 77);
        }
    }
    }


