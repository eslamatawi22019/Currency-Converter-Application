
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace CurrencyConverter
{
    public partial class frmRates : Form
    {
        public frmRates()
        {
            InitializeComponent();
        }

        private void frmRates_Load(object sender, EventArgs e)
        {
            // تحديد أقل وأعلى تاريخ متوفر
            dtpDate.MinDate = new DateTime(2026, 12, 1);
            dtpDate.MaxDate = new DateTime(2026, 12, 5);

            // تحديد التاريخ الافتراضي
            dtpDate.Value = new DateTime(2026, 12, 1);

            // تجهيز أعمدة الجدول
            dgvRates.Columns.Clear();

            dgvRates.Columns.Add("colCode", "الرمز");
            dgvRates.Columns.Add("colCurrency", "العملة");
            dgvRates.Columns.Add("colRate", "لكل دولار");

            // تحميل البيانات تلقائياً عند فتح الصفحة
            LoadRatesData();
        }

        // دالة تحميل أسعار العملات
        private void LoadRatesData()
        {
            try
            {
                // الحصول على التاريخ المختار
                string selectedDate = dtpDate.Value.ToString("yyyy-MM-dd");

                // تحديد اسم ملف JSON
                string fileName = selectedDate + ".json";

                // قراءة بيانات الملف
                JsonDataService service = new JsonDataService();
                ExchangeRate data = service.LoadRates(fileName);

                // مسح البيانات القديمة
                dgvRates.Rows.Clear();

                // إضافة العملات إلى الجدول
                foreach (KeyValuePair<string, double> item in data.Rates)
                {
                    string currencyName = GetCurrencyName(item.Key);

                    dgvRates.Rows.Add(
                        item.Key,
                        currencyName,
                        item.Value
                    );
                }

                // تحديث معلومات الأسعار
                lblRatesInfo.Text = "تاريخ الأسعار: " + data.Date
                                  + " | عدد العملات: " + data.Rates.Count;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "حدث خطأ أثناء تحميل البيانات: " + ex.Message
                );
            }
        }

        // زر استيراد JSON
        private void btnImportJson_Click(object sender, EventArgs e)
        {
            LoadRatesData();
        }

        // دالة تحويل رمز العملة إلى اسم عربي
        private string GetCurrencyName(string code)
        {
            switch (code)
            {
                case "USD": return "دولار أمريكي";
                case "ILS": return "شيكل إسرائيلي";
                case "JOD": return "دينار أردني";
                case "EGP": return "جنيه مصري";
                case "SAR": return "ريال سعودي";
                case "AED": return "درهم إماراتي";
                case "KWD": return "دينار كويتي";
                case "QAR": return "ريال قطري";
                case "BHD": return "دينار بحريني";
                case "OMR": return "ريال عماني";
                case "TRY": return "ليرة تركية";
                default: return "غير معروف";
            }
        }

        private void dgvRates_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void lblRatesTitle_Click(object sender, EventArgs e)
        {

        }
    }
}
