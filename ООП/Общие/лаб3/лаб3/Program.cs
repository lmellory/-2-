using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace лаб3
{
    // Первичный класс A
    public class CLAX
    {
        public string fieldA1;
        public int fieldA2;

        public CLAX(string f1, int f2)
        {
            fieldA1 = f1;
            fieldA2 = f2;
        }

        public void MethodA()
        {
            Console.WriteLine("Это класс A");
            Console.WriteLine("поле1 = {0}, поле2 = {1}", fieldA1, fieldA2);
        }

        public static void StatMethodA()
        {
            string s1 = "Статический метод класса А";
            string s2 = "Помните: 2*2 = 4";
            Console.WriteLine(s1 + " ***** " + s2);
        }
        
    }

    // Класс B, содержащий внутри объект класса A (композиция)
    public class CLBX
    {
        CLAX inner; // Поле для хранения объекта CLAX
        public string fieldB1;
        public int fieldB2;

        public CLBX(string f1A, int f2A, string f1B, int f2B)
        {
            // Создаем экземпляр CLAX внутри конструктора CLBX
            inner = new CLAX(f1A, f2A);
            fieldB1 = f1B;
            fieldB2 = f2B;
        }
        public CLBX()
        { }

        public void MethodB1()
        {
            inner.MethodA(); // Вызов метода у внутреннего объекта CLAX
            Console.WriteLine("Это класс B");
            Console.WriteLine("поле1 = {0}, поле2 = {1}", fieldB1, fieldB2);
        }
    }
    
    // Главный класс программы
    internal class Program
    {
        static void Main(string[] args)
        {
            // Пример работы с классом CLAX
            CLAX.StatMethodA();
            Console.WriteLine();

            // Пример работы с классом CLBX (автоматически вызовет и методы CLAX)
            CLBX objB = new CLBX("Значение_A", 10, "Значение_B", 20);
            objB.MethodB1();
            CLBX sdf = new CLBX();
            Console.ReadKey();
            
        }
    }
}