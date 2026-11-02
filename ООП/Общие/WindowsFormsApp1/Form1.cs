using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace лаба_4
{
    
    public partial class Form1 : Form
    {
        private List<State> itemsList = new List<State>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            itemsList.Add(new State("Швейцария", 8700000, "Берн"));
            itemsList.Add(new Country("Гренландия", 2166086, 56000, "Нуук"));
            itemsList.Add(new Kingdom("Великобритания", 242495, 67000000, "Лондон", "Карл III"));
            itemsList.Add(new Kingdom("Швеция", 450295, 10400000, "Стокгольм", "Карл XVI Густав"));
            itemsList.Add(new State());

            RefreshListBox();
        }

        private void RefreshListBox()
        {
            listBoxObjects.DataSource = null;
            listBoxObjects.DataSource = itemsList;
        }

        private void listBoxObjects_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxObjects.SelectedItem is State selected)
            {
                richTextBoxDetails.Text = selected.GetDetailInfo();
            }
        }

        private void btnUpdatePopNumber_Click(object sender, EventArgs e)
        {
            if (listBoxObjects.SelectedItem is State selected)
            {
                selected.UpPop(selected.Population + 100000);
                listBoxObjects_SelectedIndexChanged(sender, e);
            }
        }

        private void btnUpdatePopPercent_Click(object sender, EventArgs e)
        {
            if (listBoxObjects.SelectedItem is State selected)
            {
                selected.UpPop(5000000.0);
                listBoxObjects_SelectedIndexChanged(sender, e);
            }
        }

        private void btnAddKingdom_Click(object sender, EventArgs e)
        {
            Kingdom newKingdom = new Kingdom("Испания", 505990, 47400000, "Мадрид", "Филипп VI");
            itemsList.Add(newKingdom);
            RefreshListBox();
            listBoxObjects.SelectedItem = newKingdom;
        }
    }

    
    public class State
    {
        public string Name { get; set; }
        public long Population { get; set; }
        public string Capital { get; set; }

        public State()
        {
            Name = "Нет имени";
            Population = 0;
            Capital = "нет столицы";
        }

        public State(string name, long population, string capital)
        {
            Name = name;
            Population = population;
            Capital = capital;
        }
        public string GetShortCode()
        {
            return Name.Length >= 3 ? Name.Substring(0, 3).ToUpper() : Name.ToUpper();
        }
        public virtual string GetDetailInfo()
        {
            return $"[Государство]\r\nНазвание: {Name}\r\nСтолица: {Capital}\r\nНаселение: {Population} чел.";
        }

        public virtual void UpPop(long newPopulation)
        {
            Population = newPopulation;
        }

        public virtual void UpPop(double persentChange)
        {
            Population = (long)(Population * (1 + persentChange / 100));
        }

        public override string ToString()
        {
            return $"{Name} (Государство)";
        }
    }

    public class Country : State
    {
        public double Area { get; set; }

        public Country() : base()
        {
            Area = 0;
        }

        public Country(string name, double area, long population, string capital) : base(name, population, capital)
        {
            Area = area;
        }
        public new string GetShortCode()
        {
            return $"CNTRY-{Name.ToUpper()}";
        }
        public override string GetDetailInfo()
        {
            return $"{base.GetDetailInfo()}\r\n[Свойства страны]\r\nПлощадь: {Area:N0} кв. км";
        }

        public override string ToString()
        {
            return $"{Name} (Страна)";
        }
    }

    public class Kingdom : Country
    {
        public string MonarchName { get; set; }

        public Kingdom() : base()
        {
            MonarchName = "Неизвестный монарх";
        }

        public Kingdom(string name, double area, long population, string capital, string monarchName)
            : base(name, area, population, capital)
        {
            MonarchName = monarchName;
        }

        public override string GetDetailInfo()
        {
            return $"{base.GetDetailInfo()}\r\n[Монархия]\r\nПравящий монарх: {MonarchName}";
        }

        public override string ToString()
        {
            return $"{Name} (Королевство)";
        }
    }
}