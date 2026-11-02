

//using System;
//using System.Xml.Linq;
//namespace test

//{
//    abstract class Figure
//    { //Площадь фигуры
//        public abstract double square();
//        public abstract double perimeter();
//    }
//    class Triangle : Figure
//    {
//        double a, b, c; //Стороны 
//        Конструктор
//        public Triangle(double a, double b, double с) { this.a = a; this.b = b; this.c = c; }
//        public override double square()

//        { //Используем формулу Герона
//            double p = (a + b + c) / 2; return Math.Sqrt(p * (p - a) * (p - b) * (p - c));
//        }
//        public override double perimeter() { return a + b + c; }
//    }
//    class Rectangle : Figure
//    {
//        double a, b, i; //Стороны
//        Конструктор
//        public Rectangle(double a, double b) { this.a = a; this.b = b; }
//        public override double square() { return i = a * b; }
//        public override double perimeter() { return (a * b) * 2; }
//    }
//    class Test
//    {
//        public static void Main()
//        {
//            Figure f1, f2;
//            f1 = new Triangle(3, 4, 5); f2 = new Rectangle(2, 6);
//            System.Console.WriteLine(f1.perimeter() + ", " + f1.square());
//            System.Console.WriteLine(f2.perimeter() + ", " + f2.square());
//        }
//    }
//}

using System;

public abstract class Stack
{
    public Stack() { }

    // Добавить элемент в стек
    public abstract void put(int item);

    // Удалить элемент с вершины стека
    public abstract void remove();

    // Прочитать элемент на вершине стека
    public abstract int item();

    // Проверить, пуст ли стек
    public abstract bool IsEmpty();
}

public class Linkable
{
    public Linkable() { }

    public int info;
    public Linkable next;
}

public class ListStack : Stack
{
    private Linkable top;

    public ListStack()
    {
        top = new Linkable();
    }

    // Добавить элемент
    public override void put(int item)
    {
        Linkable newitem = new Linkable();
        newitem.info = item;
        newitem.next = top.next;
        top.next = newitem;
    }

    // Удалить элемент
    public override void remove()
    {
        if (!IsEmpty())
        {
            top.next = top.next.next;
        }
    }

    // Прочитать верхний элемент
    public override int item()
    {
        if (IsEmpty())
        {
            throw new InvalidOperationException("Стек пуст.");
        }

        return top.next.info;
    }

    // Проверить, пуст ли стек
    public override bool IsEmpty()
    {
        return top.next == null;
    }
}

internal class Program
{
    static void Main()
    {
        TestStack();
        Console.ReadKey();
    }

    public static void TestStack()
    {
        ListStack stack = new ListStack();

        stack.put(7);
        stack.put(9);
        Console.WriteLine(stack.item());

        stack.remove();
        Console.WriteLine(stack.item());

        stack.put(11);
        stack.put(13);
        Console.WriteLine(stack.item());

        stack.remove();
        Console.WriteLine(stack.item());

        if (!stack.IsEmpty())
        {
            stack.remove();
        }

        Console.WriteLine(stack.item());
    }
}