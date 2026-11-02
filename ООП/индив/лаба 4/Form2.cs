using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace лаба_4
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
    }
}
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace лаба_4
{
    public partial class Form1 : Form
    {
        // Коллекция базового типа State для демонстрации полиморфизма
        private List<State> itemsList = new List<State>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Наполнение объектами в точном соответствии с вашими конструкторами:
            // State: (name, population, capital)
            // Country: (name, area, population, capital)
            // Kingdom: (name, area, population, capital, monarchName)

            itemsList.Add(new State("Швейцария", 8700000, "Берн"));
            itemsList.Add(new Country("Гренландия", 2166086, 56000, "Нуук"));
            itemsList.Add(new Kingdom("Великобритания", 242495, 67000000, "Лондон", "Карл III"));
            itemsList.Add(new Kingdom("Швеция", 450295, 10400000, "Стокгольм", "Карл XVI Густав"));

            // Объект, созданный конструктором по умолчанию
            itemsList.Add(new State());

            RefreshListBox();
        }

        private void RefreshListBox()
        {
            listBoxObjects.DataSource = null;
            listBoxObjects.DataSource = itemsList;
        }

        // Выбор элемента в списке (полиморфный вызов GetDetailInfo)
        private void listBoxObjects_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxObjects.SelectedItem is State selected)
            {
                // Вызов виртуального метода GetDetailInfo()
                richTextBoxDetails.Text = selected.GetDetailInfo();
                statusLabel.Text = $"Выбран объект класса: {selected.GetType().Name}";
            }
        }

        // Вызов перегрузки №1: UpPop(long)
        private void btnUpdatePopNumber_Click(object sender, EventArgs e)
        {
            if (listBoxObjects.SelectedItem is State selected)
            {
                selected.UpPop(selected.Population + 100000); // Новое значение
                listBoxObjects_SelectedIndexChanged(sender, e);
                statusLabel.Text = "Население увеличено на 100 000 (UpPop(long))";
            }
        }

        // Вызов перегрузки №2: UpPop(double)
        private void btnUpdatePopPercent_Click(object sender, EventArgs e)
        {
            if (listBoxObjects.SelectedItem is State selected)
            {
                selected.UpPop(5.0); // +5%
                listBoxObjects_SelectedIndexChanged(sender, e);
                statusLabel.Text = "Население увеличено на 5% (UpPop(double))";
            }
        }

        // Добавление нового объекта Kingdom
        private void btnAddKingdom_Click(object sender, EventArgs e)
        {
            Kingdom newKingdom = new Kingdom("Испания", 505990, 47400000, "Мадрид", "Филипп VI");
            itemsList.Add(newKingdom);
            RefreshListBox();
            listBoxObjects.SelectedItem = newKingdom;
            statusLabel.Text = "Добавлено новое Королевство!";
        }
    }
}