using System;
using System.Drawing;
using System.Windows.Forms;

namespace ArithmeticWordArchiver
{
    public partial class Form1 : Form
    {
        // Создаем фасад для архивации
        private readonly ArchiverFacade _archiver = new ArchiverFacade();
        private const string ArchiveFileName = "CompressedArchive.docx";

        public Form1()
        {
            InitializeComponent();
        }

        private void btnArchive_Click(object sender, EventArgs e)
        {
            try
            {
                string textToCompress = txtInputText.Text;
                if (string.IsNullOrWhiteSpace(textToCompress))
                {
                    MessageBox.Show("Введите текст для сжатия!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Вызываем архивацию
                _archiver.ArchiveToWord(textToCompress, ArchiveFileName);

                // Получаем результат для отображения на форме
                ArithmeticCoder coder = new ArithmeticCoder();
                CompressionResult result = coder.Compress(textToCompress);

                txtEncodedValue.Text = result.EncodedValue.ToString();

                // Заполняем таблицу частот
                dgvFrequencies.Rows.Clear();
                foreach (var kvp in result.Table.Frequencies)
                {
                    string charDisplay = kvp.Key == ' ' ? "[Пробел]" : kvp.Key.ToString();
                    dgvFrequencies.Rows.Add(charDisplay, (int)kvp.Key, kvp.Value);
                }

                lblStatus.Text = "Статус: Успешно заархивировано в " + ArchiveFileName;
                lblStatus.ForeColor = Color.Green;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при архивации: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Статус: Ошибка!";
                lblStatus.ForeColor = Color.Red;
            }
        }

        private void btnUnarchive_Click(object sender, EventArgs e)
        {
            try
            {
                // Разархивация из файла Word
                string restoredText = _archiver.UnarchiveFromWord(ArchiveFileName);
                txtRestoredText.Text = restoredText;

                lblStatus.Text = "Статус: Текст успешно декодирован из Word!";
                lblStatus.ForeColor = Color.Green;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при разархивации: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Статус: Ошибка чтения файла!";
                lblStatus.ForeColor = Color.Red;
            }
        }
    }
}