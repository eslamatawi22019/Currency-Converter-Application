
using System;
using System.Drawing;
using System.Windows.Forms;

namespace CurrencyConverter
{
    public partial class frmMain : Form
    {
        // تحديد حالة القائمة الجانبية
        private bool isSidebarCollapsed = false;

        // حفظ النصوص الأصلية للأزرار
        private string homeText;
        private string ratesText;
        private string converterText;
        private string favoritesText;
        private string historyText;
        private string logoutText;
        private string menuTitleText;

        // الأيقونات التي تظهر عند تصغير القائمة
        private string[] buttonIcons =
        {
            "⌂",
            "≡",
            "⇄",
            "★",
            "↗",
            "↪"
        };

        // حفظ المقاسات والمواقع الأصلية
        private int originalSidebarWidth;

        private Size[] originalButtonSizes;
        private Point[] originalButtonLocations;
        private ContentAlignment[] originalButtonAlignments;
        private AnchorStyles[] originalButtonAnchors;

        private Size originalMenuTitleSize;
        private Point originalMenuTitleLocation;
        private ContentAlignment originalMenuTitleAlignment;
        private AnchorStyles originalMenuTitleAnchor;

        // حفظ عناصر الصفحة الرئيسية
        private Control[] homeControls;

        // تخزين الصفحة المفتوحة حالياً
        private Form currentPage;

        public frmMain()
        {
            InitializeComponent();

            // حفظ النصوص الأصلية
            homeText = btnHome.Text;
            ratesText = btnRates.Text;
            converterText = btnConverter.Text;
            favoritesText = btnFavorites.Text;
            historyText = btnHistory.Text;
            logoutText = btnLogout.Text;
            menuTitleText = lblMenuTitle.Text;

            // حفظ عرض القائمة الأصلي
            originalSidebarWidth = pnlSidebar.Width;

            // تجميع أزرار القائمة
            Button[] buttons =
            {
                btnHome,
                btnRates,
                btnConverter,
                btnFavorites,
                btnHistory,
                btnLogout
            };

            // حفظ خصائص الأزرار الأصلية
            originalButtonSizes = new Size[buttons.Length];
            originalButtonLocations = new Point[buttons.Length];
            originalButtonAlignments = new ContentAlignment[buttons.Length];
            originalButtonAnchors = new AnchorStyles[buttons.Length];

            for (int i = 0; i < buttons.Length; i++)
            {
                originalButtonSizes[i] = buttons[i].Size;
                originalButtonLocations[i] = buttons[i].Location;
                originalButtonAlignments[i] = buttons[i].TextAlign;
                originalButtonAnchors[i] = buttons[i].Anchor;
            }

            // حفظ خصائص عنوان القائمة
            originalMenuTitleSize = lblMenuTitle.Size;
            originalMenuTitleLocation = lblMenuTitle.Location;
            originalMenuTitleAlignment = lblMenuTitle.TextAlign;
            originalMenuTitleAnchor = lblMenuTitle.Anchor;

            // حفظ عناصر الصفحة الرئيسية
            homeControls = new Control[pnlContent.Controls.Count];
            pnlContent.Controls.CopyTo(homeControls, 0);
        }

