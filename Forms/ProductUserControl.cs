using ShoesProjectDemka.Forms;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Menu;
using ShoesProjectDemka.Forms;
using ShoesProjectDemka.Models;
using ShoesProjectDemka.Data;

namespace ShoesProjectDemka.Forms
{
    public partial class ProductUserControl : UserControl
    {

        private ModelProduct CurItem;
        private ModelUser CurUser;


        public event EventHandler ItemEdited;

        public ProductUserControl(ModelProduct item, ModelUser user)
        {
            InitializeComponent();

            CurItem = item;
            CurUser = user;

            labelFullName.Text = $"{CurItem.FullName}";
            labelDescription.Text = $"Описание: {CurItem.Description}";
            labelProducer.Text = $"Производитель: {CurItem.Producer}";
            labelSupplier.Text = $"Поставщик: {CurItem.Supplier}";
            labelPrice.Text = $"{CurItem.Price}";
            labelUnit.Text = $"Единица измерения: {CurItem.Unit}";
            labelInStock.Text = $"Количество на складе: {CurItem.InStock}";
            labelDiscount.Text = $"{CurItem.Discount}%";
            pictureBox1.Image = CurItem.GetImage();

            HighDiscount();
            NewPrice();
            ZeroInStock();


            if (CurUser.Role == "Администратор")
            {
                RegisterClick(this);
            }


            

        }


       private void HighDiscount()
        {
            if (CurItem.Discount > 15)
            {
                this.BackColor = ColorTranslator.FromHtml("#2E8B57");
            }

        }

        private void NewPrice()
        {
            if (CurItem.Discount > 0)
            {
                labelPrice.Font = new Font(labelPrice.Font, FontStyle.Strikeout);
                labelPrice.ForeColor = Color.Red;

                labelNewPrice.Visible = true;
                labelNewPrice.Text = $"{CurItem.GetPriceWithDiscount()}";
            }

        }

        private void ZeroInStock()
        {
            if (CurItem.InStock == 0)
            {
                this.BackColor = Color.CadetBlue;
            }

        }

        private void RegisterClick(Control control)
        {

            foreach (Control child in control.Controls)
            {
                child.Click += Control_Click;
                RegisterClick(child);
            }
        }



        private void Control_Click(object? sender, EventArgs e)
        {
            var form = new AddEditProductForm(CurItem);
            form.ShowDialog();
            ItemEdited?.Invoke(this, EventArgs.Empty);
        }
    }
}
