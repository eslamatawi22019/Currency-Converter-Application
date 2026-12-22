
using System;
using System.Windows.Forms;

namespace CurrencyConverter
{
    public partial class frmFavorites : Form
    {
        // الاحتفاظ بمرجع الشاشة الرئيسية
        private frmMain mainForm;

        public frmFavorites()
        {
            InitializeComponent();
        }

        // استقبال الشاشة الرئيسية
        public frmFavorites(frmMain main) : this()
        {
            mainForm = main;
        }

        // إعداد جدول العملات المفضلة
        private void frmFavorites_Load(object sender, EventArgs e)
        {
            dgvFavorites.Columns.Clear();

            dgvFavorites.Columns.Add("colFrom", "من عملة");
            dgvFavorites.Columns.Add("colTo", "إلى عملة");

            // عرض أزواج العملات المفضلة داخل الجدول
            foreach (Tuple<string, string> favorite in FavoritesManager.Favorites)
            {
                dgvFavorites.Rows.Add(favorite.Item1, favorite.Item2);
            }
        }

        // حذف زوج العملات المحدد من المفضلة
        private void btnDeleteFavorite_Click(object sender, EventArgs e)
        {
            if (dgvFavorites.SelectedRows.Count == 0)
            {
                MessageBox.Show("يرجى تحديد زوج العملات المراد حذفه");
                return;
            }

            int rowIndex = dgvFavorites.SelectedRows[0].Index;

            FavoritesManager.Favorites.RemoveAt(rowIndex);

            dgvFavorites.Rows.RemoveAt(rowIndex);

            MessageBox.Show("تم حذف زوج العملات بنجاح");
        }

        // استخدام زوج العملات المحدد
        private void btnUseFavorite_Click(object sender, EventArgs e)
        {
            // التأكد من تحديد صف في الجدول
            if (dgvFavorites.SelectedRows.Count == 0)
            {
                MessageBox.Show("يرجى تحديد زوج العملات أولاً");
                return;
            }

            // الحصول على رقم الصف المحدد
            int rowIndex = dgvFavorites.SelectedRows[0].Index;

            // الحصول على زوج العملات
            string fromCurrency = FavoritesManager.Favorites[rowIndex].Item1;
            string toCurrency = FavoritesManager.Favorites[rowIndex].Item2;

            // فتح شاشة التحويل داخل الشاشة الرئيسية
            mainForm.OpenConverter(fromCurrency, toCurrency);
        }

        private void dgvFavorites_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // التأكد أن الضغط كان على صف وليس على عنوان العمود
            if (e.RowIndex < 0)
                return;

            // الحصول على رقم الصف المحدد
            int rowIndex = e.RowIndex;

            // الحصول على زوج العملات
            string fromCurrency = FavoritesManager.Favorites[rowIndex].Item1;
            string toCurrency = FavoritesManager.Favorites[rowIndex].Item2;

            // فتح شاشة التحويل باستخدام زوج العملات
            mainForm.OpenConverter(fromCurrency, toCurrency);
        }
    }
}
