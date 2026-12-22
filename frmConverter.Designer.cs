namespace CurrencyConverter
{
    partial class frmConverter
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblMenuTitle = new System.Windows.Forms.Button();
            this.btnHome = new System.Windows.Forms.Button();
            this.btnHistory = new System.Windows.Forms.Button();
            this.btnRates = new System.Windows.Forms.Button();
            this.btnFavorites = new System.Windows.Forms.Button();
            this.btnConverter = new System.Windows.Forms.Button();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.lblConverterTitle = new System.Windows.Forms.Label();
            this.lblLatestRatesDate = new System.Windows.Forms.Label();
            this.lblFromCurrency = new System.Windows.Forms.Label();
            this.cmbFromCurrency = new System.Windows.Forms.ComboBox();
            this.lblAmount = new System.Windows.Forms.Label();
            this.btnSwap = new System.Windows.Forms.Button();
            this.lblToCurrency = new System.Windows.Forms.Label();
            this.cmbToCurrency = new System.Windows.Forms.ComboBox();
            this.lblResult = new System.Windows.Forms.Label();
            this.txtResult = new System.Windows.Forms.TextBox();
            this.btnConvert = new System.Windows.Forms.Button();
            this.btnAddFavorite = new System.Windows.Forms.Button();
            this.lblExchangeInfo = new System.Windows.Forms.Label();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.pnlSidebar.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnLogout
            // 
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(8, 364);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(190, 50);
            this.btnLogout.TabIndex = 10;
            this.btnLogout.Text = "↪  تسجيل الخروج";
            this.btnLogout.UseVisualStyleBackColor = true;
            // 
            // lblMenuTitle
            // 
            this.lblMenuTitle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblMenuTitle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblMenuTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblMenuTitle.ForeColor = System.Drawing.Color.White;
            this.lblMenuTitle.Location = new System.Drawing.Point(8, 24);
            this.lblMenuTitle.Name = "lblMenuTitle";
            this.lblMenuTitle.Size = new System.Drawing.Size(190, 50);
            this.lblMenuTitle.TabIndex = 9;
            this.lblMenuTitle.Text = "☰  القائمة";
            this.lblMenuTitle.UseVisualStyleBackColor = true;
            // 
            // btnHome
            // 
            this.btnHome.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHome.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHome.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHome.ForeColor = System.Drawing.Color.White;
            this.btnHome.Location = new System.Drawing.Point(8, 80);
            this.btnHome.Name = "btnHome";
            this.btnHome.Size = new System.Drawing.Size(190, 54);
            this.btnHome.TabIndex = 8;
            this.btnHome.Text = "⌂  الرئيسية";
            this.btnHome.UseVisualStyleBackColor = true;
            // 
            // btnHistory
            // 
            this.btnHistory.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHistory.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHistory.ForeColor = System.Drawing.Color.White;
            this.btnHistory.Location = new System.Drawing.Point(8, 308);
            this.btnHistory.Name = "btnHistory";
            this.btnHistory.Size = new System.Drawing.Size(190, 50);
            this.btnHistory.TabIndex = 4;
            this.btnHistory.Text = "↗  التحليل التاريخي";
            this.btnHistory.UseVisualStyleBackColor = true;
            // 
            // btnRates
            // 
            this.btnRates.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRates.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRates.ForeColor = System.Drawing.Color.White;
            this.btnRates.Location = new System.Drawing.Point(8, 140);
            this.btnRates.Name = "btnRates";
            this.btnRates.Size = new System.Drawing.Size(190, 50);
            this.btnRates.TabIndex = 1;
            this.btnRates.Text = "≡  أسعار العملات";
            this.btnRates.UseVisualStyleBackColor = true;
            // 
            // btnFavorites
            // 
            this.btnFavorites.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFavorites.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFavorites.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnFavorites.ForeColor = System.Drawing.Color.White;
            this.btnFavorites.Location = new System.Drawing.Point(8, 252);
            this.btnFavorites.Name = "btnFavorites";
            this.btnFavorites.Size = new System.Drawing.Size(190, 50);
            this.btnFavorites.TabIndex = 3;
            this.btnFavorites.Text = "★  المفضلة";
            this.btnFavorites.UseVisualStyleBackColor = true;
            // 
            // btnConverter
            // 
            this.btnConverter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConverter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConverter.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConverter.ForeColor = System.Drawing.Color.White;
            this.btnConverter.Location = new System.Drawing.Point(8, 196);
            this.btnConverter.Name = "btnConverter";
            this.btnConverter.Size = new System.Drawing.Size(190, 50);
            this.btnConverter.TabIndex = 2;
            this.btnConverter.Text = "⇄  تحويل العملات";
            this.btnConverter.UseVisualStyleBackColor = true;
            this.btnConverter.Click += new System.EventHandler(this.btnConverter_Click);
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(66)))), ((int)(((byte)(100)))));
            this.pnlSidebar.Controls.Add(this.btnLogout);
            this.pnlSidebar.Controls.Add(this.lblMenuTitle);
            this.pnlSidebar.Controls.Add(this.btnHome);
            this.pnlSidebar.Controls.Add(this.btnHistory);
            this.pnlSidebar.Controls.Add(this.btnRates);
            this.pnlSidebar.Controls.Add(this.btnFavorites);
            this.pnlSidebar.Controls.Add(this.btnConverter);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlSidebar.Location = new System.Drawing.Point(876, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.pnlSidebar.Size = new System.Drawing.Size(210, 726);
            this.pnlSidebar.TabIndex = 8;
            // 
            // lblConverterTitle
            // 
            this.lblConverterTitle.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblConverterTitle.AutoSize = true;
            this.lblConverterTitle.Font = new System.Drawing.Font("Segoe UI", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConverterTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(66)))), ((int)(((byte)(100)))));
            this.lblConverterTitle.Location = new System.Drawing.Point(293, 34);
            this.lblConverterTitle.Name = "lblConverterTitle";
            this.lblConverterTitle.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblConverterTitle.Size = new System.Drawing.Size(245, 50);
            this.lblConverterTitle.TabIndex = 9;
            this.lblConverterTitle.Text = "تحويل العملات";
            this.lblConverterTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblConverterTitle.Click += new System.EventHandler(this.lblConverterTitle_Click);
            // 
            // lblLatestRatesDate
            // 
            this.lblLatestRatesDate.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblLatestRatesDate.AutoSize = true;
            this.lblLatestRatesDate.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLatestRatesDate.Location = new System.Drawing.Point(359, 107);
            this.lblLatestRatesDate.Name = "lblLatestRatesDate";
            this.lblLatestRatesDate.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblLatestRatesDate.Size = new System.Drawing.Size(294, 28);
            this.lblLatestRatesDate.TabIndex = 10;
            this.lblLatestRatesDate.Text = "أحدث تاريخ للأسعار: 2026-12-05";
            // 
            // lblFromCurrency
            // 
            this.lblFromCurrency.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblFromCurrency.AutoSize = true;
            this.lblFromCurrency.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFromCurrency.ForeColor = System.Drawing.Color.Black;
            this.lblFromCurrency.Location = new System.Drawing.Point(569, 165);
            this.lblFromCurrency.Name = "lblFromCurrency";
            this.lblFromCurrency.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblFromCurrency.Size = new System.Drawing.Size(84, 28);
            this.lblFromCurrency.TabIndex = 11;
            this.lblFromCurrency.Text = "من عملة";
            // 
            // cmbFromCurrency
            // 
            this.cmbFromCurrency.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.cmbFromCurrency.BackColor = System.Drawing.Color.White;
            this.cmbFromCurrency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFromCurrency.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbFromCurrency.FormattingEnabled = true;
            this.cmbFromCurrency.Location = new System.Drawing.Point(193, 168);
            this.cmbFromCurrency.Name = "cmbFromCurrency";
            this.cmbFromCurrency.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmbFromCurrency.Size = new System.Drawing.Size(360, 36);
            this.cmbFromCurrency.TabIndex = 12;
            // 
            // lblAmount
            // 
            this.lblAmount.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblAmount.AutoSize = true;
            this.lblAmount.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAmount.ForeColor = System.Drawing.Color.Black;
            this.lblAmount.Location = new System.Drawing.Point(581, 221);
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblAmount.Size = new System.Drawing.Size(62, 28);
            this.lblAmount.TabIndex = 13;
            this.lblAmount.Text = "المبلغ";
            // 
            // btnSwap
            // 
            this.btnSwap.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnSwap.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(97)))), ((int)(((byte)(140)))));
            this.btnSwap.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSwap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSwap.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSwap.ForeColor = System.Drawing.Color.White;
            this.btnSwap.Location = new System.Drawing.Point(193, 271);
            this.btnSwap.Name = "btnSwap";
            this.btnSwap.Size = new System.Drawing.Size(360, 40);
            this.btnSwap.TabIndex = 15;
            this.btnSwap.Text = "⇅ تبديل العملات";
            this.btnSwap.UseVisualStyleBackColor = false;
            this.btnSwap.Click += new System.EventHandler(this.btnSwap_Click);
            // 
            // lblToCurrency
            // 
            this.lblToCurrency.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblToCurrency.AutoSize = true;
            this.lblToCurrency.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblToCurrency.ForeColor = System.Drawing.Color.Black;
            this.lblToCurrency.Location = new System.Drawing.Point(565, 344);
            this.lblToCurrency.Name = "lblToCurrency";
            this.lblToCurrency.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblToCurrency.Size = new System.Drawing.Size(88, 28);
            this.lblToCurrency.TabIndex = 16;
            this.lblToCurrency.Text = "إلى عملة";
            // 
            // cmbToCurrency
            // 
            this.cmbToCurrency.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.cmbToCurrency.BackColor = System.Drawing.Color.White;
            this.cmbToCurrency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbToCurrency.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbToCurrency.FormattingEnabled = true;
            this.cmbToCurrency.Location = new System.Drawing.Point(193, 336);
            this.cmbToCurrency.Name = "cmbToCurrency";
            this.cmbToCurrency.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmbToCurrency.Size = new System.Drawing.Size(360, 36);
            this.cmbToCurrency.TabIndex = 18;
            // 
            // lblResult
            // 
            this.lblResult.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblResult.AutoSize = true;
            this.lblResult.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResult.Location = new System.Drawing.Point(565, 400);
            this.lblResult.Name = "lblResult";
            this.lblResult.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblResult.Size = new System.Drawing.Size(166, 28);
            this.lblResult.TabIndex = 19;
            this.lblResult.Text = "المبلغ بعد التحويل";
            // 
            // txtResult
            // 
            this.txtResult.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.txtResult.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(248)))), ((int)(((byte)(238)))));
            this.txtResult.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtResult.Location = new System.Drawing.Point(193, 394);
            this.txtResult.Name = "txtResult";
            this.txtResult.ReadOnly = true;
            this.txtResult.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtResult.Size = new System.Drawing.Size(360, 34);
            this.txtResult.TabIndex = 20;
            this.txtResult.Text = "328.3900 ILS";
            // 
            // btnConvert
            // 
            this.btnConvert.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnConvert.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(97)))), ((int)(((byte)(140)))));
            this.btnConvert.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnConvert.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConvert.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConvert.ForeColor = System.Drawing.Color.White;
            this.btnConvert.Location = new System.Drawing.Point(475, 454);
            this.btnConvert.Name = "btnConvert";
            this.btnConvert.Size = new System.Drawing.Size(173, 44);
            this.btnConvert.TabIndex = 21;
            this.btnConvert.Text = "تحويل";
            this.btnConvert.UseVisualStyleBackColor = false;
            this.btnConvert.Click += new System.EventHandler(this.btnConvert_Click);
            // 
            // btnAddFavorite
            // 
            this.btnAddFavorite.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnAddFavorite.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(97)))), ((int)(((byte)(140)))));
            this.btnAddFavorite.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddFavorite.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddFavorite.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddFavorite.ForeColor = System.Drawing.Color.White;
            this.btnAddFavorite.Location = new System.Drawing.Point(245, 454);
            this.btnAddFavorite.Name = "btnAddFavorite";
            this.btnAddFavorite.Size = new System.Drawing.Size(173, 44);
            this.btnAddFavorite.TabIndex = 22;
            this.btnAddFavorite.Text = " ★ إضافة للمفضلة";
            this.btnAddFavorite.UseVisualStyleBackColor = false;
            this.btnAddFavorite.Click += new System.EventHandler(this.btnAddFavorite_Click);
            // 
            // lblExchangeInfo
            // 
            this.lblExchangeInfo.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblExchangeInfo.AutoSize = true;
            this.lblExchangeInfo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblExchangeInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(66)))), ((int)(((byte)(100)))));
            this.lblExchangeInfo.Location = new System.Drawing.Point(427, 529);
            this.lblExchangeInfo.Name = "lblExchangeInfo";
            this.lblExchangeInfo.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblExchangeInfo.Size = new System.Drawing.Size(304, 28);
            this.lblExchangeInfo.TabIndex = 23;
            this.lblExchangeInfo.Text = "سعر الصرف: 1 USD = 3.2482 ILS";
            // 
            // txtAmount
            // 
            this.txtAmount.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.txtAmount.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAmount.Location = new System.Drawing.Point(193, 221);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.Size = new System.Drawing.Size(360, 34);
            this.txtAmount.TabIndex = 25;
            this.txtAmount.Text = "100";
            this.txtAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // frmConverter
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1086, 726);
            this.Controls.Add(this.txtAmount);
            this.Controls.Add(this.lblExchangeInfo);
            this.Controls.Add(this.btnAddFavorite);
            this.Controls.Add(this.btnConvert);
            this.Controls.Add(this.txtResult);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.cmbToCurrency);
            this.Controls.Add(this.lblToCurrency);
            this.Controls.Add(this.btnSwap);
            this.Controls.Add(this.lblAmount);
            this.Controls.Add(this.cmbFromCurrency);
            this.Controls.Add(this.lblFromCurrency);
            this.Controls.Add(this.lblLatestRatesDate);
            this.Controls.Add(this.lblConverterTitle);
            this.Controls.Add(this.pnlSidebar);
            this.Name = "frmConverter";
            this.Text = "frmConverter";
            this.Load += new System.EventHandler(this.frmConverter_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button lblMenuTitle;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.Button btnHistory;
        private System.Windows.Forms.Button btnRates;
        private System.Windows.Forms.Button btnFavorites;
        private System.Windows.Forms.Button btnConverter;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblConverterTitle;
        private System.Windows.Forms.Label lblLatestRatesDate;
        private System.Windows.Forms.Label lblFromCurrency;
        private System.Windows.Forms.ComboBox cmbFromCurrency;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.Button btnSwap;
        private System.Windows.Forms.Label lblToCurrency;
        private System.Windows.Forms.ComboBox cmbToCurrency;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.TextBox txtResult;
        private System.Windows.Forms.Button btnConvert;
        private System.Windows.Forms.Button btnAddFavorite;
        private System.Windows.Forms.Label lblExchangeInfo;
        private System.Windows.Forms.TextBox txtAmount;
    }
}