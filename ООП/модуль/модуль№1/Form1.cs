using System;
using System.Drawing;
using System.Windows.Forms;

namespace модуль_1
{
    
    public partial class Form1 : Form
    {
        private ObjectManager manager;

        public Form1()
        {
            InitializeComponent();
            txtSize.Text = "16"; 
        }

        private void btnFill_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtSize.Text, out int size) || size < 5 || size > 50)
            {
                MessageBox.Show("Введите корректное число от 5 до 50!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            manager = new ObjectManager(size);
            int[,] matrix = manager.ProcessMatrix();

            dataGridViewMatrix.Columns.Clear();
            dataGridViewMatrix.Rows.Clear();
            dataGridViewInfo.Columns.Clear();
            dataGridViewInfo.Rows.Clear();

           
            for (int j = 0; j < size; j++)
            {
                var col = new DataGridViewTextBoxColumn();
                col.Width = 25;
                dataGridViewMatrix.Columns.Add(col);
            }

            for (int i = 0; i < size; i++)
            {
                dataGridViewMatrix.Rows.Add();
                for (int j = 0; j < size; j++)
                {
                    int val = matrix[i, j];
                    dataGridViewMatrix.Rows[i].Cells[j].Value = val;

                    
                    if (val == 1)
                    {
                        
                        dataGridViewMatrix.Rows[i].Cells[j].Style.BackColor = Color.LightGreen;
                    }
                    else if (val == 2)
                    {
                        
                        dataGridViewMatrix.Rows[i].Cells[j].Style.BackColor = Color.LightCoral;
                    }
                    else
                    {
                        dataGridViewMatrix.Rows[i].Cells[j].Style.BackColor = Color.White;
                    }
                }
            }

           
            dataGridViewInfo.Columns.Add("InfoCol", "Информация о классах");
            dataGridViewInfo.Columns[0].Width = 260;

            string[] infoRows = manager.GetInfo().Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var line in infoRows)
            {
                dataGridViewInfo.Rows.Add(line);
            }
        }

        private void txtSize_TextChanged(object sender, EventArgs e)
        {

        }
    }


    public abstract class BaseDrawer
    {
        protected int size;
        public BaseDrawer(int size) { this.size = size; }
        public abstract void Draw(int[,] matrix);
        public virtual string GetMessage() => "Базовый класс";
    }

    
    public class ZeroDrawer : BaseDrawer
    {
        public ZeroDrawer(int size) : base(size) { }

        public override void Draw(int[,] matrix)
        {
            for (int i = 0; i < size; i++)
                for (int j = 0; j < size; j++)
                    matrix[i, j] = 0;
        }
        public override string GetMessage() => "Класс нулей (фон)";
    }


    public class CircleDrawer : BaseDrawer
    {
        public CircleDrawer(int size) : base(size) { }

        public override void Draw(int[,] matrix)
        {
            double center = size / 2.0;
            double radius = size / 3.0; 

            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                 
                    if (Math.Pow(i - center, 2) + Math.Pow(j - center, 2) <= Math.Pow(radius, 2))
                    {
                        matrix[i, j] = 1;
                    }
                }
            }
        }
        public override string GetMessage() => "Класс единиц ";
    }

  
    public class TriangleDrawer : BaseDrawer
    {
        public TriangleDrawer(int size) : base(size) { }

        public override void Draw(int[,] matrix)
        {
            
            int limit = size / 2;
            for (int i = 0; i < limit; i++)
            {
                
                for (int j = 0; j <= limit - i; j++)
                {
                    matrix[i, j] = 2;
                }
            }
        }
        public new string GetMessage() => "Класс двоек ";
    }

   
    public class ObjectManager
    {
        private ZeroDrawer zeroObj;
        private CircleDrawer circleObj;
        private TriangleDrawer triangleObj;
        private int size;

        public ObjectManager(int size)
        {
            this.size = size;
            zeroObj = new ZeroDrawer(size);
            circleObj = new CircleDrawer(size);
            triangleObj = new TriangleDrawer(size);
        }

        public int[,] ProcessMatrix()
        {
            int[,] matrix = new int[size, size];
            zeroObj.Draw(matrix);
            circleObj.Draw(matrix);
            triangleObj.Draw(matrix);
            return matrix;
        }

        public string GetInfo()
        {
            return $"{zeroObj.GetMessage()}\n{circleObj.GetMessage()}\n{triangleObj.GetMessage()}";
        }
    }
}