//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace ЛБ1
//{
//    // Пример описания класса
//    class Empl
//    {
//        // Внутренние закрытые данные класса
//        private string fullName;
//        private int empID;
//        private float currPay;
//        // Конструкторы
//        public Empl() { }
//        public Empl(string fullName, int empID, float currPay)
//        {
//            this.fullName = fullName;
//            this.empID = empID;
//            this.currPay = currPay;
//        }
//        // Метод для увеличения зарплаты сотрудника
//        public void GiveBonus(float amount) { currPay += amount; }
//        // Метод для вывода сведений о текущем состоянии объекта
//        public virtual void DisplayStats()
//        {
//            Console.WriteLine("Name: {0}", fullName);
//            Console.WriteLine("Pay: {0}", currPay);
//            Console.WriteLine("ID: {0}", empID);
//        }
//    }

//    internal class Program
//    {
//        // Вызываем пользовательский конструктор (двумя способами)
//        static void Main(string[] args)
//        {
//            Empl e = new Empl("Joe", 80, 30000);
//            e.GiveBonus(200);
//            Empl e2;
//            e2 = new Empl("Beth", 81, 50000);
//            e2.GiveBonus(1000);
//            e2.DisplayStats();
//        }
//    }
//}

using System;

//Описание класса student
class student
{
    // поля класса, все поля – закрытые, доступ к полям – через методы класса
    int oc1, oc2, oc3, oc4;
    string fio, predmet1, predmet2, predmet3, predmet4;
    // пустой конструктор класса
    public student() { }
    // конструктор класса
    public student(string fio, string predmet1, string predmet2, string predmet3, string predmet4)
    {
        this.fio = fio;
        this.predmet1 = predmet1;
        this.predmet2 = predmet2;
        this.predmet3 = predmet3;
        this.predmet4 = predmet4;
    }
    // открытые методы класса
    public void pr1(int f)
    { this.oc1 = f; }
    public void pr2(int f)
    { this.oc2 = f; }
    public void pr3(int f)
    { this.oc3 = f; }
    public void pr4(int f)
    { this.oc4 = f; }
    public void display()
    {
        // на экран выдается содержимое закрытых полей классса
        Console.WriteLine("студент {0}, оценки по {1}={2} по {3}={4} по {5}={6} по {7}={8}",
        fio, predmet1, oc1, predmet2, oc2, predmet3, oc3, predmet4, oc4);
        Console.WriteLine("студент {0}, средний балл = {1}", fio, sredn_ball());
        Console.ReadLine();
    }
    // закрытый метод класса
    int sredn_ball()
    { return (oc1 + oc2 + oc3 + oc4) / 4; }
}// конец описания класса

class Program
{
    static void Main(string[] args)
    {
        // создание объекта f класса student
        student f = new student("Сидоров", "математика", "информатика",
        "программирование", "история");
        // обращение к открытым методам класса – ввод информации об оценках студента
        f.pr1(2);
        f.pr2(3);
        f.pr3(3);
        f.pr4(4);
        // обращение к открытому методы класса – вывод результатов сессии
        f.display();
    }
}