namespace ShoesProjectDemka
{
    partial class LoginForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            panelTitle = new Panel();
            linkLabelGuest = new LinkLabel();
            buttonLogin = new Button();
            textBoxPassword = new TextBox();
            label3 = new Label();
            textBoxLogin = new TextBox();
            label2 = new Label();
            label1 = new Label();
            pictureBox1 = new PictureBox();
            panelTitle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panelTitle
            // 
            panelTitle.Controls.Add(linkLabelGuest);
            panelTitle.Controls.Add(buttonLogin);
            panelTitle.Controls.Add(textBoxPassword);
            panelTitle.Controls.Add(label3);
            panelTitle.Controls.Add(textBoxLogin);
            panelTitle.Controls.Add(label2);
            panelTitle.Controls.Add(label1);
            panelTitle.Location = new Point(347, 184);
            panelTitle.Name = "panelTitle";
            panelTitle.Size = new Size(381, 265);
            panelTitle.TabIndex = 0;
            // 
            // linkLabelGuest
            // 
            linkLabelGuest.AutoSize = true;
            linkLabelGuest.LinkColor = Color.Black;
            linkLabelGuest.Location = new Point(55, 222);
            linkLabelGuest.Name = "linkLabelGuest";
            linkLabelGuest.Size = new Size(109, 17);
            linkLabelGuest.TabIndex = 6;
            linkLabelGuest.TabStop = true;
            linkLabelGuest.Text = "Войти как гость";
            linkLabelGuest.LinkClicked += linkLabelGuest_LinkClicked;
            // 
            // buttonLogin
            // 
            buttonLogin.Location = new Point(223, 210);
            buttonLogin.Name = "buttonLogin";
            buttonLogin.Size = new Size(117, 29);
            buttonLogin.TabIndex = 5;
            buttonLogin.Text = "Войти";
            buttonLogin.UseVisualStyleBackColor = true;
            buttonLogin.Click += buttonLogin_Click;
            // 
            // textBoxPassword
            // 
            textBoxPassword.Location = new Point(55, 154);
            textBoxPassword.Name = "textBoxPassword";
            textBoxPassword.Size = new Size(285, 25);
            textBoxPassword.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(55, 134);
            label3.Name = "label3";
            label3.Size = new Size(57, 17);
            label3.TabIndex = 3;
            label3.Text = "Пароль:";
            // 
            // textBoxLogin
            // 
            textBoxLogin.Location = new Point(55, 89);
            textBoxLogin.Name = "textBoxLogin";
            textBoxLogin.Size = new Size(285, 25);
            textBoxLogin.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(55, 69);
            label2.Name = "label2";
            label2.Size = new Size(48, 17);
            label2.TabIndex = 1;
            label2.Text = "Логин:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label1.Location = new Point(132, 0);
            label1.Name = "label1";
            label1.Size = new Size(129, 23);
            label1.TabIndex = 0;
            label1.Text = "Авторизация";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(82, 65);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1062, 673);
            Controls.Add(pictureBox1);
            Controls.Add(panelTitle);
            Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Авторизация";
            panelTitle.ResumeLayout(false);
            panelTitle.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTitle;
        private LinkLabel linkLabelGuest;
        private Button buttonLogin;
        private TextBox textBoxPassword;
        private Label label3;
        private TextBox textBoxLogin;
        private Label label2;
        private Label label1;
        private PictureBox pictureBox1;
    }
}
