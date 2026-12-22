
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CurrencyConverter
{
    public partial class frmLogin : Form
    {
        // Constructor: يتم تنفيذه عند إنشاء كائن من الكلاس
        public frmLogin()
        {
            InitializeComponent();

            // إخفاء أحرف كلمة المرور أثناء الكتابة
            txtPassword.UseSystemPasswordChar = true;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // تخزين اسم المستخدم وكلمة المرور
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            // التحقق من بيانات تسجيل الدخول
            if (username == "Admin" && password == "123")
            {
                MessageBox.Show("تم تسجيل الدخول بنجاح");

                // فتح الشاشة الرئيسية وإخفاء شاشة تسجيل الدخول
                frmMain main = new frmMain();
                main.Show();
                this.Hide();
            }
            else
            {
                // إظهار رسالة عند إدخال بيانات خاطئة
                lblMessage.Text = "اسم المستخدم أو كلمة المرور غير صحيحة";
                lblMessage.ForeColor = Color.Red;
            }
        }

        private void lblUsername_Click(object sender, EventArgs e)
        {

        }
    }
}
