namespace Sys_Pr_Homework_MultiThreading_
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.txtFrom = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtTo = new System.Windows.Forms.TextBox();
            this.btnStartPrimes = new System.Windows.Forms.Button();
            this.lstPrimes = new System.Windows.Forms.ListBox();
            this.lstFibo = new System.Windows.Forms.ListBox();
            this.btnStartFibo = new System.Windows.Forms.Button();
            this.btnStopPrimes = new System.Windows.Forms.Button();
            this.btnPausePrimes = new System.Windows.Forms.Button();
            this.btnStopFibo = new System.Windows.Forms.Button();
            this.btnPauseFibo = new System.Windows.Forms.Button();
            this.btnResumePrimes = new System.Windows.Forms.Button();
            this.btnResumeFibo = new System.Windows.Forms.Button();
            this.btnRestartPrimes = new System.Windows.Forms.Button();
            this.btnRestartFibo = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(76, 35);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(30, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "От: ";
            // 
            // txtFrom
            // 
            this.txtFrom.Location = new System.Drawing.Point(107, 35);
            this.txtFrom.Name = "txtFrom";
            this.txtFrom.Size = new System.Drawing.Size(133, 22);
            this.txtFrom.TabIndex = 1;
            this.txtFrom.TextChanged += new System.EventHandler(this.txtFrom_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(303, 38);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(30, 16);
            this.label2.TabIndex = 2;
            this.label2.Text = "До: ";
            // 
            // txtTo
            // 
            this.txtTo.Location = new System.Drawing.Point(333, 37);
            this.txtTo.Name = "txtTo";
            this.txtTo.Size = new System.Drawing.Size(131, 22);
            this.txtTo.TabIndex = 3;
            this.txtTo.TextChanged += new System.EventHandler(this.txtTo_TextChanged);
            // 
            // btnStartPrimes
            // 
            this.btnStartPrimes.Location = new System.Drawing.Point(159, 281);
            this.btnStartPrimes.Name = "btnStartPrimes";
            this.btnStartPrimes.Size = new System.Drawing.Size(174, 23);
            this.btnStartPrimes.TabIndex = 4;
            this.btnStartPrimes.Text = "Старт простые";
            this.btnStartPrimes.UseVisualStyleBackColor = true;
            this.btnStartPrimes.Click += new System.EventHandler(this.btnStartPrimes_Click);
            // 
            // lstPrimes
            // 
            this.lstPrimes.FormattingEnabled = true;
            this.lstPrimes.ItemHeight = 16;
            this.lstPrimes.Location = new System.Drawing.Point(107, 80);
            this.lstPrimes.Name = "lstPrimes";
            this.lstPrimes.Size = new System.Drawing.Size(266, 180);
            this.lstPrimes.TabIndex = 5;
            this.lstPrimes.SelectedIndexChanged += new System.EventHandler(this.lstPrimes_SelectedIndexChanged);
            // 
            // lstFibo
            // 
            this.lstFibo.FormattingEnabled = true;
            this.lstFibo.ItemHeight = 16;
            this.lstFibo.Location = new System.Drawing.Point(475, 80);
            this.lstFibo.Name = "lstFibo";
            this.lstFibo.Size = new System.Drawing.Size(278, 180);
            this.lstFibo.TabIndex = 6;
            this.lstFibo.SelectedIndexChanged += new System.EventHandler(this.lstFibo_SelectedIndexChanged);
            // 
            // btnStartFibo
            // 
            this.btnStartFibo.Location = new System.Drawing.Point(529, 281);
            this.btnStartFibo.Name = "btnStartFibo";
            this.btnStartFibo.Size = new System.Drawing.Size(192, 23);
            this.btnStartFibo.TabIndex = 7;
            this.btnStartFibo.Text = "Старт числа Фибоначчи";
            this.btnStartFibo.UseVisualStyleBackColor = true;
            this.btnStartFibo.Click += new System.EventHandler(this.btnStartFibo_Click);
            // 
            // btnStopPrimes
            // 
            this.btnStopPrimes.Location = new System.Drawing.Point(159, 310);
            this.btnStopPrimes.Name = "btnStopPrimes";
            this.btnStopPrimes.Size = new System.Drawing.Size(174, 23);
            this.btnStopPrimes.TabIndex = 8;
            this.btnStopPrimes.Text = "Стоп простые";
            this.btnStopPrimes.UseVisualStyleBackColor = true;
            this.btnStopPrimes.Click += new System.EventHandler(this.btnStopPrimes_Click);
            // 
            // btnPausePrimes
            // 
            this.btnPausePrimes.Location = new System.Drawing.Point(159, 348);
            this.btnPausePrimes.Name = "btnPausePrimes";
            this.btnPausePrimes.Size = new System.Drawing.Size(174, 23);
            this.btnPausePrimes.TabIndex = 9;
            this.btnPausePrimes.Text = "Пауза простые";
            this.btnPausePrimes.UseVisualStyleBackColor = true;
            this.btnPausePrimes.Click += new System.EventHandler(this.btnPausePrimes_Click);
            // 
            // btnStopFibo
            // 
            this.btnStopFibo.Location = new System.Drawing.Point(529, 310);
            this.btnStopFibo.Name = "btnStopFibo";
            this.btnStopFibo.Size = new System.Drawing.Size(192, 23);
            this.btnStopFibo.TabIndex = 10;
            this.btnStopFibo.Text = "Стоп Фибоначчи";
            this.btnStopFibo.UseVisualStyleBackColor = true;
            this.btnStopFibo.Click += new System.EventHandler(this.btnStopFibo_Click);
            // 
            // btnPauseFibo
            // 
            this.btnPauseFibo.Location = new System.Drawing.Point(529, 348);
            this.btnPauseFibo.Name = "btnPauseFibo";
            this.btnPauseFibo.Size = new System.Drawing.Size(192, 23);
            this.btnPauseFibo.TabIndex = 11;
            this.btnPauseFibo.Text = "Пауза Фибоначчи";
            this.btnPauseFibo.UseVisualStyleBackColor = true;
            this.btnPauseFibo.Click += new System.EventHandler(this.btnPauseFibo_Click);
            // 
            // btnResumePrimes
            // 
            this.btnResumePrimes.Location = new System.Drawing.Point(159, 377);
            this.btnResumePrimes.Name = "btnResumePrimes";
            this.btnResumePrimes.Size = new System.Drawing.Size(174, 23);
            this.btnResumePrimes.TabIndex = 12;
            this.btnResumePrimes.Text = "Возобновить простые";
            this.btnResumePrimes.UseVisualStyleBackColor = true;
            this.btnResumePrimes.Click += new System.EventHandler(this.btnResumePrimes_Click);
            // 
            // btnResumeFibo
            // 
            this.btnResumeFibo.Location = new System.Drawing.Point(529, 377);
            this.btnResumeFibo.Name = "btnResumeFibo";
            this.btnResumeFibo.Size = new System.Drawing.Size(192, 23);
            this.btnResumeFibo.TabIndex = 13;
            this.btnResumeFibo.Text = "Возобновить Фибоначчи";
            this.btnResumeFibo.UseVisualStyleBackColor = true;
            this.btnResumeFibo.Click += new System.EventHandler(this.btnResumeFibo_Click);
            // 
            // btnRestartPrimes
            // 
            this.btnRestartPrimes.Location = new System.Drawing.Point(159, 407);
            this.btnRestartPrimes.Name = "btnRestartPrimes";
            this.btnRestartPrimes.Size = new System.Drawing.Size(174, 23);
            this.btnRestartPrimes.TabIndex = 14;
            this.btnRestartPrimes.Text = "Рестарт простые";
            this.btnRestartPrimes.UseVisualStyleBackColor = true;
            this.btnRestartPrimes.Click += new System.EventHandler(this.btnRestartPrimes_Click);
            // 
            // btnRestartFibo
            // 
            this.btnRestartFibo.Location = new System.Drawing.Point(529, 407);
            this.btnRestartFibo.Name = "btnRestartFibo";
            this.btnRestartFibo.Size = new System.Drawing.Size(192, 23);
            this.btnRestartFibo.TabIndex = 15;
            this.btnRestartFibo.Text = "Рестарт Фибоначчи";
            this.btnRestartFibo.UseVisualStyleBackColor = true;
            this.btnRestartFibo.Click += new System.EventHandler(this.btnRestartFibo_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnRestartFibo);
            this.Controls.Add(this.btnRestartPrimes);
            this.Controls.Add(this.btnResumeFibo);
            this.Controls.Add(this.btnResumePrimes);
            this.Controls.Add(this.btnPauseFibo);
            this.Controls.Add(this.btnStopFibo);
            this.Controls.Add(this.btnPausePrimes);
            this.Controls.Add(this.btnStopPrimes);
            this.Controls.Add(this.btnStartFibo);
            this.Controls.Add(this.lstFibo);
            this.Controls.Add(this.lstPrimes);
            this.Controls.Add(this.btnStartPrimes);
            this.Controls.Add(this.txtTo);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtFrom);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtFrom;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtTo;
        private System.Windows.Forms.Button btnStartPrimes;
        private System.Windows.Forms.ListBox lstPrimes;
        private System.Windows.Forms.ListBox lstFibo;
        private System.Windows.Forms.Button btnStartFibo;
        private System.Windows.Forms.Button btnStopPrimes;
        private System.Windows.Forms.Button btnPausePrimes;
        private System.Windows.Forms.Button btnStopFibo;
        private System.Windows.Forms.Button btnPauseFibo;
        private System.Windows.Forms.Button btnResumePrimes;
        private System.Windows.Forms.Button btnResumeFibo;
        private System.Windows.Forms.Button btnRestartPrimes;
        private System.Windows.Forms.Button btnRestartFibo;
    }
}

