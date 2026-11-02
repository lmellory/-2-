using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace лаба_4
{
    // 1. Иерархия классов
    public class State
    {
        public string Name { get; set; }
        public long Population { get; set; }
        public string Capital { get; set; }

        public State()
        {
            Name = "No name";
            Population = 0;
            Capital = "No indeteficate";
        }

        public State(string name, long population, string capital)
        {
            Name = name;
            Population = population;
            Capital = capital;
        }

        public virtual string GetDetailInfo()
        {
            return $"[Государство]\r\nНазвание: {Name}\r\nСтолица: {Capital}\r\nНаселение: {Population:N0} чел.";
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

    // 2. Класс формы с программным созданием интерфейса
    public partial class Form1 : Form
    {
        private List<State> itemsList = new List<State>();

        private ListBox listBoxObjects;
        private RichTextBox richTextBoxDetails;
        private Button btnUpdatePopNumber;
        private Button btnUpdatePopPercent;
        private Button btnAddKingdom;

        public Form1()
        {
            // Создаем элементы интерфейса в коде, чтобы не зависеть от битых designer-файлов
            this.Text = "Лабораторная работа 4";
            this.Width = 740;
            this.Height = 390;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            listBoxObjects = new ListBox();
            listBoxObjects.Location = new System.Drawing.Point(12, 12);
            listBoxObjects.Size = new System.Drawing.Size(260, 260);
            listBoxObjects.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            listBoxObjects.SelectedIndexChanged += new EventHandler(this.listBoxObjects_SelectedIndexChanged);
            this.Controls.Add(listBoxObjects);

            richTextBoxDetails = new RichTextBox();
            richTextBoxDetails.Location = new System.Drawing.Point(288, 12);
            richTextBoxDetails.Size = new System.Drawing.Size(420, 260);
            richTextBoxDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            richTextBoxDetails.ReadOnly = true;
            this.Controls.Add(richTextBoxDetails);

            btnUpdatePopNumber = new Button();
            btnUpdatePopNumber.Location = new System.Drawing.Point(288, 285);
            btnUpdatePopNumber.Size = new System.Drawing.Size(200, 45);
            btnUpdatePopNumber.Text = "Изменить нас. (+100k)\nUpPop(long)";
            btnUpdatePopNumber.Click += new EventHandler(this.btnUpdatePopNumber_Click);
            this.Controls.Add(btnUpdatePopNumber);

            btnUpdatePopPercent = new Button();
            btnUpdatePopPercent.Location = new System.Drawing.Point(508, 285);
            btnUpdatePopPercent.Size = new System.Drawing.Size(200, 45);
            btnUpdatePopPercent.Text = "Увеличить на 5%\nUpPop(double)";
            btnUpdatePopPercent.Click += new EventHandler(this.btnUpdatePopPercent_Click);
            this.Controls.Add(btnUpdatePopPercent);

            btnAddKingdom = new Button();
            btnAddKingdom.Location = new System.Drawing.Point(12, 285);
            btnAddKingdom.Size = new System.Drawing.Size(260, 45);
            btnAddKingdom.Text = "Добавить королевство Испания";
            btnAddKingdom.Click += new EventHandler(this.btnAddKingdom_Click);
            this.Controls.Add(btnAddKingdom);

            this.Load += new EventHandler(this.Form1_Load);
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
                selected.UpPop(5.0);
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
}