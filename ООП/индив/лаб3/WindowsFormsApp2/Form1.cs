using System;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        private Workshop _workshop = SampleData.Create();

        public Form1()
        {
            InitializeComponent();
            foreach (Product p in _workshop.GetProducts())
                cbProducts.Items.Add(p);
        }

        // --- вспомогательные методы ---

        private Product GetSelectedProduct()
        {
            Product product = cbProducts.SelectedItem as Product;
            if (product == null)
                MessageBox.Show("Выберите изделие");
            return product;
        }

        private void ShowComposition(Product product)
        {
            lbOutput.Items.Clear();
            foreach (var line in _workshop.GetComposition(product.Article))
                lbOutput.Items.Add(line.Part.Name + " — " + line.Quantity + " шт.");
        }

        private void ShowWorkers()
        {
            lbOutput.Items.Clear();
            foreach (Worker w in _workshop.GetWorkers())
                lbOutput.Items.Add(w);
        }

        // --- вывод информации ---

        private void btnProducts_Click(object sender, EventArgs e)
        {
            lbOutput.Items.Clear();
            foreach (Product p in _workshop.GetProducts())
                lbOutput.Items.Add(p);
        }

        private void btnWorkers_Click(object sender, EventArgs e)
        {
            ShowWorkers();
        }

        private void btnSuppliers_Click(object sender, EventArgs e)
        {
            lbOutput.Items.Clear();
            foreach (Supplier s in _workshop.GetSuppliers())
                lbOutput.Items.Add(s);
        }

        private void btnComposition_Click(object sender, EventArgs e)
        {
            Product product = GetSelectedProduct();
            if (product != null)
                ShowComposition(product);
        }

        // --- изменение данных ---

        private void btnChangeQuantity_Click(object sender, EventArgs e)
        {
            Product product = GetSelectedProduct();
            if (product == null) return;

            try
            {
                _workshop.ChangeQuantity(product.Article, txtArticle.Text.Trim(), (int)nudQuantity.Value);
                ShowComposition(product);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnChangePosition_Click(object sender, EventArgs e)
        {
            try
            {
                _workshop.ChangePosition(txtFullName.Text.Trim(), txtPosition.Text.Trim());
                ShowWorkers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // --- тесты ---

        private void btnTests_Click(object sender, EventArgs e)
        {
            lbOutput.Items.Clear();
            foreach (string line in Tests.Run())
                lbOutput.Items.Add(line);
        }
    }
}