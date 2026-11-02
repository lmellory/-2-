using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace ComplexCalculator
{
    public class MainForm : Form
    {
        private readonly TextBox _txtReal1 = new TextBox();
        private readonly TextBox _txtImaginary1 = new TextBox();
        private readonly TextBox _txtReal2 = new TextBox();
        private readonly TextBox _txtImaginary2 = new TextBox();
        private readonly Label _lblResult = new Label();

        public MainForm()
        {
            Text = "Калькулятор комплексных чисел";
            Width = 460;
            Height = 320;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;

            BuildLayout();
        }

        private void BuildLayout()
        {
            // ---- Первое число ----
            var lblNum1 = new Label { Text = "Число 1 (a + bi):", Left = 20, Top = 20, Width = 150 };
            _txtReal1.SetBounds(180, 18, 100, 24);
            _txtImaginary1.SetBounds(300, 18, 100, 24);
            var lblPlus1 = new Label { Text = "+ i·", Left = 285, Top = 22, Width = 20 };

            // ---- Второе число ----
            var lblNum2 = new Label { Text = "Число 2 (a + bi):", Left = 20, Top = 60, Width = 150 };
            _txtReal2.SetBounds(180, 58, 100, 24);
            _txtImaginary2.SetBounds(300, 58, 100, 24);
            var lblPlus2 = new Label { Text = "+ i·", Left = 285, Top = 62, Width = 20 };

            // ---- Кнопки операций ----
            var btnAdd = new Button { Text = "+", Left = 20, Top = 110, Width = 90, Height = 35 };
            var btnSub = new Button { Text = "-", Left = 120, Top = 110, Width = 90, Height = 35 };
            var btnMul = new Button { Text = "*", Left = 220, Top = 110, Width = 90, Height = 35 };
            var btnDiv = new Button { Text = "/", Left = 320, Top = 110, Width = 90, Height = 35 };

            btnAdd.Click += (s, e) => Calculate((a, b) => a + b);
            btnSub.Click += (s, e) => Calculate((a, b) => a - b);
            btnMul.Click += (s, e) => Calculate((a, b) => a * b);
            btnDiv.Click += (s, e) => Calculate((a, b) => a / b);

            // ---- Результат ----
            var lblResultCaption = new Label { Text = "Результат:", Left = 20, Top = 170, Width = 100 };
            _lblResult.SetBounds(120, 170, 300, 30);
            _lblResult.Font = new Font(Font.FontFamily, 12, FontStyle.Bold);

            Controls.AddRange(new Control[]
            {
                lblNum1, _txtReal1, lblPlus1, _txtImaginary1,
                lblNum2, _txtReal2, lblPlus2, _txtImaginary2,
                btnAdd, btnSub, btnMul, btnDiv,
                lblResultCaption, _lblResult
            });
        }

        private void Calculate(Func<ComplexNumber, ComplexNumber, ComplexNumber> operation)
        {
            if (!TryParseInputs(out var a, out var b))
                return;

            try
            {
                var result = operation(a, b);
                _lblResult.Text = result.ToString();
                _lblResult.ForeColor = Color.Black;
            }
            catch (DivideByZeroException ex)
            {
                _lblResult.Text = "Ошибка";
                _lblResult.ForeColor = Color.Red;
                MessageBox.Show(ex.Message, "Ошибка вычисления",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool TryParseInputs(out ComplexNumber a, out ComplexNumber b)
        {
            a = default;
            b = default;

            if (!TryParseDouble(_txtReal1.Text, out double a1) ||
                !TryParseDouble(_txtImaginary1.Text, out double b1) ||
                !TryParseDouble(_txtReal2.Text, out double a2) ||
                !TryParseDouble(_txtImaginary2.Text, out double b2))
            {
                MessageBox.Show("Все поля должны содержать корректные числа.",
                    "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            a = new ComplexNumber(a1, b1);
            b = new ComplexNumber(a2, b2);
            return true;
            
        }

        private static bool TryParseDouble(string text, out double value)
            => double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
    }
}