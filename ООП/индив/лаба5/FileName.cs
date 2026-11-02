using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using лаба5;

namespace лаба5
{
    public abstract class Shape
    {
        public abstract string Name { get; }
        public abstract double Area();
        public abstract double Perimeter();
        public virtual void PrintInfo()
        {
            Console.WriteLine($"=== {Name} ===");
            Console.WriteLine($"Площадь: {Area()}");
            Console.WriteLine($"Периметр: {Perimeter()}");
        }
    }
    public class Circle : Shape
    {
        public double Radius { get; set; }
        public override string Name => "Круг";
        public Circle(double radius)
        {
            Radius = radius;
        }
        public override double Area()
        {
            return Math.PI * Radius * Radius;
        }
        public override double Perimeter()
        {
            return 2 * Math.PI * Radius;
        }
        public override void PrintInfo()
        {
            base.PrintInfo();
            Console.WriteLine($"Радиус: {Radius}");
        }
    }
    public class InscribedSquare : Shape
    {
        public Circle BoundingCircle { get; }

        public override string Name => "Вписанный квадрат";

        public InscribedSquare(Circle boundingCircle)
        {
            BoundingCircle = boundingCircle ?? throw new ArgumentNullException(nameof(boundingCircle));
        }


        public double Side => BoundingCircle.Radius * Math.Sqrt(2);

        public override double Area()
        {
            return Math.Pow(Side, 2);
        }

        public override double Perimeter()
        {
            return 4 * Side;
        }

        public override void PrintInfo()
        {
            base.PrintInfo();
            Console.WriteLine($"Длина стороны: {Side}");
        }
    }
}



