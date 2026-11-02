using System.Drawing;
using System.Windows.Forms;

namespace ArithmeticWordArchiver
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblInput = new System.Windows.Forms.Label();
            this.txtInputText = new System.Windows.Forms.TextBox();
            this.btnArchive = new System.Windows.Forms.Button();
            this.btnUnarchive = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblEncodedVal = new System.Windows.Forms.Label();
            this.txtEncodedValue = new System.Windows.Forms.TextBox();
            this.lblRestored = new System.Windows.Forms.Label();
            this.txtRestoredText = new System.Windows.Forms.TextBox();
            this.dgvFrequencies = new System.Windows.Forms.DataGridView();
            this.colChar = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAscii = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFreq = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTable = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFrequencies)).BeginInit();
            this.SuspendLayout();
            // 
            // lblInput
            // 
            this.lblInput.AutoSize = true;
            this.lblInput.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblInput.Location = new System.Drawing.Point(12, 15);
            this.lblInput.Name = "lblInput";
            this.lblInput.Size = new System.Drawing.Size(182, 15);
            this.lblInput.Text = "Исходный текст для сжатия:";
            // 
            // txtInputText
            // 
            this.txtInputText.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtInputText.Location = new System.Drawing.Point(15, 33);
            this.txtInputText.Multiline = true;
            this.txtInputText.Name = "txtInputText";
            this.txtInputText.Size = new System.Drawing.Size(380, 60);
            this.txtInputText.Text = "АБРАКАДАБРА";
            // 
            // btnArchive
            // 
            this.btnArchive.BackColor = System.Drawing.Color.FromArgb(0, 122, 204);
            this.btnArchive.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnArchive.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnArchive.ForeColor = System.Drawing.Color.White;
            this.btnArchive.Location = new System.Drawing.Point(15, 100);
            this.btnArchive.Name = "btnArchive";
            this.btnArchive.Size = new System.Drawing.Size(180, 35);
            this.btnArchive.Text = "1. Заархивировать в Word";
            this.btnArchive.UseVisualStyleBackColor = false;
            this.btnArchive.Click += new System.EventHandler(this.btnArchive_Click);
            // 
            // btnUnarchive
            // 
            this.btnUnarchive.BackColor = System.Drawing.Color.FromArgb(40, 167, 69);
            this.btnUnarchive.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUnarchive.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnUnarchive.ForeColor = System.Drawing.Color.White;
            this.btnUnarchive.Location = new System.Drawing.Point(215, 100);
            this.btnUnarchive.Name = "btnUnarchive";
            this.btnUnarchive.Size = new System.Drawing.Size(180, 35);
            this.btnUnarchive.Text = "2. Разархивировать из Word";
            this.btnUnarchive.UseVisualStyleBackColor = false;
            this.btnUnarchive.Click += new System.EventHandler(this.btnUnarchive_Click);
            // 
            // lblEncodedVal
            // 
            this.lblEncodedVal.AutoSize = true;
            this.lblEncodedVal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblEncodedVal.Location = new System.Drawing.Point(12, 150);
            this.lblEncodedVal.Name = "lblEncodedVal";
            this.lblEncodedVal.Size = new System.Drawing.Size(158, 15);
            this.lblEncodedVal.Text = "Закодированное число:";
            // 
            // txtEncodedValue
            // 
            this.txtEncodedValue.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtEncodedValue.Location = new System.Drawing.Point(15, 168);
            this.txtEncodedValue.Name = "txtEncodedValue";
            this.txtEncodedValue.ReadOnly = true;
            this.txtEncodedValue.Size = new System.Drawing.Size(380, 23);
            // 
            // lblRestored
            // 
            this.lblRestored.AutoSize = true;
            this.lblRestored.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblRestored.Location = new System.Drawing.Point(12, 200);
            this.lblRestored.Name = "lblRestored";
            this.lblRestored.Size = new System.Drawing.Size(160, 15);
            this.lblRestored.Text = "Восстановленный текст:";
            // 
            // txtRestoredText
            // 
            this.txtRestoredText.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtRestoredText.Location = new System.Drawing.Point(15, 218);
            this.txtRestoredText.Multiline = true;
            this.txtRestoredText.Name = "txtRestoredText";
            this.txtRestoredText.ReadOnly = true;
            this.txtRestoredText.Size = new System.Drawing.Size(380, 60);
            // 
            // lblTable
            // 
            this.lblTable.AutoSize = true;
            this.lblTable.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTable.Location = new System.Drawing.Point(410, 15);
            this.lblTable.Name = "lblTable";
            this.lblTable.Size = new System.Drawing.Size(113, 15);
            this.lblTable.Text = "Таблица частот:";
            // 
            // dgvFrequencies
            // 
            this.dgvFrequencies.AllowUserToAddRows = false;
            this.dgvFrequencies.AllowUserToDeleteRows = false;
            this.dgvFrequencies.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFrequencies.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFrequencies.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colChar,
            this.colAscii,
            this.colFreq});
            this.dgvFrequencies.Location = new System.Drawing.Point(413, 33);
            this.dgvFrequencies.Name = "dgvFrequencies";
            this.dgvFrequencies.ReadOnly = true;
            this.dgvFrequencies.RowHeadersVisible = false;
            this.dgvFrequencies.Size = new System.Drawing.Size(260, 245);
            // 
            // colChar
            // 
            this.colChar.HeaderText = "Символ";
            this.colChar.Name = "colChar";
            // 
            // colAscii
            // 
            this.colAscii.HeaderText = "ASCII";
            this.colAscii.Name = "colAscii";
            // 
            // colFreq
            // 
            this.colFreq.HeaderText = "Частота";
            this.colFreq.Name = "colFreq";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblStatus.ForeColor = System.Drawing.Color.Gray;
            this.lblStatus.Location = new System.Drawing.Point(12, 290);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(83, 15);
            this.lblStatus.Text = "Статус: Готов";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(689, 315);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.dgvFrequencies);
            this.Controls.Add(this.lblTable);
            this.Controls.Add(this.txtRestoredText);
            this.Controls.Add(this.lblRestored);
            this.Controls.Add(this.txtEncodedValue);
            this.Controls.Add(this.lblEncodedVal);
            this.Controls.Add(this.btnUnarchive);
            this.Controls.Add(this.btnArchive);
            this.Controls.Add(this.txtInputText);
            this.Controls.Add(this.lblInput);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Арифметическое кодирование в MS Word (.docx)";
            ((System.ComponentModel.ISupportInitialize)(this.dgvFrequencies)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblInput;
        private System.Windows.Forms.TextBox txtInputText;
        private System.Windows.Forms.Button btnArchive;
        private System.Windows.Forms.Button btnUnarchive;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblEncodedVal;
        private System.Windows.Forms.TextBox txtEncodedValue;
        private System.Windows.Forms.Label lblRestored;
        private System.Windows.Forms.TextBox txtRestoredText;
        private System.Windows.Forms.DataGridView dgvFrequencies;
        private System.Windows.Forms.DataGridViewTextBoxColumn colChar;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAscii;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFreq;
        private System.Windows.Forms.Label lblTable;
    }
}