using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ShoesProjectDemka.Forms;
using ShoesProjectDemka.Models;
using ShoesProjectDemka.Data;

namespace ShoesProjectDemka.Forms
{
    public partial class ProductsForm : Form
    {

        private string CurSearch = "";
        private int CurFilterId = 0;
        private string CurSort = "ASC";

        private ModelUser CurUser;


        public ProductsForm(ModelUser user)
        {
            InitializeComponent();

            CurUser = user;
            labelFullName.Text = CurUser.FullName;

            if (CurUser.Role == "Менеджер" || CurUser.Role == "Администратор")
            {
                panelAdminNManeger.Visible = true;
            }

            if (CurUser.Role == "Администратор")
            {
                buttonAddItem.Visible = true;
            }


           
            LoadItems();
            LoadCB();

            panelTitle.BackColor = ColorTranslator.FromHtml("#7FFF00");
            buttonAddItem.BackColor = ColorTranslator.FromHtml("#00FA9A");
            buttonOrders.BackColor = ColorTranslator.FromHtml("#00FA9A");
        }

        private void LoadItems()
        {
            flowLayoutPanel.Controls.Clear();

            var db = new Database();
            var items = db.GetProducts(CurSearch, CurSort, CurFilterId);

            foreach (var item in items)
            {
                var control = new ProductUserControl(item, CurUser);
                flowLayoutPanel.Controls.Add(control);


                if (CurUser.Role == "Администратор")
                {
                    buttonAddItem.Visible = true; control.ItemEdited += Control_ItemEdited;
                }

            }

        }

        private void Control_ItemEdited(object? sender, EventArgs e)
        {
            LoadItems();
        }


        // Загрузка комбо-бокса
        private void LoadCB()
        {
            var db = new Database();
            var items = db.GetReferences("suppliers");
            items.Add(new ModelReference { Id = 0, Name = "Все поставщики" });

            comboBoxFilter.DataSource = items;
            comboBoxFilter.ValueMember = "Id";
            comboBoxFilter.DisplayMember = "Name";

            comboBoxFilter.Text = "Все поставщики";

            comboBoxSort.Text = "По возрастанию";

        }

        private void textBoxSearch_TextChanged(object sender, EventArgs e)
        {
            CurSearch = textBoxSearch.Text;
            LoadItems();
        }

        private void comboBoxSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxSort.Text == "По возрастанию")
            {
                CurSort = "ASC";
            }
            else
            {
                CurSort = "DESC";
            }
            LoadItems();
        }

        private void comboBoxFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            CurFilterId = (int)comboBoxFilter.SelectedValue;
            LoadItems();
        }

        private void linkLabelBack_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var form = new LoginForm();
            this.Hide();
            form.ShowDialog();
            this.Close();
        }

        private void buttonAddItem_Click(object sender, EventArgs e)
        {
            var form = new AddEditProductForm();
            form.ShowDialog();
            LoadItems();
        }


    }

}
