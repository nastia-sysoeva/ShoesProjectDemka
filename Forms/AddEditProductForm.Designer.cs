namespace ShoesProjectDemka.Forms
{
    partial class AddEditProductForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddEditProductForm));
            panel1 = new Panel();
            labelId = new Label();
            pictureBox = new PictureBox();
            panel2 = new Panel();
            textBoxDescription = new TextBox();
            label9 = new Label();
            textBoxUnit = new TextBox();
            label8 = new Label();
            numericUpDownDiscount = new NumericUpDown();
            label7 = new Label();
            numericUpDownInStock = new NumericUpDown();
            label6 = new Label();
            numericUpDownPrice = new NumericUpDown();
            label5 = new Label();
            comboBoxProducer = new ComboBox();
            label4 = new Label();
            comboBoxSupplier = new ComboBox();
            label3 = new Label();
            comboBoxCategory = new ComboBox();
            label2 = new Label();
            textBoxName = new TextBox();
            label1 = new Label();
            panel3 = new Panel();
            buttonDelete = new Button();
            buttonSave = new Button();
            labelTitle = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox).BeginInit();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownDiscount).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownInStock).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownPrice).BeginInit();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(labelId);
            panel1.Controls.Add(pictureBox);
            panel1.Location = new Point(12, 63);
            panel1.Name = "panel1";
            panel1.Size = new Size(485, 230);
            panel1.TabIndex = 0;
            // 
            // labelId
            // 
            labelId.AutoSize = true;
            labelId.Location = new Point(330, 16);
            labelId.Name = "labelId";
            labelId.Size = new Size(24, 17);
            labelId.TabIndex = 2;
            labelId.Text = "ID";
            labelId.Visible = false;
            // 
            // pictureBox
            // 
            pictureBox.Location = new Point(15, 16);
            pictureBox.Name = "pictureBox";
            pictureBox.Size = new Size(300, 200);
            pictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox.TabIndex = 1;
            pictureBox.TabStop = false;
            // 
            // panel2
            // 
            panel2.Controls.Add(textBoxDescription);
            panel2.Controls.Add(label9);
            panel2.Controls.Add(textBoxUnit);
            panel2.Controls.Add(label8);
            panel2.Controls.Add(numericUpDownDiscount);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(numericUpDownInStock);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(numericUpDownPrice);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(comboBoxProducer);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(comboBoxSupplier);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(comboBoxCategory);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(textBoxName);
            panel2.Controls.Add(label1);
            panel2.Location = new Point(12, 299);
            panel2.Name = "panel2";
            panel2.Size = new Size(485, 447);
            panel2.TabIndex = 1;
            // 
            // textBoxDescription
            // 
            textBoxDescription.Location = new Point(15, 91);
            textBoxDescription.Name = "textBoxDescription";
            textBoxDescription.Size = new Size(451, 25);
            textBoxDescription.TabIndex = 17;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(15, 71);
            label9.Name = "label9";
            label9.Size = new Size(71, 17);
            label9.TabIndex = 16;
            label9.Text = "Описание:";
            // 
            // textBoxUnit
            // 
            textBoxUnit.Location = new Point(244, 369);
            textBoxUnit.Name = "textBoxUnit";
            textBoxUnit.Size = new Size(222, 25);
            textBoxUnit.TabIndex = 15;
            textBoxUnit.Text = "шт.";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(244, 349);
            label8.Name = "label8";
            label8.Size = new Size(132, 17);
            label8.TabIndex = 14;
            label8.Text = "Единица измерения:";
            // 
            // numericUpDownDiscount
            // 
            numericUpDownDiscount.Location = new Point(243, 310);
            numericUpDownDiscount.Name = "numericUpDownDiscount";
            numericUpDownDiscount.Size = new Size(223, 25);
            numericUpDownDiscount.TabIndex = 13;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(243, 290);
            label7.Name = "label7";
            label7.Size = new Size(57, 17);
            label7.TabIndex = 12;
            label7.Text = "Скидка:";
            // 
            // numericUpDownInStock
            // 
            numericUpDownInStock.Location = new Point(15, 369);
            numericUpDownInStock.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numericUpDownInStock.Name = "numericUpDownInStock";
            numericUpDownInStock.Size = new Size(223, 25);
            numericUpDownInStock.TabIndex = 11;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(15, 349);
            label6.Name = "label6";
            label6.Size = new Size(149, 17);
            label6.TabIndex = 10;
            label6.Text = "Количество на складе:";
            // 
            // numericUpDownPrice
            // 
            numericUpDownPrice.DecimalPlaces = 2;
            numericUpDownPrice.Location = new Point(15, 310);
            numericUpDownPrice.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numericUpDownPrice.Name = "numericUpDownPrice";
            numericUpDownPrice.Size = new Size(223, 25);
            numericUpDownPrice.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(15, 290);
            label5.Name = "label5";
            label5.Size = new Size(43, 17);
            label5.TabIndex = 8;
            label5.Text = "Цена:";
            // 
            // comboBoxProducer
            // 
            comboBoxProducer.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxProducer.FormattingEnabled = true;
            comboBoxProducer.Location = new Point(15, 250);
            comboBoxProducer.Name = "comboBoxProducer";
            comboBoxProducer.Size = new Size(451, 25);
            comboBoxProducer.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(15, 230);
            label4.Name = "label4";
            label4.Size = new Size(106, 17);
            label4.TabIndex = 6;
            label4.Text = "Производитель:";
            // 
            // comboBoxSupplier
            // 
            comboBoxSupplier.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxSupplier.FormattingEnabled = true;
            comboBoxSupplier.Location = new Point(15, 201);
            comboBoxSupplier.Name = "comboBoxSupplier";
            comboBoxSupplier.Size = new Size(451, 25);
            comboBoxSupplier.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(15, 181);
            label3.Name = "label3";
            label3.Size = new Size(82, 17);
            label3.TabIndex = 4;
            label3.Text = "Поставщик:";
            // 
            // comboBoxCategory
            // 
            comboBoxCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxCategory.FormattingEnabled = true;
            comboBoxCategory.Location = new Point(15, 145);
            comboBoxCategory.Name = "comboBoxCategory";
            comboBoxCategory.Size = new Size(451, 25);
            comboBoxCategory.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(15, 125);
            label2.Name = "label2";
            label2.Size = new Size(76, 17);
            label2.TabIndex = 2;
            label2.Text = "Категория:";
            // 
            // textBoxName
            // 
            textBoxName.Location = new Point(15, 37);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(451, 25);
            textBoxName.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 17);
            label1.Name = "label1";
            label1.Size = new Size(102, 17);
            label1.TabIndex = 0;
            label1.Text = "Наименование:";
            // 
            // panel3
            // 
            panel3.Controls.Add(buttonDelete);
            panel3.Controls.Add(buttonSave);
            panel3.Location = new Point(12, 752);
            panel3.Name = "panel3";
            panel3.Size = new Size(485, 57);
            panel3.TabIndex = 2;
            // 
            // buttonDelete
            // 
            buttonDelete.Location = new Point(19, 13);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(145, 29);
            buttonDelete.TabIndex = 1;
            buttonDelete.Text = "Удалить";
            buttonDelete.UseVisualStyleBackColor = true;
            buttonDelete.Visible = false;
            buttonDelete.Click += buttonDelete_Click;
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(321, 13);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(145, 29);
            buttonSave.TabIndex = 0;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelTitle.Location = new Point(12, 24);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(70, 23);
            labelTitle.TabIndex = 3;
            labelTitle.Text = "label10";
            // 
            // AddEditProductForm
            // 
            AutoScaleDimensions = new SizeF(8F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(505, 821);
            Controls.Add(labelTitle);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "AddEditProductForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AddEditProductForm";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownDiscount).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownInStock).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownPrice).EndInit();
            panel3.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label labelId;
        private PictureBox pictureBox;
        private Panel panel2;
        private Panel panel3;
        private TextBox textBoxUnit;
        private Label label8;
        private NumericUpDown numericUpDownDiscount;
        private Label label7;
        private NumericUpDown numericUpDownInStock;
        private Label label6;
        private NumericUpDown numericUpDownPrice;
        private Label label5;
        private ComboBox comboBoxProducer;
        private Label label4;
        private ComboBox comboBoxSupplier;
        private Label label3;
        private ComboBox comboBoxCategory;
        private Label label2;
        private TextBox textBoxName;
        private Label label1;
        private Button buttonDelete;
        private Button buttonSave;
        private TextBox textBoxDescription;
        private Label label9;
        private Label labelTitle;
    }
}