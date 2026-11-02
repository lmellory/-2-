using System.Drawing;
using System.Windows.Forms;

partial class Form1
{
    private TextBox txtName;
    private TextBox txtPlant;
    private TextBox txtManager;
    private NumericUpDown numWorkers;
    private TextBox txtEquipment;
    private TextBox txtProducts;
    private Button btnCreate;

    private Label lblOutputBase;
    private ListBox lstEquipment;
    private ListBox lstProducts;
    private TextBox txtInterfaceDemo;

    private void InitializeComponent()
    {
        this.Text = "Управление цехами предприятия";
        this.Width = 540;
        this.Height = 600;
        this.StartPosition = FormStartPosition.CenterScreen;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;

        // Панель ввода
        var groupInput = new GroupBox { Text = "Ввод данных цеха", Left = 15, Top = 15, Width = 495, Height = 250 };

        groupInput.Controls.Add(new Label { Text = "Название цеха:", Left = 15, Top = 25, Width = 120 });
        txtName = new TextBox { Text = "Механический цех №2", Left = 140, Top = 22, Width = 330 };
        groupInput.Controls.Add(txtName);

        groupInput.Controls.Add(new Label { Text = "Завод:", Left = 15, Top = 55, Width = 120 });
        txtPlant = new TextBox { Text = "Завод «Прогресс»", Left = 140, Top = 52, Width = 330 };
        groupInput.Controls.Add(txtPlant);

        groupInput.Controls.Add(new Label { Text = "Начальник:", Left = 15, Top = 85, Width = 120 });
        txtManager = new TextBox { Text = "Иванов И.И.", Left = 140, Top = 82, Width = 330 };
        groupInput.Controls.Add(txtManager);

        groupInput.Controls.Add(new Label { Text = "Рабочих:", Left = 15, Top = 115, Width = 120 });
        numWorkers = new NumericUpDown { Left = 140, Top = 112, Width = 100, Minimum = 1, Maximum = 10000, Value = 50 };
        groupInput.Controls.Add(numWorkers);

        groupInput.Controls.Add(new Label { Text = "Оборудование\n( через запятую ):", Left = 15, Top = 145, Width = 120, Height = 30 });
        txtEquipment = new TextBox { Text = "Станок ЧПУ, Пресс, Сварочный аппарат", Left = 140, Top = 145, Width = 330 };
        groupInput.Controls.Add(txtEquipment);

        groupInput.Controls.Add(new Label { Text = "Изделия\n( через запятую ):", Left = 15, Top = 180, Width = 120, Height = 30 });
        txtProducts = new TextBox { Text = "Валы, Шестерни, Корпуса", Left = 140, Top = 180, Width = 330 };
        groupInput.Controls.Add(txtProducts);

        btnCreate = new Button { Text = "Создать объект и применить интерфейсы", Left = 140, Top = 215, Width = 330, Height = 28 };
        btnCreate.Click += BtnCreate_Click;
        groupInput.Controls.Add(btnCreate);

        this.Controls.Add(groupInput);

        // Панель вывода
        var groupOutput = new GroupBox { Text = "Вывод информации и демонстрация полиморфизма", Left = 15, Top = 275, Width = 495, Height = 275 };

        lblOutputBase = new Label { Text = "Базовая информация:", Left = 15, Top = 25, Width = 465, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
        groupOutput.Controls.Add(lblOutputBase);

        groupOutput.Controls.Add(new Label { Text = "Оборудование:", Left = 15, Top = 50, Width = 220 });
        lstEquipment = new ListBox { Left = 15, Top = 70, Width = 220, Height = 75 };
        groupOutput.Controls.Add(lstEquipment);

        groupOutput.Controls.Add(new Label { Text = "Изделия:", Left = 250, Top = 50, Width = 220 });
        lstProducts = new ListBox { Left = 250, Top = 70, Width = 220, Height = 75 };
        groupOutput.Controls.Add(lstProducts);

        groupOutput.Controls.Add(new Label { Text = "Результат кастинга интерфейсов (коллизия имен):", Left = 15, Top = 155, Width = 465 });
        txtInterfaceDemo = new TextBox { Left = 15, Top = 175, Width = 455, Height = 75, Multiline = true, ReadOnly = true };
        groupOutput.Controls.Add(txtInterfaceDemo);

        this.Controls.Add(groupOutput);
    }
}