namespace ShoesProjectDemka.Forms
{
    partial class ProductUserControl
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

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            panel4 = new Panel();
            labelNewPrice = new Label();
            labelPrice = new Label();
            labelInStock = new Label();
            labelUnit = new Label();
            label5 = new Label();
            labelSupplier = new Label();
            labelProducer = new Label();
            labelDescription = new Label();
            labelFullName = new Label();
            panel3 = new Panel();
            labelDiscount = new Label();
            panel2 = new Panel();
            pictureBox1 = new PictureBox();
            panel1.SuspendLayout();
            panel4.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(panel4);
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(panel2);
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(1074, 270);
            panel1.TabIndex = 0;
            // 
            // panel4
            // 
            panel4.BorderStyle = BorderStyle.FixedSingle;
            panel4.Controls.Add(labelNewPrice);
            panel4.Controls.Add(labelPrice);
            panel4.Controls.Add(labelInStock);
            panel4.Controls.Add(labelUnit);
            panel4.Controls.Add(label5);
            panel4.Controls.Add(labelSupplier);
            panel4.Controls.Add(labelProducer);
            panel4.Controls.Add(labelDescription);
            panel4.Controls.Add(labelFullName);
            panel4.Location = new Point(356, 14);
            panel4.Name = "panel4";
            panel4.Size = new Size(541, 234);
            panel4.TabIndex = 2;
            // 
            // labelNewPrice
            // 
            labelNewPrice.AutoSize = true;
            labelNewPrice.Location = new Point(157, 131);
            labelNewPrice.Name = "labelNewPrice";
            labelNewPrice.Size = new Size(42, 17);
            labelNewPrice.TabIndex = 8;
            labelNewPrice.Text = "label5";
            labelNewPrice.Visible = false;
            // 
            // labelPrice
            // 
            labelPrice.AutoSize = true;
            labelPrice.Location = new Point(79, 131);
            labelPrice.Name = "labelPrice";
            labelPrice.Size = new Size(42, 17);
            labelPrice.TabIndex = 7;
            labelPrice.Text = "label5";
            // 
            // labelInStock
            // 
            labelInStock.AutoSize = true;
            labelInStock.Location = new Point(17, 199);
            labelInStock.Name = "labelInStock";
            labelInStock.Size = new Size(42, 17);
            labelInStock.TabIndex = 6;
            labelInStock.Text = "label7";
            // 
            // labelUnit
            // 
            labelUnit.AutoSize = true;
            labelUnit.Location = new Point(17, 167);
            labelUnit.Name = "labelUnit";
            labelUnit.Size = new Size(42, 17);
            labelUnit.TabIndex = 5;
            labelUnit.Text = "label6";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(17, 131);
            label5.Name = "label5";
            label5.Size = new Size(43, 17);
            label5.TabIndex = 4;
            label5.Text = "Цена:";
            // 
            // labelSupplier
            // 
            labelSupplier.AutoSize = true;
            labelSupplier.Location = new Point(17, 102);
            labelSupplier.Name = "labelSupplier";
            labelSupplier.Size = new Size(42, 17);
            labelSupplier.TabIndex = 3;
            labelSupplier.Text = "label4";
            // 
            // labelProducer
            // 
            labelProducer.AutoSize = true;
            labelProducer.Location = new Point(17, 74);
            labelProducer.Name = "labelProducer";
            labelProducer.Size = new Size(42, 17);
            labelProducer.TabIndex = 2;
            labelProducer.Text = "label3";
            // 
            // labelDescription
            // 
            labelDescription.AutoSize = true;
            labelDescription.Location = new Point(18, 43);
            labelDescription.Name = "labelDescription";
            labelDescription.Size = new Size(42, 17);
            labelDescription.TabIndex = 1;
            labelDescription.Text = "label2";
            // 
            // labelFullName
            // 
            labelFullName.AutoSize = true;
            labelFullName.Font = new Font("Times New Roman", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelFullName.Location = new Point(17, 16);
            labelFullName.Name = "labelFullName";
            labelFullName.Size = new Size(47, 17);
            labelFullName.TabIndex = 0;
            labelFullName.Text = "label1";
            // 
            // panel3
            // 
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Controls.Add(labelDiscount);
            panel3.Location = new Point(903, 14);
            panel3.Name = "panel3";
            panel3.Size = new Size(152, 234);
            panel3.TabIndex = 1;
            // 
            // labelDiscount
            // 
            labelDiscount.AutoSize = true;
            labelDiscount.Location = new Point(54, 111);
            labelDiscount.Name = "labelDiscount";
            labelDiscount.Size = new Size(42, 17);
            labelDiscount.TabIndex = 7;
            labelDiscount.Text = "label8";
            // 
            // panel2
            // 
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(pictureBox1);
            panel2.Location = new Point(15, 14);
            panel2.Name = "panel2";
            panel2.Size = new Size(335, 234);
            panel2.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(16, 16);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(300, 200);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 9;
            pictureBox1.TabStop = false;
            // 
            // ProductUserControl
            // 
            AutoScaleDimensions = new SizeF(8F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Name = "ProductUserControl";
            Size = new Size(1080, 277);
            panel1.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel4;
        private Label labelInStock;
        private Label labelUnit;
        private Label label5;
        private Label labelSupplier;
        private Label labelProducer;
        private Label labelDescription;
        private Label labelFullName;
        private Panel panel3;
        private Label labelDiscount;
        private Panel panel2;
        private Label labelPrice;
        private Label labelNewPrice;
        private PictureBox pictureBox1;
    }
}
