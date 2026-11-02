using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private void BtnCreate_Click(object sender, EventArgs e)
    {
        // Ввод данных из элементов интерфейса
        string name = txtName.Text;
        string plant = txtPlant.Text;
        string manager = txtManager.Text;
        int workers = (int)numWorkers.Value;

        List<string> equipment = txtEquipment.Text
            .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(s => s.Trim())
            .ToList();

        List<string> products = txtProducts.Text
            .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(s => s.Trim())
            .ToList();

        // Создание объекта цеха
        Workshop workshop = new Workshop(name, plant, manager, equipment, products, workers);

        // Вывод информации через базовый класс и свойства
        lblOutputBase.Text = $"Цех: {workshop.Name} | {workshop.PlantName} | Нач.: {workshop.ManagerFullName} | {workshop.GetBaseInfo()}";

        lstEquipment.Items.Clear();
        foreach (var eq in workshop.EquipmentList)
        {
            lstEquipment.Items.Add(eq);
        }

        lstProducts.Items.Clear();
        foreach (var prod in workshop.ProductsList)
        {
            lstProducts.Items.Add(prod);
        }

        // Демонстрация обертывания и кастинга к обоим интерфейсам с одинаковым именем метода (коллизия)
        string reportText = workshop.GetReportInfo();
        string summaryText = workshop.GetSummaryInfo();

        txtInterfaceDemo.Text = $"{reportText}{Environment.NewLine}{summaryText}{Environment.NewLine}" +
                                $"[IComparable проверка] Сравнение штата с эталоном (30 чел): {workshop.CompareTo(new Workshop("Тест", "Завод", "Менеджер", new List<string>(), new List<string>(), 30))}";
    }
}