using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace voaterapp
{
    public partial class Form1 : Form
    {
        private VoterCollection votersCollection;

        public Form1()
        {
            InitializeComponent();
            InitializeVotersData();
        }

        private void InitializeVotersData()
        {
            votersCollection = new VoterCollection
            {
                new Voater("Петров Петр Петрович", 654321, "г. Санкт-Петербург, ул. Пушкина, д. 2"),
                new Voater("Иванов Иван Иванович", 123456, "г. Москва, ул. Ленина, д. 1"),
                new Voater("Сидоров Алексей Павлович", 445566, "г. Екатеринбург, ул. Ленина, д. 4"),
                new Voater("Сидоров Сидор Сидорович", 111111, "г. Новосибирск, ул. Гагарина, д. 3")
            };

            UpdateResults(votersCollection.ToList());
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string query = txtQuery.Text.Trim().ToLower();
            var list = votersCollection.ToList();

            if (!string.IsNullOrEmpty(query))
            {
                if (rbFullName.Checked)
                {
                    list = list.OfType<Voater>()
                               .Where(v => v.Fullname != null && v.Fullname.ToLower().Contains(query))
                               .Cast<ListItem>()
                               .ToList();
                }
                else if (rbAddress.Checked)
                {
                    list = list.OfType<Voater>()
                               .Where(v => v.Address != null && v.Address.ToLower().Contains(query))
                               .Cast<ListItem>()
                               .ToList();
                }
            }

            UpdateResults(list);
        }

        private void btnSort_Click(object sender, EventArgs e)
        {
            votersCollection.SortByFullName();
            UpdateResults(votersCollection.ToList());
        }

        private void UpdateResults(List<ListItem> list)
        {
            if (list == null) list = new List<ListItem>();

            lstResults.DataSource = null;
            lstResults.DataSource = list;
            lblStatus.Text = "Найдено записей: " + list.Count;
        }
    }
}