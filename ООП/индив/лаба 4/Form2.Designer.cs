using System;
using System.Windows.Forms;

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

        #region Код, автоматически созданный конструктором форм Windows

        private void InitializeComponent()
        {
            this.listBoxObjects = new System.Windows.Forms.ListBox();
            this.richTextBoxDetails = new System.Windows.Forms.RichTextBox();
            this.lblListHeader = new System.Windows.Forms.Label();
            this.lblDetailsHeader = new System.Windows.Forms.Label();
            this.btnAddKingdom = new System.Windows.Forms.Button();
            this.btnUpdatePopNumber = new System.Windows.Forms.Button();
            this.btnUpdatePopPercent = new System.Windows.Forms.Button();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // listBoxObjects
            // 
            this.listBoxObjects.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.listBoxObjects.FormattingEnabled = true;
            this.listBoxObjects.ItemHeight = 23;
            this.listBoxObjects.Location = new System.Drawing.Point(16, 45);
            this.listBoxObjects.Name = "listBoxObjects";
            this.listBoxObjects.Size = new System.Drawing.Size(300, 326);
            this.listBoxObjects.TabIndex = 0;
            this.listBoxObjects.SelectedIndexChanged += new System.EventHandler(this.listBoxObjects_SelectedIndexChanged);
            // 
            // richTextBoxDetails
            // 
            this.richTextBoxDetails.BackColor = System.Drawing.Color.White;
            this.richTextBoxDetails.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.richTextBoxDetails.Location = new System.Drawing.Point(335, 45);
            this.richTextBoxDetails.Name = "richTextBoxDetails";
            this.richTextBoxDetails.ReadOnly = true;
            this.richTextBoxDetails.Size = new System.Drawing.Size(420, 260);
            this.richTextBoxDetails.TabIndex = 1;
            this.richTextBoxDetails.Text = "";
            // 
            // lblListHeader
            // 
            this.lblListHeader.AutoSize = true;
            this.lblListHeader.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblListHeader.Location = new System.Drawing.Point(16, 18);
            this.lblListHeader.Name = "lblListHeader";
            this.lblListHeader.Size = new System.Drawing.Size(155, 23);
            this.lblListHeader.TabIndex = 2;
            this.lblListHeader.Text = "Список объектов:";
            // 
            // lblDetailsHeader
            // 
            this.lblDetailsHeader.AutoSize = true;
            this.lblDetailsHeader.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblDetailsHeader.Location = new System.Drawing.Point(335, 18);
            this.lblDetailsHeader.Name = "lblDetailsHeader";
            this.lblDetailsHeader.Size = new System.Drawing.Size(203, 23);
            this.lblDetailsHeader.TabIndex = 3;
            this.lblDetailsHeader.Text = "Информация об объекте:";
            // 
            // btnAddKingdom
            // 
            this.btnAddKingdom.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnAddKingdom.Location = new System.Drawing.Point(16, 385);
            this.btnAddKingdom.Name = "btnAddKingdom";
            this.btnAddKingdom.Size = new System.Drawing.Size(300, 40);
            this.btnAddKingdom.TabIndex = 4;
            this.btnAddKingdom.Text = "+ Добавить Королевство";
            this.btnAddKingdom.UseVisualStyleBackColor = true;
            this.btnAddKingdom.Click += new System.EventHandler(this.btnAddKingdom_Click);
            // 
            // btnUpdatePopNumber
            // 
            this.btnUpdatePopNumber.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnUpdatePopNumber.Location = new System.Drawing.Point(335, 318);
            this.btnUpdatePopNumber.Name = "btnUpdatePopNumber";
            this.btnUpdatePopNumber.Size = new System.Drawing.Size(200, 40);
            this.btnUpdatePopNumber.TabIndex = 5;
            this.btnUpdatePopNumber.Text = "Изменить нас. (+100k)";
            this.btnUpdatePopNumber.UseVisualStyleBackColor = true;
            this.btnUpdatePopNumber.Click += new System.EventHandler(this.btnUpdatePopNumber_Click);
            // 
            // btnUpdatePopPercent
            // 
            this.btnUpdatePopPercent.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnUpdatePopPercent.Location = new System.Drawing.Point(555, 318);
            this.btnUpdatePopPercent.Name = "btnUpdatePopPercent";
            this.btnUpdatePopPercent.Size = new System.Drawing.Size(200, 40);
            this.btnUpdatePopPercent.TabIndex = 6;
            this.btnUpdatePopPercent.Text = "Изменить нас. (+5%)";
            this.btnUpdatePopPercent.UseVisualStyleBackColor = true;
            this.btnUpdatePopPercent.Click += new System.EventHandler(this.btnUpdatePopPercent_Click);
            // 
            // statusStrip
            // 
            this.statusStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusLabel});
            this.statusStrip.Location = new System.Drawing.Point(0, 440);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Size = new System.Drawing.Size(772, 26);
            this.statusStrip.TabIndex = 7;
            // 
            // statusLabel
            // 
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(213, 20);
            this.statusLabel.Text = "Выберите объект из списка";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(772, 466);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.btnUpdatePopPercent);
            this.Controls.Add(this.btnUpdatePopNumber);
            this.Controls.Add(this.btnAddKingdom);
            this.Controls.Add(this.lblDetailsHeader);
            this.Controls.Add(this.lblListHeader);
            this.Controls.Add(this.richTextBoxDetails);
            this.Controls.Add(this.listBoxObjects);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Лабораторная работа 4: Государство -> Страна -> Королевство";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox listBoxObjects;
        private System.Windows.Forms.RichTextBox richTextBoxDetails;
        private System.Windows.Forms.Label lblListHeader;
        private System.Windows.Forms.Label lblDetailsHeader;
        private System.Windows.Forms.Button btnAddKingdom;
        private System.Windows.Forms.Button btnUpdatePopNumber;
        private System.Windows.Forms.Button btnUpdatePopPercent;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel statusLabel;
    }
}