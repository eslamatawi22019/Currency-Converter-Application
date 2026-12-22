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
        //Constructor  ينفز عند انشاء كائن من الكلاس
        public frmLogin()
        {
            //فهي مسؤولة عن تجهيز عناصر الواجهة التي صممناها، مثل الـ Labels والـ TextBoxes والزر
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            //تخزين اسم المستخدم وكلمة السر 
            string username = txtUsername.Text;
            string password = txtPassword.Text;
            //شرط التحقق 
            if (username == "admin" && password == "1234")
            {
                MessageBox.Show("تم تسجيل الدخول بنجاح");
                //انشاء كائن من الشاشة الرئيسية والشو للاضهار وفتحها وعرضها لليوزر والهايد ل اخفاء شاشة تسجيل الدخول
                frmMain main = new frmMain();
                main.Show();
                this.Hide();
            }
            //اازا كلمة السر او اسم المستخدم خطا بظهر خطا 
            else
            {
                lblMessage.Text = "اسم المستخدم أو كلمة المرور غير صحيحة";
                lblMessage.ForeColor = Color.Red;
            }
        }
        private void lblUsername_Click(object sender, EventArgs e)
        {

        }

    }
}