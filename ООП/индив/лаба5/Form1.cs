using System;
using System.Windows.Forms;

namespace лаба5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                if (!double.TryParse(txtRadius.Text, out double radius) || radius <= 0)
                {
                    MessageBox.Show("Введите корректное положительное число для радиуса!",
                                    "Ошибка ввода",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                    return;
                }

                Circle circle = new Circle(radius);
                InscribedSquare square = new InscribedSquare(circle);

                txtOutput.Text = $"=== {circle.Name} ===\r\n" +
                                 $"Радиус: {circle.Radius:F4}\r\n" +
                                 $"Площадь: {circle.Area():F4}\r\n" +
                                 $"Периметр: {circle.Perimeter():F4}\r\n\r\n" +
                                 $"=== {square.Name} ===\r\n" +
                                 $"Длина стороны: {square.Side:F4}\r\n" +
                                 $"Площадь: {square.Area():F4}\r\n" +
                                 $"Периметр: {square.Perimeter():F4}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}