
namespace Saper
{
    partial class StartForm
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
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtWidth = new System.Windows.Forms.TextBox();
            this.txtHeight = new System.Windows.Forms.TextBox();
            this.txtRate = new System.Windows.Forms.TextBox();
            this.btnNew = new System.Windows.Forms.Button();
            this.txtNamea = new System.Windows.Forms.Label();
            this.txtWidtha = new System.Windows.Forms.Label();
            this.txtHeighta = new System.Windows.Forms.Label();
            this.txtRatea = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(41, 56);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(100, 22);
            this.txtName.TabIndex = 0;
            this.txtName.TextChanged += new System.EventHandler(this.txt_TextChanged);
            // 
            // txtWidth
            // 
            this.txtWidth.Location = new System.Drawing.Point(41, 107);
            this.txtWidth.Name = "txtWidth";
            this.txtWidth.Size = new System.Drawing.Size(100, 22);
            this.txtWidth.TabIndex = 1;
            this.txtWidth.TextChanged += new System.EventHandler(this.txt_TextChanged);
            // 
            // txtHeight
            // 
            this.txtHeight.Location = new System.Drawing.Point(41, 159);
            this.txtHeight.Name = "txtHeight";
            this.txtHeight.Size = new System.Drawing.Size(100, 22);
            this.txtHeight.TabIndex = 2;
            this.txtHeight.TextChanged += new System.EventHandler(this.txt_TextChanged);
            // 
            // txtRate
            // 
            this.txtRate.Location = new System.Drawing.Point(41, 213);
            this.txtRate.Name = "txtRate";
            this.txtRate.Size = new System.Drawing.Size(100, 22);
            this.txtRate.TabIndex = 3;
            this.txtRate.TextChanged += new System.EventHandler(this.txt_TextChanged);
            // 
            // btnNew
            // 
            this.btnNew.Location = new System.Drawing.Point(52, 252);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(75, 23);
            this.btnNew.TabIndex = 4;
            this.btnNew.Text = "Начать";
            this.btnNew.UseVisualStyleBackColor = true;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // txtNamea
            // 
            this.txtNamea.AutoSize = true;
            this.txtNamea.Location = new System.Drawing.Point(65, 36);
            this.txtNamea.Name = "txtNamea";
            this.txtNamea.Size = new System.Drawing.Size(35, 17);
            this.txtNamea.TabIndex = 5;
            this.txtNamea.Text = "Имя";
            // 
            // txtWidtha
            // 
            this.txtWidtha.AutoSize = true;
            this.txtWidtha.Location = new System.Drawing.Point(63, 87);
            this.txtWidtha.Name = "txtWidtha";
            this.txtWidtha.Size = new System.Drawing.Size(59, 17);
            this.txtWidtha.TabIndex = 6;
            this.txtWidtha.Text = "Ширина";
            // 
            // txtHeighta
            // 
            this.txtHeighta.AutoSize = true;
            this.txtHeighta.Location = new System.Drawing.Point(65, 139);
            this.txtHeighta.Name = "txtHeighta";
            this.txtHeighta.Size = new System.Drawing.Size(57, 17);
            this.txtHeighta.TabIndex = 7;
            this.txtHeighta.Text = "Высота";
            // 
            // txtRatea
            // 
            this.txtRatea.AutoSize = true;
            this.txtRatea.Location = new System.Drawing.Point(65, 193);
            this.txtRatea.Name = "txtRatea";
            this.txtRatea.Size = new System.Drawing.Size(58, 17);
            this.txtRatea.TabIndex = 8;
            this.txtRatea.Text = "Шанс %";
            // 
            // StartForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(179, 306);
            this.Controls.Add(this.txtRatea);
            this.Controls.Add(this.txtHeighta);
            this.Controls.Add(this.txtWidtha);
            this.Controls.Add(this.txtNamea);
            this.Controls.Add(this.btnNew);
            this.Controls.Add(this.txtRate);
            this.Controls.Add(this.txtHeight);
            this.Controls.Add(this.txtWidth);
            this.Controls.Add(this.txtName);
            this.Name = "StartForm";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtWidth;
        private System.Windows.Forms.TextBox txtHeight;
        private System.Windows.Forms.TextBox txtRate;
        private System.Windows.Forms.Button btnNew;
        private System.Windows.Forms.Label txtNamea;
        private System.Windows.Forms.Label txtWidtha;
        private System.Windows.Forms.Label txtHeighta;
        private System.Windows.Forms.Label txtRatea;
    }
}

