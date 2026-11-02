
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace ShipCatalogApp
{
    public class Form1 : Form
    {
        private List<Ship> shipsDatabase;

        private DataGridView dataGridViewShips;

        private TextBox txtDistance;
        private TextBox txtFuelPrice;
        private ComboBox cmbMode;
        private Button btnCalculate;

        private TextBox txtSearch;
        private Button btnSearch;

        public Form1()
        {
            shipsDatabase = ShipRepository.GetDatabase();

            SetupCustomComponents();
        }

        private void SetupCustomComponents()
        {
            // Настройки формы
            this.Text = "Справочник кораблей и расчет стоимости перехода";
            this.Width = 1000;
            this.Height = 600;
            this.StartPosition = FormStartPosition.CenterScreen;

            // =========================
            // ВЕРХНЯЯ ПАНЕЛЬ
            // =========================

            Panel panelTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 100
            };

            // Расстояние
            Label lblDist = new Label
            {
                Text = "Расстояние (км):",
                Left = 15,
                Top = 20,
                AutoSize = true
            };

            txtDistance = new TextBox
            {
                Text = "1800",
                Left = 120,
                Top = 17,
                Width = 80
            };

            // Цена топлива
            Label lblPrice = new Label
            {
                Text = "Цена топлива:",
                Left = 215,
                Top = 20,
                AutoSize = true
            };

            txtFuelPrice = new TextBox
            {
                Text = "50",
                Left = 300,
                Top = 17,
                Width = 60
            };

            // Режим
            Label lblMode = new Label
            {
                Text = "Режим:",
                Left = 380,
                Top = 20,
                AutoSize = true
            };

            cmbMode = new ComboBox
            {
                Left = 430,
                Top = 17,
                Width = 90,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            cmbMode.Items.Add("eco");
            cmbMode.Items.Add("max");
            cmbMode.SelectedIndex = 0;

            // Кнопка расчёта
            btnCalculate = new Button
            {
                Text = "Рассчитать",
                Left = 540,
                Top = 15,
                Width = 110,
                Height = 30
            };

            btnCalculate.Click += BtnCalculate_Click;

            // =========================
            // ПОИСК
            // =========================

            Label lblSearch = new Label
            {
                Text = "Поиск корабля:",
                Left = 15,
                Top = 65,
                AutoSize = true
            };

            txtSearch = new TextBox
            {
                Left = 120,
                Top = 62,
                Width = 180
            };

            btnSearch = new Button
            {
                Text = "Найти",
                Left = 310,
                Top = 60,
                Width = 90,
                Height = 30
            };

            btnSearch.Click += BtnSearch_Click;

            // Добавляем элементы на верхнюю панель
            panelTop.Controls.Add(lblDist);
            panelTop.Controls.Add(txtDistance);

            panelTop.Controls.Add(lblPrice);
            panelTop.Controls.Add(txtFuelPrice);

            panelTop.Controls.Add(lblMode);
            panelTop.Controls.Add(cmbMode);

            panelTop.Controls.Add(btnCalculate);

            panelTop.Controls.Add(lblSearch);
            panelTop.Controls.Add(txtSearch);
            panelTop.Controls.Add(btnSearch);

            // =========================
            // ТАБЛИЦА
            // =========================

            dataGridViewShips = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect
            };

            dataGridViewShips.Columns.Add("Name", "Название");
            dataGridViewShips.Columns.Add("Type", "Тип корабля");
            dataGridViewShips.Columns.Add("Year", "Год");
            dataGridViewShips.Columns.Add("Displacement", "Водоизмещение (т)");
            dataGridViewShips.Columns.Add("Cost", "Стоимость перехода (руб.)");

            // Добавляем элементы на форму
            this.Controls.Add(dataGridViewShips);
            this.Controls.Add(panelTop);

            // Первоначальный вывод
            CalculateAndDisplay();
        }

        // =========================
        // РАССЧИТАТЬ
        // =========================

        private void BtnCalculate_Click(object sender, EventArgs e)
        {
            CalculateAndDisplay();
        }

        private void CalculateAndDisplay()
        {
            if (!double.TryParse(txtDistance.Text, out double distance))
            {
                MessageBox.Show(
                    "Введите корректное расстояние!",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            if (!double.TryParse(txtFuelPrice.Text, out double fuelPrice))
            {
                MessageBox.Show(
                    "Введите корректную цену топлива!",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            string travelMode = cmbMode.SelectedItem.ToString();

            dataGridViewShips.Rows.Clear();

            foreach (Ship ship in shipsDatabase)
            {
                double cost = ship.CalculateTripCost(
                    distance,
                    fuelPrice,
                    travelMode);

                dataGridViewShips.Rows.Add(
                    ship.Name,
                    ship.ShipType,
                    ship.Year,
                    ship.Displacement,
                    cost.ToString("N2")
                );
            }
        }

        // =========================
        // ПОИСК
        // =========================

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            string searchName = txtSearch.Text.Trim();

            if (searchName == "")
            {
                MessageBox.Show(
                    "Введите название корабля!",
                    "Поиск",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            Ship foundShip = null;

            // Поиск по списку
            for (int i = 0; i < shipsDatabase.Count; i++)
            {
                if (shipsDatabase[i].Name.Equals(
                    searchName,
                    StringComparison.OrdinalIgnoreCase))
                {
                    foundShip = shipsDatabase[i];
                    break;
                }
            }

            if (foundShip != null)
            {
                MessageBox.Show(
                    "Корабль найден!\n\n" +
                    "Название: " + foundShip.Name + "\n" +
                    "Год: " + foundShip.Year + "\n" +
                    "Место: " + foundShip.Place + "\n" +
                    "Тип: " + foundShip.ShipType + "\n" +
                    "Порт: " + foundShip.Port + "\n" +
                    "Водоизмещение: " + foundShip.Displacement + " т\n" +
                    "Грузоподъёмность: " + foundShip.CargoCapacity + " т",
                    "Результат поиска",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(
                    "Корабль \"" + searchName + "\" не найден.",
                    "Поиск",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }
    }
}