        // طي القائمة الجانبية أو فتحها
        private void lblMenuTitle_Click(object sender, EventArgs e)
        {
            Button[] buttons =
            {
                btnHome,
                btnRates,
                btnConverter,
                btnFavorites,
                btnHistory,
                btnLogout
            };

            if (!isSidebarCollapsed)
            {
                // تصغير القائمة
                pnlSidebar.Width = 70;

                // إظهار الأيقونات فقط
                for (int i = 0; i < buttons.Length; i++)
                {
                    buttons[i].Anchor = AnchorStyles.Top | AnchorStyles.Left;
                    buttons[i].AutoSize = false;

                    buttons[i].Text = buttonIcons[i];
                    buttons[i].Size = new Size(54, originalButtonSizes[i].Height);

                    buttons[i].Location = new Point(
                        8,
                        originalButtonLocations[i].Y
                    );

                    buttons[i].TextAlign = ContentAlignment.MiddleCenter;
                }

                // تصغير عنوان القائمة
                lblMenuTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                lblMenuTitle.Text = "☰";
                lblMenuTitle.Size = new Size(54, originalMenuTitleSize.Height);

                lblMenuTitle.Location = new Point(
                    8,
                    originalMenuTitleLocation.Y
                );

                lblMenuTitle.TextAlign = ContentAlignment.MiddleCenter;

                isSidebarCollapsed = true;
            }
            else
            {
                // إعادة عرض القائمة إلى حجمها الأصلي
                pnlSidebar.Width = originalSidebarWidth;

                // استرجاع خصائص الأزرار الأصلية
                for (int i = 0; i < buttons.Length; i++)
                {
                    buttons[i].Anchor = originalButtonAnchors[i];
                    buttons[i].Size = originalButtonSizes[i];
                    buttons[i].Location = originalButtonLocations[i];
                    buttons[i].TextAlign = originalButtonAlignments[i];
                }

                // استرجاع النصوص الأصلية
                btnHome.Text = homeText;
                btnRates.Text = ratesText;
                btnConverter.Text = converterText;
                btnFavorites.Text = favoritesText;
                btnHistory.Text = historyText;
                btnLogout.Text = logoutText;

                // استرجاع عنوان القائمة
                lblMenuTitle.Text = menuTitleText;
                lblMenuTitle.Size = originalMenuTitleSize;
                lblMenuTitle.Location = originalMenuTitleLocation;
                lblMenuTitle.TextAlign = originalMenuTitleAlignment;
                lblMenuTitle.Anchor = originalMenuTitleAnchor;

                isSidebarCollapsed = false;
            }
        }

        // عرض صفحة داخل pnlContent
        private void ShowPage(Form page)
        {
            if (currentPage != null)
            {
                pnlContent.Controls.Remove(currentPage);
                currentPage.Close();
                currentPage.Dispose();
                currentPage = null;
            }

            // إخفاء القائمة الجانبية الموجودة داخل الصفحة الفرعية
            Control[] sidebars = page.Controls.Find("pnlSidebar", true);

            if (sidebars.Length > 0)
            {
                sidebars[0].Visible = false;
            }

            page.TopLevel = false;
            page.FormBorderStyle = FormBorderStyle.None;
            page.Dock = DockStyle.Fill;

            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(page);

            currentPage = page;

            page.Show();
            page.BringToFront();
        }

        // زر تسجيل الخروج
        private void btnLogout_Click(object sender, EventArgs e)
        {
            frmLogin login = new frmLogin();
            login.Show();

            this.Hide();
        }

        // زر أسعار العملات
        private void btnRates_Click(object sender, EventArgs e)
        {
            frmRates rates = new frmRates();
            ShowPage(rates);
        }

        // زر تحويل العملات
        private void btnConverter_Click(object sender, EventArgs e)
        {
            frmConverter converter = new frmConverter();
            ShowPage(converter);
        }

        // زر الرئيسية
        private void btnHome_Click(object sender, EventArgs e)
        {
            if (currentPage != null)
            {
                pnlContent.Controls.Remove(currentPage);
                currentPage.Close();
                currentPage.Dispose();
                currentPage = null;
            }

            pnlContent.Controls.Clear();

            foreach (Control control in homeControls)
            {
                pnlContent.Controls.Add(control);
            }
        }

        // زر المفضلة
        private void btnFavorites_Click(object sender, EventArgs e)
        {
            frmFavorites favorites = new frmFavorites(this);
            ShowPage(favorites);
        }

        // فتح شاشة التحويل مع زوج العملات القادم من المفضلة
        public void OpenConverter(string fromCurrency, string toCurrency)
        {
            frmConverter converter = new frmConverter();

            converter.SetCurrencies(fromCurrency, toCurrency);

            ShowPage(converter);
        }

        // زر التحليل التاريخي
        private void btnHistory_Click(object sender, EventArgs e)
        {
            frmHistory history = new frmHistory();
            ShowPage(history);
        }

        private void pnlSidebar_Paint(object sender, PaintEventArgs e)
        {
        }
    }
}
