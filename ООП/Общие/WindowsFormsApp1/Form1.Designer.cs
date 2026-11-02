namespace лаба_4
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.listBoxObjects = new System.Windows.Forms.ListBox();
            this.richTextBoxDetails = new System.Windows.Forms.RichTextBox();
            this.btnUpdatePopNumber = new System.Windows.Forms.Button();
            this.btnUpdatePopPercent = new System.Windows.Forms.Button();
            this.btnAddKingdom = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // listBoxObjects
            // 
            this.listBoxObjects.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.listBoxObjects.FormattingEnabled = true;
            this.listBoxObjects.ItemHeight = 20;
            this.listBoxObjects.Location = new System.Drawing.Point(12, 12);
            this.listBoxObjects.Name = "listBoxObjects";
            this.listBoxObjects.Size = new System.Drawing.Size(260, 264);
            this.listBoxObjects.TabIndex = 0;
            this.listBoxObjects.SelectedIndexChanged += new System.EventHandler(this.listBoxObjects_SelectedIndexChanged);
            // 
            // richTextBoxDetails
            // 
            this.richTextBoxDetails.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.richTextBoxDetails.Location = new System.Drawing.Point(288, 12);
            this.richTextBoxDetails.Name = "richTextBoxDetails";
            this.richTextBoxDetails.ReadOnly = true;
            this.richTextBoxDetails.Size = new System.Drawing.Size(420, 264);
            this.richTextBoxDetails.TabIndex = 1;
            this.richTextBoxDetails.Text = "";
            // 
            // btnUpdatePopNumber
            // 
            this.btnUpdatePopNumber.Location = new System.Drawing.Point(288, 290);
            this.btnUpdatePopNumber.Name = "btnUpdatePopNumber";
            this.btnUpdatePopNumber.Size = new System.Drawing.Size(200, 45);
            this.btnUpdatePopNumber.TabIndex = 2;
            this.btnUpdatePopNumber.Text = "Изменить нас. (+100k)\nUpPop(long)";
            this.btnUpdatePopNumber.UseVisualStyleBackColor = true;
            this.btnUpdatePopNumber.Click += new System.EventHandler(this.btnUpdatePopNumber_Click);
            // 
            // btnUpdatePopPercent
            // 
            this.btnUpdatePopPercent.Location = new System.Drawing.Point(508, 290);
            this.btnUpdatePopPercent.Name = "btnUpdatePopPercent";
            this.btnUpdatePopPercent.Size = new System.Drawing.Size(200, 45);
            this.btnUpdatePopPercent.TabIndex = 3;
            this.btnUpdatePopPercent.Text = "Увеличить на 5%\nUpPop(double)";
            this.btnUpdatePopPercent.UseVisualStyleBackColor = true;
            this.btnUpdatePopPercent.Click += new System.EventHandler(this.btnUpdatePopPercent_Click);
            // 
            // btnAddKingdom
            // 
            this.btnAddKingdom.Location = new System.Drawing.Point(12, 290);
            this.btnAddKingdom.Name = "btnAddKingdom";
            this.btnAddKingdom.Size = new System.Drawing.Size(260, 45);
            this.btnAddKingdom.TabIndex = 4;
            this.btnAddKingdom.Text = "Добавить королевство Испания";
            this.btnAddKingdom.UseVisualStyleBackColor = true;
            this.btnAddKingdom.Click += new System.EventHandler(this.btnAddKingdom_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(724, 355);
            this.Controls.Add(this.btnAddKingdom);
            this.Controls.Add(this.btnUpdatePopPercent);
            this.Controls.Add(this.btnUpdatePopNumber);
            this.Controls.Add(this.richTextBoxDetails);
            this.Controls.Add(this.listBoxObjects);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Лабораторная работа 4";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.ListBox listBoxObjects;
        private System.Windows.Forms.RichTextBox richTextBoxDetails;
        private System.Windows.Forms.Button btnUpdatePopNumber;
        private System.Windows.Forms.Button btnUpdatePopPercent;
        private System.Windows.Forms.Button btnAddKingdom;
    }
}