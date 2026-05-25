using ShoesProjectDemka.Data;
using ShoesProjectDemka.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ShoesProjectDemka.Forms
{
    public partial class AddEditProductForm : Form
    {

        private bool IsAdd;
        private ModelProduct EditingItem;


        // Конструткор добавления
        public AddEditProductForm()
        {
            InitializeComponent();

            IsAdd = true;
            this.Text = "Добавление товара";
            labelTitle.Text = "Добавление товара";


            LoadDefaultImage();

            LoadCB();


        }

        private void LoadDefaultImage()
        {
            var path = Path.Combine(Application.StartupPath, "Pictures", "picture.png");
            using var ms = new MemoryStream(File.ReadAllBytes(path));
            var image = Image.FromStream(ms);
            pictureBox.Image = image;
        }


        // Конструткор редактирования
        public AddEditProductForm(ModelProduct item)
        {
            InitializeComponent();

            IsAdd = false;
            this.Text = "Редактирование товара";
            labelTitle.Text = "Редактирование товара";

            EditingItem = item;
            labelId.Visible = true;
            
            labelId.Text = $"ID: {EditingItem.Id}";
            buttonDelete.Visible = true;

            LoadCB();

            textBoxName.Text = item.Name;
            textBoxDescription.Text = item.Description;
            textBoxUnit.Text = item.Unit;
            comboBoxCategory.Text = item.Category;
            comboBoxSupplier.Text = item.Supplier;
            comboBoxProducer.Text = item.Producer;
            numericUpDownPrice.Value = item.Price;
            numericUpDownDiscount.Value = item.Discount;
            numericUpDownInStock.Value = item.InStock;
            pictureBox.Image = item.GetImage();
        }



        // Загрузка комбо-бокса
        private void LoadCB()
        {
            var db = new Database();
            var suppliers = db.GetReferences("suppliers");

            comboBoxSupplier.DataSource = suppliers;
            comboBoxSupplier.ValueMember = "Id";
            comboBoxSupplier.DisplayMember = "Name";

            var producers = db.GetReferences("producers");

            comboBoxProducer.DataSource = producers;
            comboBoxProducer.ValueMember = "Id";
            comboBoxProducer.DisplayMember = "Name";


            var categories = db.GetReferences("categories");

            comboBoxCategory.DataSource = categories;
            comboBoxCategory.ValueMember = "Id";
            comboBoxCategory.DisplayMember = "Name";

        }

        private void buttonSave_Click(object sender, EventArgs e)
        {

            if (String.IsNullOrWhiteSpace(textBoxName.Text) || String.IsNullOrWhiteSpace(textBoxDescription.Text) || String.IsNullOrWhiteSpace(textBoxUnit.Text))
            {
                MessageBox.Show($"Заполните все поля!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (IsAdd)
            {
                AddNewItem();
            }
            else
            {
                EditItem();
            }
        }


        private void AddNewItem()
        {
            var newItem = new ModelProduct
            {
                Name = textBoxName.Text,
                CategoryId = (int)comboBoxCategory.SelectedValue,
                ProducerId = (int)comboBoxProducer.SelectedValue,
                SupplierId = (int)comboBoxSupplier.SelectedValue,
                Description = textBoxDescription.Text,
                Price = numericUpDownPrice.Value,
                Unit = textBoxDescription.Text,
                InStock = (int)numericUpDownInStock.Value,
                Discount = (int)numericUpDownInStock.Value,
                PhotoName = "picture.png"
            };

            var db = new Database();
            var result = db.AddProduct(newItem);

            if (result != -1)
            {
                MessageBox.Show($"Успешное добавление!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
        }


        private void EditItem()
        {
            var newItem = new ModelProduct
            {
                Id = EditingItem.Id,
                Name = textBoxName.Text,
                CategoryId = (int)comboBoxCategory.SelectedValue,
                ProducerId = (int)comboBoxProducer.SelectedValue,
                SupplierId = (int)comboBoxSupplier.SelectedValue,
                Description = textBoxDescription.Text,
                Price = numericUpDownPrice.Value,
                Unit = textBoxDescription.Text,
                InStock = (int)numericUpDownInStock.Value,
                Discount = (int)numericUpDownInStock.Value,
                PhotoName = "picture.png"
            };

            var db = new Database();
            var result = db.EditProduct(newItem);

            if (result != -1)
            {
                MessageBox.Show($"Успешное редактирование!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            DialogResult desicion = MessageBox.Show($"Вы точно хотите произвести удаление?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (desicion == DialogResult.Yes)
            {
                var db = new Database();
                var result = db.DeleteProduct(EditingItem);

                if (result != -1)
                {
                    MessageBox.Show($"Успешное удаление!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
            }
        }
    }
}
