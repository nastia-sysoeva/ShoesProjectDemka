using ShoesProjectDemka.Data;
using ShoesProjectDemka.Forms;
using ShoesProjectDemka.Models;
using System.Diagnostics;

namespace ShoesProjectDemka
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            panelTitle.BackColor = ColorTranslator.FromHtml("#7FFF00");
            buttonLogin.BackColor = ColorTranslator.FromHtml("#00FA9A");
        }


        // Войти как пользователь
        private void buttonLogin_Click(object sender, EventArgs e)
        {
            var login = textBoxLogin.Text;
            var password = textBoxPassword.Text;

            var db = new Database();
            var user = db.GetUser(login, password);

            if (user.Role == "Гость")
            {
                MessageBox.Show($"Пользователь не найден. Проверьте логин и пароль.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                var form = new ProductsForm(user);
                this.Hide();
                form.ShowDialog();
                this.Close();
            }
        }

        // Войти как гость
        private void linkLabelGuest_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var guest = new ModelUser()
            {
                Role = "Гость",
                Surname = "Гость"
            };

            var form = new ProductsForm(guest);
            this.Hide();
            form.ShowDialog();
            this.Close();
        }
    }
}
