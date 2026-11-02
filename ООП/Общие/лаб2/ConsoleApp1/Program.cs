

using System;

namespace ConsoleApp1
{
    internal class Program
    {
        public class Pers
        {
            string fam = "", status = "", zdor = "";
            int vozrast = 0, zrpl = 0;

            public string Fam
            {
                set
                {
                    if (fam == "")
                        fam = value;
                }
                get
                {
                    return fam;
                }
            }

            public string Status
            {
                get
                {
                    return status;
                }
            }

            public int Vozrast
            {
                set
                {
                    vozrast = value;

                    if (vozrast < 7)
                        status = "ребенок";
                    else if (vozrast < 17)
                        status = "школьник";
                    else if (vozrast < 22)
                        status = "студент";
                    else
                        status = "служащий";
                }

                get
                {
                    return vozrast;
                }
            }

            public int Zrpl
            {
                set
                {
                    zrpl = value;
                }
            }

            // Конструктор
            public Pers()
            {
            }

            public Pers(string fam)
            {
                this.fam = fam;
            }

            // максимальное число детей
            const int Child_Max = 10;

            Pers[] children = new Pers[Child_Max];

            // число детей
            int count_children = 0;

            public int Count_children
            {
                get
                {
                    return count_children;
                }
            }

            // индексатор
            public Pers this[int i]
            {
                get
                {
                    if (i >= 0 && i < count_children)
                        return children[i];
                    else
                        return children[0];
                }

                set
                {
                    if (i == count_children && i < Child_Max)
                    {
                        children[i] = value;
                        count_children++;
                    }
                }
            }
        }

        public void TestPersChildren()
        {
            Pers pers1 = new Pers(),
                 pers2 = new Pers();

            pers1.Fam = "Петров";
            pers1.Vozrast = 42;
            pers1.Zrpl = 10000;

            pers1[pers1.Count_children] = pers2;

            pers2.Fam = "Петров";
            pers2.Vozrast = 21;
            pers2.Zrpl = 1000;

            Pers pers3 = new Pers("Петрова");

            pers1[pers1.Count_children] = pers3;

            pers3.Fam = "Петрова";
            pers3.Vozrast = 5;

            Console.WriteLine(
                "Фам={0}, возраст={1}, статус={2}",
                pers1.Fam,
                pers1.Vozrast,
                pers1.Status);

            Console.WriteLine(
                "Сын={0}, возраст={1}, статус={2}",
                pers1[0].Fam,
                pers1[0].Vozrast,
                pers1[0].Status);

            Console.WriteLine(
                "Дочь={0}, возраст={1}, статус={2}",
                pers1[1].Fam,
                pers1[1].Vozrast,
                pers1[1].Status);
        }

        static void Main(string[] args)
        {
            Program p = new Program();

            p.TestPersChildren();
        }
    }
}
