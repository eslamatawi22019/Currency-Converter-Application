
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
    public partial class frmConverter : Form
    {
        private ExchangeRate exchangeData;
        // تخزين زوج العملات القادم من شاشة المفضلة
        private string selectedFromCurrency;
        private string selectedToCurrency;


        public frmConverter()
        {
            InitializeComponent();

            btnConvert.Click += btnConvert_Click;
        }
        // استقبال زوج العملات من شاشة المفضلة
        public void SetCurrencies(string fromCurrency, string toCurrency)
        {
            selectedFromCurrency = fromCurrency;
            selectedToCurrency = toCurrency;
        }

        // تنفيذ الإعدادات عند فتح شاشة التحويل
        private void frmConverter_Load(object sender, EventArgs e)
        {
            // إنشاء مصفوفة العملات
            string[] currencies =
            {
                "USD", "ILS", "JOD", "EGP", "SAR",
                "AED", "KWD", "QAR", "BHD", "OMR", "TRY"
            };

            // إضافة العملات إلى القائمتين
            cmbFromCurrency.Items.AddRange(currencies);
            cmbToCurrency.Items.AddRange(currencies);

            // تحديد العملات الافتراضية أو العملات القادمة من المفضلة
            cmbFromCurrency.SelectedItem = selectedFromCurrency ?? "USD";
            cmbToCurrency.SelectedItem = selectedToCurrency ?? "ILS";

            // تحميل أحدث أسعار العملات من ملف JSON
            JsonDataService service = new JsonDataService();

            exchangeData = service.LoadRates("2026-12-05.json");

            // عرض تاريخ آخر تحديث
            lblLatestRatesDate.Text =
                "أحدث تاريخ للأسعار: " + exchangeData.Date;

            // تنفيذ التحويل تلقائياً عند استخدام زوج من المفضلة
            if (selectedFromCurrency != null && selectedToCurrency != null)
            {
                btnConvert_Click(sender, e);
            }
        }

        private void lblConverterTitle_Click(object sender, EventArgs e)
        {
        }

        // تنفيذ عملية تحويل العملات
        private void btnConvert_Click(object sender, EventArgs e)
        {
            // قراءة المبلغ من مربع النص
            double amount;

            if (!double.TryParse(txtAmount.Text, out amount) || amount <= 0)
            {
                MessageBox.Show("يرجى إدخال مبلغ صحيح أكبر من صفر");
                return;
            }

            // الحصول على العملتين المختارتين
            string fromCurrency = cmbFromCurrency.SelectedItem.ToString();
            string toCurrency = cmbToCurrency.SelectedItem.ToString();

            // الحصول على أسعار العملات
            double fromRate;
            double toRate;

            if (!exchangeData.Rates.TryGetValue(fromCurrency, out fromRate) ||
                !exchangeData.Rates.TryGetValue(toCurrency, out toRate))
            {
                MessageBox.Show("تعذر العثور على أسعار العملات المختارة");
                return;
            }

            // حساب المبلغ بعد التحويل
            double result = amount * toRate / fromRate;

            // عرض نتيجة التحويل
            txtResult.Text = result.ToString("N4") + " " + toCurrency;

            // حساب وعرض سعر الصرف
            double exchangeRate = toRate / fromRate;

            lblExchangeInfo.Text =
                "سعر الصرف: 1 " + fromCurrency + " = " +
                exchangeRate.ToString("N4") + " " + toCurrency;
        }

        private void btnConverter_Click(object sender, EventArgs e)
        {
            // نحن بالفعل في شاشة تحويل العملات
        }

        private void txtAmount_SelectedIndexChanged(object sender, EventArgs e)
        {
        }

        // تبديل العملات وإعادة التحويل مباشرة
        private void btnSwap_Click(object sender, EventArgs e)
        {
            // حفظ العملة الأولى
            string fromCurrency = cmbFromCurrency.SelectedItem.ToString();

            // تبديل العملتين
            cmbFromCurrency.SelectedItem = cmbToCurrency.SelectedItem;
            cmbToCurrency.SelectedItem = fromCurrency;

            // إعادة تنفيذ عملية التحويل مباشرة
            btnConvert_Click(sender, e);
        }

        // إضافة زوج العملات إلى المفضلة
        private void btnAddFavorite_Click(object sender, EventArgs e)
        {
            // الحصول على العملتين المختارتين
            string fromCurrency = cmbFromCurrency.SelectedItem.ToString();
            string toCurrency = cmbToCurrency.SelectedItem.ToString();

            // التحقق من عدم وجود زوج العملات مسبقاً
            foreach (Tuple<string, string> favorite in FavoritesManager.Favorites)
            {
                if (favorite.Item1 == fromCurrency &&
                    favorite.Item2 == toCurrency)
                {
                    MessageBox.Show("زوج العملات موجود بالفعل في المفضلة");
                    return;
                }
            }

            // إضافة زوج العملات إلى القائمة المشتركة
            FavoritesManager.Favorites.Add(
                new Tuple<string, string>(fromCurrency, toCurrency)
            );

            MessageBox.Show("تمت إضافة زوج العملات إلى المفضلة بنجاح");
        }
    }
}
