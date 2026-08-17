namespace HotelReservationSystem
{
    partial class ReportsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.tabReports = new System.Windows.Forms.TabControl();
            this.tabToday = new System.Windows.Forms.TabPage();
            this.dgvCheckOuts = new System.Windows.Forms.DataGridView();
            this.dgvCheckIns = new System.Windows.Forms.DataGridView();
            this.lblCheckOuts = new System.Windows.Forms.Label();
            this.lblCheckIns = new System.Windows.Forms.Label();
            this.btnTodayRefresh = new System.Windows.Forms.Button();
            this.dtpToday = new System.Windows.Forms.DateTimePicker();
            this.lblTodayDate = new System.Windows.Forms.Label();
            this.lblTodaySummary = new System.Windows.Forms.Label();
            this.tabOccupancy = new System.Windows.Forms.TabPage();
            this.dgvOccupancy = new System.Windows.Forms.DataGridView();
            this.btnOccupancyGenerate = new System.Windows.Forms.Button();
            this.dtpOccTo = new System.Windows.Forms.DateTimePicker();
            this.lblOccTo = new System.Windows.Forms.Label();
            this.dtpOccFrom = new System.Windows.Forms.DateTimePicker();
            this.lblOccFrom = new System.Windows.Forms.Label();
            this.tabRevenue = new System.Windows.Forms.TabPage();
            this.btnExportCsv = new System.Windows.Forms.Button();
            this.lblRevenueTotal = new System.Windows.Forms.Label();
            this.dgvRevenue = new System.Windows.Forms.DataGridView();
            this.btnRevenueGenerate = new System.Windows.Forms.Button();
            this.dtpRevTo = new System.Windows.Forms.DateTimePicker();
            this.lblRevTo = new System.Windows.Forms.Label();
            this.dtpRevFrom = new System.Windows.Forms.DateTimePicker();
            this.lblRevFrom = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.tabReports.SuspendLayout();
            this.tabToday.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCheckOuts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCheckIns)).BeginInit();
            this.tabOccupancy.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOccupancy)).BeginInit();
            this.tabRevenue.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRevenue)).BeginInit();
            this.SuspendLayout();
            // 
            // tabReports
            // 
            this.tabReports.Controls.Add(this.tabToday);
            this.tabReports.Controls.Add(this.tabOccupancy);
            this.tabReports.Controls.Add(this.tabRevenue);
            this.tabReports.Dock = System.Windows.Forms.DockStyle.Top;
            this.tabReports.Location = new System.Drawing.Point(0, 0);
            this.tabReports.Name = "tabReports";
            this.tabReports.SelectedIndex = 0;
            this.tabReports.Size = new System.Drawing.Size(784, 420);
            this.tabReports.TabIndex = 0;
            // 
            // tabToday
            // 
            this.tabToday.Controls.Add(this.dgvCheckOuts);
            this.tabToday.Controls.Add(this.dgvCheckIns);
            this.tabToday.Controls.Add(this.lblCheckOuts);
            this.tabToday.Controls.Add(this.lblCheckIns);
            this.tabToday.Controls.Add(this.btnTodayRefresh);
            this.tabToday.Controls.Add(this.dtpToday);
            this.tabToday.Controls.Add(this.lblTodayDate);
            this.tabToday.Controls.Add(this.lblTodaySummary);
            this.tabToday.Location = new System.Drawing.Point(4, 22);
            this.tabToday.Name = "tabToday";
            this.tabToday.Padding = new System.Windows.Forms.Padding(3);
            this.tabToday.Size = new System.Drawing.Size(776, 394);
            this.tabToday.TabIndex = 0;
            this.tabToday.Text = "Today";
            this.tabToday.UseVisualStyleBackColor = true;
            // 
            // dgvCheckOuts
            // 
            this.dgvCheckOuts.AllowUserToAddRows = false;
            this.dgvCheckOuts.AllowUserToDeleteRows = false;
            this.dgvCheckOuts.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvCheckOuts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCheckOuts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCheckOuts.Location = new System.Drawing.Point(8, 228);
            this.dgvCheckOuts.Name = "dgvCheckOuts";
            this.dgvCheckOuts.ReadOnly = true;
            this.dgvCheckOuts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCheckOuts.Size = new System.Drawing.Size(760, 158);
            this.dgvCheckOuts.TabIndex = 7;
            // 
            // dgvCheckIns
            // 
            this.dgvCheckIns.AllowUserToAddRows = false;
            this.dgvCheckIns.AllowUserToDeleteRows = false;
            this.dgvCheckIns.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvCheckIns.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCheckIns.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCheckIns.Location = new System.Drawing.Point(8, 68);
            this.dgvCheckIns.Name = "dgvCheckIns";
            this.dgvCheckIns.ReadOnly = true;
            this.dgvCheckIns.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCheckIns.Size = new System.Drawing.Size(760, 140);
            this.dgvCheckIns.TabIndex = 6;
            // 
            // lblCheckOuts
            // 
            this.lblCheckOuts.AutoSize = true;
            this.lblCheckOuts.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblCheckOuts.Location = new System.Drawing.Point(8, 212);
            this.lblCheckOuts.Name = "lblCheckOuts";
            this.lblCheckOuts.Size = new System.Drawing.Size(72, 13);
            this.lblCheckOuts.TabIndex = 5;
            this.lblCheckOuts.Text = "Check-outs";
            // 
            // lblCheckIns
            // 
            this.lblCheckIns.AutoSize = true;
            this.lblCheckIns.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblCheckIns.Location = new System.Drawing.Point(8, 52);
            this.lblCheckIns.Name = "lblCheckIns";
            this.lblCheckIns.Size = new System.Drawing.Size(63, 13);
            this.lblCheckIns.TabIndex = 4;
            this.lblCheckIns.Text = "Check-ins";
            // 
            // btnTodayRefresh
            // 
            this.btnTodayRefresh.Location = new System.Drawing.Point(280, 12);
            this.btnTodayRefresh.Name = "btnTodayRefresh";
            this.btnTodayRefresh.Size = new System.Drawing.Size(75, 23);
            this.btnTodayRefresh.TabIndex = 3;
            this.btnTodayRefresh.Text = "Refresh";
            this.btnTodayRefresh.UseVisualStyleBackColor = true;
            this.btnTodayRefresh.Click += new System.EventHandler(this.btnTodayRefresh_Click);
            // 
            // dtpToday
            // 
            this.dtpToday.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpToday.Location = new System.Drawing.Point(88, 14);
            this.dtpToday.Name = "dtpToday";
            this.dtpToday.Size = new System.Drawing.Size(186, 20);
            this.dtpToday.TabIndex = 2;
            // 
            // lblTodayDate
            // 
            this.lblTodayDate.AutoSize = true;
            this.lblTodayDate.Location = new System.Drawing.Point(8, 16);
            this.lblTodayDate.Name = "lblTodayDate";
            this.lblTodayDate.Size = new System.Drawing.Size(33, 13);
            this.lblTodayDate.TabIndex = 1;
            this.lblTodayDate.Text = "Date:";
            // 
            // lblTodaySummary
            // 
            this.lblTodaySummary.AutoSize = true;
            this.lblTodaySummary.Location = new System.Drawing.Point(8, 36);
            this.lblTodaySummary.Name = "lblTodaySummary";
            this.lblTodaySummary.Size = new System.Drawing.Size(50, 13);
            this.lblTodaySummary.TabIndex = 0;
            this.lblTodaySummary.Text = "Summary";
            // 
            // tabOccupancy
            // 
            this.tabOccupancy.Controls.Add(this.dgvOccupancy);
            this.tabOccupancy.Controls.Add(this.btnOccupancyGenerate);
            this.tabOccupancy.Controls.Add(this.dtpOccTo);
            this.tabOccupancy.Controls.Add(this.lblOccTo);
            this.tabOccupancy.Controls.Add(this.dtpOccFrom);
            this.tabOccupancy.Controls.Add(this.lblOccFrom);
            this.tabOccupancy.Location = new System.Drawing.Point(4, 22);
            this.tabOccupancy.Name = "tabOccupancy";
            this.tabOccupancy.Padding = new System.Windows.Forms.Padding(3);
            this.tabOccupancy.Size = new System.Drawing.Size(776, 394);
            this.tabOccupancy.TabIndex = 1;
            this.tabOccupancy.Text = "Occupancy";
            this.tabOccupancy.UseVisualStyleBackColor = true;
            // 
            // dgvOccupancy
            // 
            this.dgvOccupancy.AllowUserToAddRows = false;
            this.dgvOccupancy.AllowUserToDeleteRows = false;
            this.dgvOccupancy.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvOccupancy.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvOccupancy.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvOccupancy.Location = new System.Drawing.Point(8, 44);
            this.dgvOccupancy.Name = "dgvOccupancy";
            this.dgvOccupancy.ReadOnly = true;
            this.dgvOccupancy.Size = new System.Drawing.Size(760, 342);
            this.dgvOccupancy.TabIndex = 5;
            // 
            // btnOccupancyGenerate
            // 
            this.btnOccupancyGenerate.Location = new System.Drawing.Point(400, 12);
            this.btnOccupancyGenerate.Name = "btnOccupancyGenerate";
            this.btnOccupancyGenerate.Size = new System.Drawing.Size(75, 23);
            this.btnOccupancyGenerate.TabIndex = 4;
            this.btnOccupancyGenerate.Text = "Generate";
            this.btnOccupancyGenerate.UseVisualStyleBackColor = true;
            this.btnOccupancyGenerate.Click += new System.EventHandler(this.btnOccupancyGenerate_Click);
            // 
            // dtpOccTo
            // 
            this.dtpOccTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpOccTo.Location = new System.Drawing.Point(264, 14);
            this.dtpOccTo.Name = "dtpOccTo";
            this.dtpOccTo.Size = new System.Drawing.Size(130, 20);
            this.dtpOccTo.TabIndex = 3;
            // 
            // lblOccTo
            // 
            this.lblOccTo.AutoSize = true;
            this.lblOccTo.Location = new System.Drawing.Point(238, 16);
            this.lblOccTo.Name = "lblOccTo";
            this.lblOccTo.Size = new System.Drawing.Size(23, 13);
            this.lblOccTo.TabIndex = 2;
            this.lblOccTo.Text = "To:";
            // 
            // dtpOccFrom
            // 
            this.dtpOccFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpOccFrom.Location = new System.Drawing.Point(88, 14);
            this.dtpOccFrom.Name = "dtpOccFrom";
            this.dtpOccFrom.Size = new System.Drawing.Size(130, 20);
            this.dtpOccFrom.TabIndex = 1;
            // 
            // lblOccFrom
            // 
            this.lblOccFrom.AutoSize = true;
            this.lblOccFrom.Location = new System.Drawing.Point(8, 16);
            this.lblOccFrom.Name = "lblOccFrom";
            this.lblOccFrom.Size = new System.Drawing.Size(33, 13);
            this.lblOccFrom.TabIndex = 0;
            this.lblOccFrom.Text = "From:";
            // 
            // tabRevenue
            // 
            this.tabRevenue.Controls.Add(this.btnExportCsv);
            this.tabRevenue.Controls.Add(this.lblRevenueTotal);
            this.tabRevenue.Controls.Add(this.dgvRevenue);
            this.tabRevenue.Controls.Add(this.btnRevenueGenerate);
            this.tabRevenue.Controls.Add(this.dtpRevTo);
            this.tabRevenue.Controls.Add(this.lblRevTo);
            this.tabRevenue.Controls.Add(this.dtpRevFrom);
            this.tabRevenue.Controls.Add(this.lblRevFrom);
            this.tabRevenue.Location = new System.Drawing.Point(4, 22);
            this.tabRevenue.Name = "tabRevenue";
            this.tabRevenue.Padding = new System.Windows.Forms.Padding(3);
            this.tabRevenue.Size = new System.Drawing.Size(776, 394);
            this.tabRevenue.TabIndex = 2;
            this.tabRevenue.Text = "Revenue";
            this.tabRevenue.UseVisualStyleBackColor = true;
            // 
            // btnExportCsv
            // 
            this.btnExportCsv.Location = new System.Drawing.Point(488, 12);
            this.btnExportCsv.Name = "btnExportCsv";
            this.btnExportCsv.Size = new System.Drawing.Size(90, 23);
            this.btnExportCsv.TabIndex = 7;
            this.btnExportCsv.Text = "Export CSV";
            this.btnExportCsv.UseVisualStyleBackColor = true;
            this.btnExportCsv.Click += new System.EventHandler(this.btnExportCsv_Click);
            // 
            // lblRevenueTotal
            // 
            this.lblRevenueTotal.AutoSize = true;
            this.lblRevenueTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblRevenueTotal.Location = new System.Drawing.Point(8, 40);
            this.lblRevenueTotal.Name = "lblRevenueTotal";
            this.lblRevenueTotal.Size = new System.Drawing.Size(88, 13);
            this.lblRevenueTotal.TabIndex = 6;
            this.lblRevenueTotal.Text = "Total revenue:";
            // 
            // dgvRevenue
            // 
            this.dgvRevenue.AllowUserToAddRows = false;
            this.dgvRevenue.AllowUserToDeleteRows = false;
            this.dgvRevenue.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvRevenue.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRevenue.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRevenue.Location = new System.Drawing.Point(8, 60);
            this.dgvRevenue.Name = "dgvRevenue";
            this.dgvRevenue.ReadOnly = true;
            this.dgvRevenue.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRevenue.Size = new System.Drawing.Size(760, 326);
            this.dgvRevenue.TabIndex = 5;
            // 
            // btnRevenueGenerate
            // 
            this.btnRevenueGenerate.Location = new System.Drawing.Point(400, 12);
            this.btnRevenueGenerate.Name = "btnRevenueGenerate";
            this.btnRevenueGenerate.Size = new System.Drawing.Size(75, 23);
            this.btnRevenueGenerate.TabIndex = 4;
            this.btnRevenueGenerate.Text = "Generate";
            this.btnRevenueGenerate.UseVisualStyleBackColor = true;
            this.btnRevenueGenerate.Click += new System.EventHandler(this.btnRevenueGenerate_Click);
            // 
            // dtpRevTo
            // 
            this.dtpRevTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpRevTo.Location = new System.Drawing.Point(264, 14);
            this.dtpRevTo.Name = "dtpRevTo";
            this.dtpRevTo.Size = new System.Drawing.Size(130, 20);
            this.dtpRevTo.TabIndex = 3;
            // 
            // lblRevTo
            // 
            this.lblRevTo.AutoSize = true;
            this.lblRevTo.Location = new System.Drawing.Point(238, 16);
            this.lblRevTo.Name = "lblRevTo";
            this.lblRevTo.Size = new System.Drawing.Size(23, 13);
            this.lblRevTo.TabIndex = 2;
            this.lblRevTo.Text = "To:";
            // 
            // dtpRevFrom
            // 
            this.dtpRevFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpRevFrom.Location = new System.Drawing.Point(88, 14);
            this.dtpRevFrom.Name = "dtpRevFrom";
            this.dtpRevFrom.Size = new System.Drawing.Size(130, 20);
            this.dtpRevFrom.TabIndex = 1;
            // 
            // lblRevFrom
            // 
            this.lblRevFrom.AutoSize = true;
            this.lblRevFrom.Location = new System.Drawing.Point(8, 16);
            this.lblRevFrom.Name = "lblRevFrom";
            this.lblRevFrom.Size = new System.Drawing.Size(33, 13);
            this.lblRevFrom.TabIndex = 0;
            this.lblRevFrom.Text = "From:";
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.Location = new System.Drawing.Point(697, 428);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 23);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // ReportsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 461);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.tabReports);
            this.MinimumSize = new System.Drawing.Size(800, 500);
            this.Name = "ReportsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Reports";
            this.tabReports.ResumeLayout(false);
            this.tabToday.ResumeLayout(false);
            this.tabToday.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCheckOuts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCheckIns)).EndInit();
            this.tabOccupancy.ResumeLayout(false);
            this.tabOccupancy.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOccupancy)).EndInit();
            this.tabRevenue.ResumeLayout(false);
            this.tabRevenue.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRevenue)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabReports;
        private System.Windows.Forms.TabPage tabToday;
        private System.Windows.Forms.TabPage tabOccupancy;
        private System.Windows.Forms.TabPage tabRevenue;
        private System.Windows.Forms.Label lblTodaySummary;
        private System.Windows.Forms.Label lblTodayDate;
        private System.Windows.Forms.DateTimePicker dtpToday;
        private System.Windows.Forms.Button btnTodayRefresh;
        private System.Windows.Forms.Label lblCheckIns;
        private System.Windows.Forms.Label lblCheckOuts;
        private System.Windows.Forms.DataGridView dgvCheckIns;
        private System.Windows.Forms.DataGridView dgvCheckOuts;
        private System.Windows.Forms.Label lblOccFrom;
        private System.Windows.Forms.DateTimePicker dtpOccFrom;
        private System.Windows.Forms.Label lblOccTo;
        private System.Windows.Forms.DateTimePicker dtpOccTo;
        private System.Windows.Forms.Button btnOccupancyGenerate;
        private System.Windows.Forms.DataGridView dgvOccupancy;
        private System.Windows.Forms.Label lblRevFrom;
        private System.Windows.Forms.DateTimePicker dtpRevFrom;
        private System.Windows.Forms.Label lblRevTo;
        private System.Windows.Forms.DateTimePicker dtpRevTo;
        private System.Windows.Forms.Button btnRevenueGenerate;
        private System.Windows.Forms.DataGridView dgvRevenue;
        private System.Windows.Forms.Label lblRevenueTotal;
        private System.Windows.Forms.Button btnExportCsv;
        private System.Windows.Forms.Button btnClose;
    }
}
