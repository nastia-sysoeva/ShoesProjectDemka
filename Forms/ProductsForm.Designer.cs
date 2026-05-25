namespace ShoesProjectDemka.Forms
{
    partial class ProductsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProductsForm));
            panelTitle = new Panel();
            label1 = new Label();
            labelFullName = new Label();
            linkLabelBack = new LinkLabel();
            panelAdminNManeger = new Panel();
            buttonAddItem = new Button();
            comboBoxFilter = new ComboBox();
            buttonOrders = new Button();
            label4 = new Label();
            comboBoxSort = new ComboBox();
            label3 = new Label();
            textBoxSearch = new TextBox();
            label2 = new Label();
            flowLayoutPanel = new FlowLayoutPanel();
            panelTitle.SuspendLayout();
            panelAdminNManeger.SuspendLayout();
            SuspendLayout();
            // 
            // panelTitle
            // 
            panelTitle.Controls.Add(label1);
            panelTitle.Controls.Add(labelFullName);
            panelTitle.Controls.Add(linkLabelBack);
            panelTitle.Location = new Point(12, 12);
            panelTitle.Name = "panelTitle";
            panelTitle.Size = new Size(1114, 53);
            panelTitle.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label1.Location = new Point(488, 15);
            label1.Name = "label1";
            label1.Size = new Size(155, 23);
            label1.TabIndex = 2;
            label1.Text = "Список товаров";
            // 
            // labelFullName
            // 
            labelFullName.Dock = DockStyle.Right;
            labelFullName.Location = new Point(694, 0);
            labelFullName.Name = "labelFullName";
            labelFullName.Size = new Size(420, 53);
            labelFullName.TabIndex = 1;
            labelFullName.Text = "ФИО";
            labelFullName.TextAlign = ContentAlignment.MiddleRight;
            // 
            // linkLabelBack
            // 
            linkLabelBack.AutoSize = true;
            linkLabelBack.LinkColor = Color.Black;
            linkLabelBack.Location = new Point(20, 20);
            linkLabelBack.Name = "linkLabelBack";
            linkLabelBack.Size = new Size(47, 17);
            linkLabelBack.TabIndex = 0;
            linkLabelBack.TabStop = true;
            linkLabelBack.Text = "Назад";
            linkLabelBack.LinkClicked += linkLabelBack_LinkClicked;
            // 
            // panelAdminNManeger
            // 
            panelAdminNManeger.Controls.Add(buttonAddItem);
            panelAdminNManeger.Controls.Add(comboBoxFilter);
            panelAdminNManeger.Controls.Add(buttonOrders);
            panelAdminNManeger.Controls.Add(label4);
            panelAdminNManeger.Controls.Add(comboBoxSort);
            panelAdminNManeger.Controls.Add(label3);
            panelAdminNManeger.Controls.Add(textBoxSearch);
            panelAdminNManeger.Controls.Add(label2);
            panelAdminNManeger.Location = new Point(12, 71);
            panelAdminNManeger.Name = "panelAdminNManeger";
            panelAdminNManeger.Size = new Size(1114, 53);
            panelAdminNManeger.TabIndex = 1;
            panelAdminNManeger.Visible = false;
            // 
            // buttonAddItem
            // 
            buttonAddItem.Location = new Point(803, 12);
            buttonAddItem.Name = "buttonAddItem";
            buttonAddItem.Size = new Size(179, 29);
            buttonAddItem.TabIndex = 7;
            buttonAddItem.Text = "Добавить товар";
            buttonAddItem.UseVisualStyleBackColor = true;
            buttonAddItem.Visible = false;
            buttonAddItem.Click += buttonAddItem_Click;
            // 
            // comboBoxFilter
            // 
            comboBoxFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxFilter.FormattingEnabled = true;
            comboBoxFilter.Items.AddRange(new object[] { "По возрастанию", "По убыванию" });
            comboBoxFilter.Location = new Point(575, 13);
            comboBoxFilter.Name = "comboBoxFilter";
            comboBoxFilter.Size = new Size(146, 25);
            comboBoxFilter.TabIndex = 5;
            comboBoxFilter.SelectedIndexChanged += comboBoxFilter_SelectedIndexChanged;
            // 
            // buttonOrders
            // 
            buttonOrders.Location = new Point(998, 12);
            buttonOrders.Name = "buttonOrders";
            buttonOrders.Size = new Size(113, 29);
            buttonOrders.TabIndex = 6;
            buttonOrders.Text = "Заказы";
            buttonOrders.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(488, 18);
            label4.Name = "label4";
            label4.Size = new Size(81, 17);
            label4.TabIndex = 4;
            label4.Text = "Фильтрация";
            // 
            // comboBoxSort
            // 
            comboBoxSort.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxSort.FormattingEnabled = true;
            comboBoxSort.Items.AddRange(new object[] { "По возрастанию", "По убыванию" });
            comboBoxSort.Location = new Point(326, 14);
            comboBoxSort.Name = "comboBoxSort";
            comboBoxSort.Size = new Size(146, 25);
            comboBoxSort.TabIndex = 3;
            comboBoxSort.SelectedIndexChanged += comboBoxSort_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(236, 18);
            label3.Name = "label3";
            label3.Size = new Size(84, 17);
            label3.TabIndex = 2;
            label3.Text = "Сортировка:";
            // 
            // textBoxSearch
            // 
            textBoxSearch.Location = new Point(73, 15);
            textBoxSearch.Name = "textBoxSearch";
            textBoxSearch.Size = new Size(146, 25);
            textBoxSearch.TabIndex = 1;
            textBoxSearch.TextChanged += textBoxSearch_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(17, 18);
            label2.Name = "label2";
            label2.Size = new Size(50, 17);
            label2.TabIndex = 0;
            label2.Text = "Поиск:";
            // 
            // flowLayoutPanel
            // 
            flowLayoutPanel.AutoScroll = true;
            flowLayoutPanel.BorderStyle = BorderStyle.FixedSingle;
            flowLayoutPanel.Location = new Point(12, 130);
            flowLayoutPanel.Name = "flowLayoutPanel";
            flowLayoutPanel.Size = new Size(1114, 531);
            flowLayoutPanel.TabIndex = 2;
            // 
            // ProductsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1138, 673);
            Controls.Add(flowLayoutPanel);
            Controls.Add(panelAdminNManeger);
            Controls.Add(panelTitle);
            Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "ProductsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Каталог товаров";
            panelTitle.ResumeLayout(false);
            panelTitle.PerformLayout();
            panelAdminNManeger.ResumeLayout(false);
            panelAdminNManeger.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTitle;
        private Label label1;
        private Label labelFullName;
        private LinkLabel linkLabelBack;
        private Panel panelAdminNManeger;
        private Button buttonOrders;
        private ComboBox comboBoxFilter;
        private Label label4;
        private ComboBox comboBoxSort;
        private Label label3;
        private TextBox textBoxSearch;
        private Label label2;
        private FlowLayoutPanel flowLayoutPanel;
        private Button buttonAddItem;
    }
}