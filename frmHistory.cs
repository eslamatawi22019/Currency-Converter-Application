
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace CurrencyConverter
{
    public partial class frmHistory : Form
    {
        private JsonDataService service = new JsonDataService();

        private List<double> historyRates = new List<double>();

        private List<string> historyDates = new List<string>();

        public frmHistory()
        {
            InitializeComponent();
        }

        private void frmHistory_Load(object sender, EventArgs e)
        {
            // تحديد الفترة المتوفرة في ملفات JSON
            dtpStartDate.MinDate = new DateTime(2026, 12, 1);
            dtpStartDate.MaxDate = new DateTime(2026, 12, 5);
            dtpStartDate.Value = new DateTime(2026, 12, 1);

            dtpEndDate.MinDate = new DateTime(2026, 12, 1);
            dtpEndDate.MaxDate = new DateTime(2026, 12, 5);
            dtpEndDate.Value = new DateTime(2026, 12, 5);

            // إضافة العملات إلى القائمة المنسدلة
            cmbHistoryCurrency.Items.Clear();

            cmbHistoryCurrency.Items.Add("ILS");
            cmbHistoryCurrency.Items.Add("JOD");
            cmbHistoryCurrency.Items.Add("EGP");
            cmbHistoryCurrency.Items.Add("SAR");
            cmbHistoryCurrency.Items.Add("AED");
            cmbHistoryCurrency.Items.Add("KWD");
            cmbHistoryCurrency.Items.Add("QAR");
            cmbHistoryCurrency.Items.Add("BHD");
            cmbHistoryCurrency.Items.Add("OMR");
            cmbHistoryCurrency.Items.Add("TRY");

            // اختيار أول عملة تلقائياً
            cmbHistoryCurrency.SelectedIndex = 0;

            // إعداد الرسم البياني
            chartHistory.Series.Clear();
            chartHistory.ChartAreas.Clear();
            chartHistory.Legends.Clear();

            ChartArea area = new ChartArea("MainArea");

            area.AxisX.Title = "التاريخ";
            area.AxisY.Title = "سعر العملة مقابل الدولار";
            area.AxisX.Interval = 1;

            chartHistory.ChartAreas.Add(area);

            Series series = new Series("سعر العملة");

            series.ChartType = SeriesChartType.Line;
            series.BorderWidth = 3;
            series.MarkerStyle = MarkerStyle.Circle;
            series.MarkerSize = 8;

            chartHistory.Series.Add(series);
        }

        private void btnShowChart_Click(object sender, EventArgs e)
        {
            // التأكد من اختيار العملة
            if (cmbHistoryCurrency.SelectedIndex == -1)
            {
                MessageBox.Show("يرجى اختيار العملة أولاً");
                return;
            }

            // التأكد من صحة الفترة الزمنية
            if (dtpStartDate.Value.Date > dtpEndDate.Value.Date)
            {
                MessageBox.Show("تاريخ البداية يجب أن يكون قبل تاريخ النهاية");
                return;
            }

            // الحصول على العملة المختارة
            string currency = cmbHistoryCurrency.SelectedItem.ToString();

            // تحديد تاريخ البداية والنهاية
            DateTime startDate = dtpStartDate.Value.Date;
            DateTime endDate = dtpEndDate.Value.Date;

            // مسح البيانات القديمة
            historyRates.Clear();
            historyDates.Clear();

            // مسح الرسم السابق
            chartHistory.Series["سعر العملة"].Points.Clear();

            // المرور على كل يوم في الفترة المحددة
            for (DateTime date = startDate; date <= endDate; date = date.AddDays(1))
            {
                try
                {
                    // تكوين اسم ملف JSON حسب التاريخ
                    string fileName = date.ToString("yyyy-MM-dd") + ".json";

                    // قراءة بيانات اليوم
                    ExchangeRate data = service.LoadRates(fileName);

                    // استخراج سعر العملة المختارة
                    if (data.Rates.TryGetValue(currency, out double rate))
                    {
                        // تخزين السعر والتاريخ
                        historyRates.Add(rate);
                        historyDates.Add(date.ToString("dd-MM-yyyy"));

                        // إضافة النقطة إلى الرسم البياني
                        chartHistory.Series["سعر العملة"].Points.AddXY(
                            date.ToString("dd-MM"),
                            rate
                        );
                    }
                }
                catch (FileNotFoundException)
                {
                    MessageBox.Show(
                        "ملف البيانات غير موجود للتاريخ: " +
                        date.ToString("dd-MM-yyyy")
                    );
                    return;
                }
                // التأكد من وجود بيانات
                if (historyRates.Count == 0)
                {
                    MessageBox.Show("لا توجد بيانات للفترة المحددة");
                    lblAnalysisStats.Text = "لا توجد بيانات لعرض الإحصائيات";
                    return;
                }

                // حساب عدد الأيام
                int daysCount = historyRates.Count;

                // حساب أقل سعر
                double minRate = historyRates.Min();

                // حساب أعلى سعر
                double maxRate = historyRates.Max();

                // حساب متوسط السعر
                double averageRate = historyRates.Average();

                // عرض النتائج
                lblAnalysisStats.Text =
                    "عدد الأيام: " + daysCount +
                    " | أدنى سعر: " + minRate.ToString("0.0000") +
                    " | أعلى سعر: " + maxRate.ToString("0.0000") +
                    " | المتوسط: " + averageRate.ToString("0.0000");
            }
        }

        private void lblAnalysisStats_Click(object sender, EventArgs e)
        {

        }
    }
}
