namespace CurrencyConverter
{
    partial class frmFavorites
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
            this.lblFavoritesTitle = new System.Windows.Forms.Label();
            this.btnUseFavorite = new System.Windows.Forms.Button();
            this.btnDeleteFavorite = new System.Windows.Forms.Button();
            this.dgvFavorites = new System.Windows.Forms.DataGridView();
            this.lblDoubleClickHint = new System.Windows.Forms.Label();
            this.pnlSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFavorites)).BeginInit();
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
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(66)))), ((int)(((byte)(100)))));
            this.pnlSidebar.Controls.Add(this.btnLogout);
            this.pnlSidebar.Controls.Add(this.lblMenuTitle);
            this.pnlSidebar.Controls.Add(this.btnHome);
            this.pnlSidebar.Controls.Add(this.btnHistory);
            this.pnlSidebar.Controls.Add(this.btnRates);
            this.pnlSidebar.Controls.Add(this.btnFavorites);
            this.pnlSidebar.Controls.Add(this.btnConverter);
            this.pnlSidebar.Location = new System.Drawing.Point(871, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.pnlSidebar.Size = new System.Drawing.Size(210, 714);
            this.pnlSidebar.TabIndex = 8;
            // 
            // lblFavoritesTitle
            // 
            this.lblFavoritesTitle.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblFavoritesTitle.AutoSize = true;
            this.lblFavoritesTitle.Font = new System.Drawing.Font("Segoe UI", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFavoritesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(83)))));
            this.lblFavoritesTitle.Location = new System.Drawing.Point(430, 24);
            this.lblFavoritesTitle.Name = "lblFavoritesTitle";
            this.lblFavoritesTitle.Size = new System.Drawing.Size(274, 45);
            this.lblFavoritesTitle.TabIndex = 10;
            this.lblFavoritesTitle.Text = "التحويلات المفضلة";
            // 
            // btnUseFavorite
            // 
            this.btnUseFavorite.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnUseFavorite.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(97)))), ((int)(((byte)(140)))));
            this.btnUseFavorite.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUseFavorite.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUseFavorite.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUseFavorite.ForeColor = System.Drawing.Color.White;
            this.btnUseFavorite.Location = new System.Drawing.Point(580, 114);
            this.btnUseFavorite.Name = "btnUseFavorite";
            this.btnUseFavorite.Size = new System.Drawing.Size(178, 40);
            this.btnUseFavorite.TabIndex = 11;
            this.btnUseFavorite.Text = "استخدام الزوج";
            this.btnUseFavorite.UseVisualStyleBackColor = false;
            this.btnUseFavorite.Click += new System.EventHandler(this.btnUseFavorite_Click);
            // 
            // btnDeleteFavorite
            // 
            this.btnDeleteFavorite.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnDeleteFavorite.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(97)))), ((int)(((byte)(140)))));
            this.btnDeleteFavorite.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteFavorite.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteFavorite.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteFavorite.ForeColor = System.Drawing.Color.White;
            this.btnDeleteFavorite.Location = new System.Drawing.Point(385, 114);
            this.btnDeleteFavorite.Name = "btnDeleteFavorite";
            this.btnDeleteFavorite.Size = new System.Drawing.Size(178, 40);
            this.btnDeleteFavorite.TabIndex = 12;
            this.btnDeleteFavorite.Text = "حذف المحدد";
            this.btnDeleteFavorite.UseVisualStyleBackColor = false;
            this.btnDeleteFavorite.Click += new System.EventHandler(this.btnDeleteFavorite_Click);
            // 
            // dgvFavorites
            // 
            this.dgvFavorites.AllowUserToAddRows = false;
            this.dgvFavorites.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.dgvFavorites.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFavorites.BackgroundColor = System.Drawing.Color.White;
            this.dgvFavorites.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFavorites.Location = new System.Drawing.Point(80, 180);
            this.dgvFavorites.MultiSelect = false;
            this.dgvFavorites.Name = "dgvFavorites";
            this.dgvFavorites.ReadOnly = true;
            this.dgvFavorites.RowHeadersVisible = false;
            this.dgvFavorites.RowHeadersWidth = 51;
            this.dgvFavorites.RowTemplate.Height = 26;
            this.dgvFavorites.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFavorites.Size = new System.Drawing.Size(760, 400);
            this.dgvFavorites.TabIndex = 14;
            this.dgvFavorites.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvFavorites_CellDoubleClick);
            // 
            // lblDoubleClickHint
            // 
            this.lblDoubleClickHint.AutoSize = true;
            this.lblDoubleClickHint.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDoubleClickHint.ForeColor = System.Drawing.Color.Gray;
            this.lblDoubleClickHint.Location = new System.Drawing.Point(214, 605);
            this.lblDoubleClickHint.Name = "lblDoubleClickHint";
            this.lblDoubleClickHint.Size = new System.Drawing.Size(389, 28);
            this.lblDoubleClickHint.TabIndex = 15;
            this.lblDoubleClickHint.Text = "اضغط ضغطتين على زوج العملات لاستخدامه";
            // 
            // frmFavorites
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1082, 703);
            this.Controls.Add(this.lblDoubleClickHint);
            this.Controls.Add(this.dgvFavorites);
            this.Controls.Add(this.btnDeleteFavorite);
            this.Controls.Add(this.btnUseFavorite);
            this.Controls.Add(this.lblFavoritesTitle);
            this.Controls.Add(this.pnlSidebar);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "frmFavorites";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "نظام تحويل العملات | Currency Converter Application";
            this.Load += new System.EventHandler(this.frmFavorites_Load);
            this.pnlSidebar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvFavorites)).EndInit();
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
        private System.Windows.Forms.Label lblFavoritesTitle;
        private System.Windows.Forms.Button btnUseFavorite;
        private System.Windows.Forms.Button btnDeleteFavorite;
        private System.Windows.Forms.DataGridView dgvFavorites;
        private System.Windows.Forms.Label lblDoubleClickHint;
    }
}