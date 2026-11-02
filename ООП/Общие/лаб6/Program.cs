using System;

namespace лаб6
{
    class Program
    {
        static void Main(string[] args)
        {
            TestClainIProps();
            Console.WriteLine();
            TestCliTwoInterfaces();
            Console.WriteLine();
            TestIParsons();
        }

        public static void TestClainIProps()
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

        public static void TestCliTwoInterfaces()
        {
            Console.WriteLine("Объект ClainTwo вызывает методы двух интерфейсов!");
            ClainTwo claintwo = new ClainTwo();
            claintwo.Prop1("Склейка свойства двух интерфейсов");
            claintwo.Prop2("перегрузка ::: ", 99);
            claintwo.Prop2(9999);
            claintwo.Prop3FromInterface1();
            claintwo.Prop3FromInterface2();

            Console.WriteLine("Интерфейсный объект вызывает методы 1-го интерфейса!");
            IProps ip1 = (IProps)claintwo;
            ip1.Prop1("интерфейс IProps: свойство 1");
            ip1.Prop2("интерфейс 1 ", 88);
            ip1.Prop3();

            Console.WriteLine("Интерфейсный объект вызывает методы 2-го интерфейса!");
            IPropsOne ip2 = (IPropsOne)claintwo;
            ip2.Prop1("интерфейс IPropsOne: свойство1");
            ip2.Prop2(7777);
            ip2.Prop3();
        }

        public static void TestIParsons()
        {
            Console.WriteLine("Объект класса вызывает методы трех интерфейсов!");
            Pars ct = new Pars();
            ct.ParentMethod();
            ct.Son1Method();
            ct.Son2Method();

            Console.WriteLine("Интерфейсный объект 1 вызывает свои методы!");
            IParent ip = (IParent)ct;
            ip.ParentMethod();

            Console.WriteLine("Интерфейсный объект 2 вызывает свои методы!");
            ISon1 ip1 = (ISon1)ct;
            ip1.ParentMethod();
            ip1.Son1Method();

            Console.WriteLine("Интерфейсный объект 3 вызывает свои методы!");
            ISon2 ip2 = (ISon2)ct;
            ip2.ParentMethod();
            ip2.Son2Method();
        }
    }

    public interface IProps
    {
        void Prop1(string s);
        void Prop2(string name, int val);
        void Prop3();
    }

    public interface IPropsOne
    {
        void Prop1(string s);
        void Prop2(int val);
        void Prop3();
    }

    public class Clain : IProps
    {
        public Clain() { }

        public void Prop1(string s)
        {
            Console.WriteLine(s);
        }

        public void Prop2(string name, int val)
        {
            Console.WriteLine("name = {0}, val ={1}", name, val);
        }

        public void Prop3()
        {
            Console.WriteLine("Prop3 в классе Clain");
        }
    }

    public class ClainP : IProps
    {
        public ClainP() { }

        void IProps.Prop1(string s)
        {
            Console.WriteLine(s);
        }

        void IProps.Prop2(string name, int val)
        {
            Console.WriteLine("name = {0}, val ={1}", name, val);
        }

        void IProps.Prop3()
        {
            Console.WriteLine("Prop3 в классе ClainP");
        }

        public void MyProp1(string s)
        {
            ((IProps)this).Prop1(s);
        }

        public void MyProp2(string s, int x)
        {
            ((IProps)this).Prop2(s, x);
        }
    }

    public class ClainTwo : IProps, IPropsOne
    {
        public void Prop1(string s)
        {
            Console.WriteLine(s);
        }

        public void Prop2(string s, int x)
        {
            Console.WriteLine(s + "; " + x);
        }

        public void Prop2(int x)
        {
            Console.WriteLine(x);
        }

        void IProps.Prop3()
        {
            Console.WriteLine("Свойство 3 интерфейса 1");
        }

        void IPropsOne.Prop3()
        {
            Console.WriteLine("Свойство 3 интерфейса 2");
        }

        public void Prop3FromInterface1()
        {
            ((IProps)this).Prop3();
        }

        public void Prop3FromInterface2()
        {
            ((IPropsOne)this).Prop3();
        }
    }

    public interface IParent
    {
        void ParentMethod();
    }

    public interface ISon1 : IParent
    {
        void Son1Method();
    }

    public interface ISon2 : IParent
    {
        void Son2Method();
    }

    public class Pars : ISon1, ISon2
    {
        public void ParentMethod()
        {
            Console.WriteLine("Это метод родителя!");
        }

        public void Son1Method()
        {
            Console.WriteLine("Это метод старшего сына!");
        }

        public void Son2Method()
        {
            Console.WriteLine("Это метод младшего сына!");
        }
    }
}