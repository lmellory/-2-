using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace лаб4
{
    internal class Program
    {
        public class Fnd
        {
            protected string name;
            protected int credit;

            public Fnd() { }

            public Fnd(string name, int sum)
            {
                this.name = name;
                credit = sum;
            }

            public virtual void VirtMethod()
            {
                Console.WriteLine("Отец: " + this.ToString());
            }

            public override string ToString()
            {
                return String.Format("поля: name = {0}, credit = {1}", name, credit);
            }

            public void NonVirtMethod()
            {
                Console.WriteLine("Мать: " + this.ToString());
            }

            public void Analysis()
            {
                Console.WriteLine("Простой анализ");
            }

            public void Work()
            {
                VirtMethod();
                NonVirtMethod();
                Analysis();
            }
        }

        public class print : Fnd
        {
            private int debet;

            public print() : base() { }

            public print(string name, int sum, int debet) : base(name, sum)
            {
                this.debet = debet;
            }

            public override void VirtMethod()
            {
                Console.WriteLine("Сын: " + this.ToString());
            }

            public override string ToString()
            {
                return String.Format("поля: name = {0}, credit = {1}, debet = {2}", name, credit, debet);
            }

           
            public new void Work()
            {
                VirtMethod();
                NonVirtMethod();
                Analysis();
            }
        }

        static void Main(string[] args)
        {
           
            print obj = new print("Иван", 5000, 1200);
            obj.Work();

            Console.ReadLine();
        }
    }
}