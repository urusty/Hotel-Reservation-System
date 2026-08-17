namespace HotelReservationSystem

{

    partial class Form1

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
            this.panelSearch = new System.Windows.Forms.Panel();
            this.lblDbStatus = new System.Windows.Forms.Label();
            this.lblSearchHint = new System.Windows.Forms.Label();
            this.tableLayoutSearchBar = new System.Windows.Forms.TableLayoutPanel();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.flowSearchButtons = new System.Windows.Forms.FlowLayoutPanel();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnClearSearch = new System.Windows.Forms.Button();
            this.panelSidebar = new System.Windows.Forms.Panel();
            this.flowActions = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAddCustomer = new System.Windows.Forms.Button();
            this.btnShowCustomers = new System.Windows.Forms.Button();
            this.btnShowRooms = new System.Windows.Forms.Button();
            this.btnShowBookings = new System.Windows.Forms.Button();
            this.btnShowUsers = new System.Windows.Forms.Button();
            this.btnAddRoom = new System.Windows.Forms.Button();
            this.btnAddBooking = new System.Windows.Forms.Button();
            this.btnCancelBooking = new System.Windows.Forms.Button();
            this.btnEditSelected = new System.Windows.Forms.Button();
            this.btnDeleteSelected = new System.Windows.Forms.Button();
            this.btnAddUser = new System.Windows.Forms.Button();
            this.btnChangePassword = new System.Windows.Forms.Button();
            this.btnResetUserPassword = new System.Windows.Forms.Button();
            this.btnReports = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.panelSearch.SuspendLayout();
            this.tableLayoutSearchBar.SuspendLayout();
            this.flowSearchButtons.SuspendLayout();
            this.panelSidebar.SuspendLayout();
            this.flowActions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // panelSearch
            // 
            this.panelSearch.Controls.Add(this.lblDbStatus);
            this.panelSearch.Controls.Add(this.lblSearchHint);
            this.panelSearch.Controls.Add(this.tableLayoutSearchBar);
            this.panelSearch.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSearch.Location = new System.Drawing.Point(0, 0);
            this.panelSearch.Name = "panelSearch";
            this.panelSearch.Size = new System.Drawing.Size(1000, 78);
            this.panelSearch.TabIndex = 0;
            // 
            // lblDbStatus
            // 
            this.lblDbStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDbStatus.AutoEllipsis = true;
            this.lblDbStatus.Location = new System.Drawing.Point(15, 52);
            this.lblDbStatus.Name = "lblDbStatus";
            this.lblDbStatus.Size = new System.Drawing.Size(786, 18);
            this.lblDbStatus.TabIndex = 5;
            this.lblDbStatus.Text = "Database";
            // 
            // lblSearchHint
            // 
            this.lblSearchHint.AutoSize = true;
            this.lblSearchHint.Location = new System.Drawing.Point(72, 36);
            this.lblSearchHint.Name = "lblSearchHint";
            this.lblSearchHint.Size = new System.Drawing.Size(130, 15);
            this.lblSearchHint.TabIndex = 4;
            this.lblSearchHint.Text = "Open a list, then search";
            // 
            // tableLayoutSearchBar
            // 
            this.tableLayoutSearchBar.ColumnCount = 3;
            this.tableLayoutSearchBar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutSearchBar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutSearchBar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 184F));
            this.tableLayoutSearchBar.Controls.Add(this.lblSearch, 0, 0);
            this.tableLayoutSearchBar.Controls.Add(this.txtSearch, 1, 0);
            this.tableLayoutSearchBar.Controls.Add(this.flowSearchButtons, 2, 0);
            this.tableLayoutSearchBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutSearchBar.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutSearchBar.Name = "tableLayoutSearchBar";
            this.tableLayoutSearchBar.RowCount = 1;
            this.tableLayoutSearchBar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tableLayoutSearchBar.Size = new System.Drawing.Size(1000, 36);
            this.tableLayoutSearchBar.TabIndex = 6;
            // 
            // lblSearch
            // 
            this.lblSearch.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(3, 10);
            this.lblSearch.Margin = new System.Windows.Forms.Padding(3, 0, 8, 0);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(42, 15);
            this.lblSearch.TabIndex = 0;
            this.lblSearch.Text = "Search";
            this.lblSearch.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtSearch
            // 
            this.txtSearch.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSearch.Location = new System.Drawing.Point(53, 6);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(0, 6, 8, 0);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(755, 23);
            this.txtSearch.TabIndex = 1;
            this.txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearch_KeyDown);
            // 
            // flowSearchButtons
            // 
            this.flowSearchButtons.Controls.Add(this.btnSearch);
            this.flowSearchButtons.Controls.Add(this.btnClearSearch);
            this.flowSearchButtons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowSearchButtons.Location = new System.Drawing.Point(816, 0);
            this.flowSearchButtons.Margin = new System.Windows.Forms.Padding(0);
            this.flowSearchButtons.Name = "flowSearchButtons";
            this.flowSearchButtons.Size = new System.Drawing.Size(184, 36);
            this.flowSearchButtons.TabIndex = 2;
            this.flowSearchButtons.WrapContents = false;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(0, 0);
            this.btnSearch.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(88, 32);
            this.btnSearch.TabIndex = 0;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnClearSearch
            // 
            this.btnClearSearch.Location = new System.Drawing.Point(96, 0);
            this.btnClearSearch.Margin = new System.Windows.Forms.Padding(0);
            this.btnClearSearch.Name = "btnClearSearch";
            this.btnClearSearch.Size = new System.Drawing.Size(88, 32);
            this.btnClearSearch.TabIndex = 1;
            this.btnClearSearch.Text = "Clear";
            this.btnClearSearch.UseVisualStyleBackColor = true;
            this.btnClearSearch.Click += new System.EventHandler(this.btnClearSearch_Click);
            // 
            // panelSidebar
            // 
            this.panelSidebar.Controls.Add(this.flowActions);
            this.panelSidebar.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelSidebar.Location = new System.Drawing.Point(824, 78);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Size = new System.Drawing.Size(176, 522);
            this.panelSidebar.TabIndex = 2;
            // 
            // flowActions
            // 
            this.flowActions.Controls.Add(this.btnAddCustomer);
            this.flowActions.Controls.Add(this.btnShowCustomers);
            this.flowActions.Controls.Add(this.btnShowRooms);
            this.flowActions.Controls.Add(this.btnShowBookings);
            this.flowActions.Controls.Add(this.btnShowUsers);
            this.flowActions.Controls.Add(this.btnAddRoom);
            this.flowActions.Controls.Add(this.btnAddBooking);
            this.flowActions.Controls.Add(this.btnCancelBooking);
            this.flowActions.Controls.Add(this.btnEditSelected);
            this.flowActions.Controls.Add(this.btnDeleteSelected);
            this.flowActions.Controls.Add(this.btnAddUser);
            this.flowActions.Controls.Add(this.btnChangePassword);
            this.flowActions.Controls.Add(this.btnResetUserPassword);
            this.flowActions.Controls.Add(this.btnReports);
            this.flowActions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowActions.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowActions.Location = new System.Drawing.Point(0, 0);
            this.flowActions.Name = "flowActions";
            this.flowActions.Size = new System.Drawing.Size(176, 522);
            this.flowActions.TabIndex = 0;
            this.flowActions.WrapContents = false;
            // 
            // btnAddCustomer
            // 
            this.btnAddCustomer.Location = new System.Drawing.Point(3, 3);
            this.btnAddCustomer.Name = "btnAddCustomer";
            this.btnAddCustomer.Size = new System.Drawing.Size(156, 30);
            this.btnAddCustomer.TabIndex = 1;
            this.btnAddCustomer.Text = "Add Customer";
            this.btnAddCustomer.UseVisualStyleBackColor = true;
            this.btnAddCustomer.Click += new System.EventHandler(this.btnAddCustomer_Click);
            // 
            // btnShowCustomers
            // 
            this.btnShowCustomers.Location = new System.Drawing.Point(3, 39);
            this.btnShowCustomers.Name = "btnShowCustomers";
            this.btnShowCustomers.Size = new System.Drawing.Size(156, 30);
            this.btnShowCustomers.TabIndex = 2;
            this.btnShowCustomers.Text = "Show Customers";
            this.btnShowCustomers.UseVisualStyleBackColor = true;
            this.btnShowCustomers.Click += new System.EventHandler(this.btnShowCustomers_Click);
            // 
            // btnShowRooms
            // 
            this.btnShowRooms.Location = new System.Drawing.Point(3, 75);
            this.btnShowRooms.Name = "btnShowRooms";
            this.btnShowRooms.Size = new System.Drawing.Size(156, 30);
            this.btnShowRooms.TabIndex = 3;
            this.btnShowRooms.Text = "Show Rooms";
            this.btnShowRooms.UseVisualStyleBackColor = true;
            this.btnShowRooms.Click += new System.EventHandler(this.btnShowRooms_Click);
            // 
            // btnShowBookings
            // 
            this.btnShowBookings.Location = new System.Drawing.Point(3, 111);
            this.btnShowBookings.Name = "btnShowBookings";
            this.btnShowBookings.Size = new System.Drawing.Size(156, 30);
            this.btnShowBookings.TabIndex = 4;
            this.btnShowBookings.Text = "Show Bookings";
            this.btnShowBookings.UseVisualStyleBackColor = true;
            this.btnShowBookings.Click += new System.EventHandler(this.btnShowBookings_Click);
            // 
            // btnShowUsers
            // 
            this.btnShowUsers.Location = new System.Drawing.Point(3, 147);
            this.btnShowUsers.Name = "btnShowUsers";
            this.btnShowUsers.Size = new System.Drawing.Size(156, 30);
            this.btnShowUsers.TabIndex = 5;
            this.btnShowUsers.Text = "Show Users";
            this.btnShowUsers.UseVisualStyleBackColor = true;
            this.btnShowUsers.Click += new System.EventHandler(this.btnShowUsers_Click);
            // 
            // btnAddRoom
            // 
            this.btnAddRoom.Location = new System.Drawing.Point(3, 183);
            this.btnAddRoom.Name = "btnAddRoom";
            this.btnAddRoom.Size = new System.Drawing.Size(156, 30);
            this.btnAddRoom.TabIndex = 5;
            this.btnAddRoom.Text = "Add Room";
            this.btnAddRoom.UseVisualStyleBackColor = true;
            this.btnAddRoom.Click += new System.EventHandler(this.btnAddRoom_Click);
            // 
            // btnAddBooking
            // 
            this.btnAddBooking.Location = new System.Drawing.Point(3, 219);
            this.btnAddBooking.Name = "btnAddBooking";
            this.btnAddBooking.Size = new System.Drawing.Size(156, 30);
            this.btnAddBooking.TabIndex = 6;
            this.btnAddBooking.Text = "Add Booking";
            this.btnAddBooking.UseVisualStyleBackColor = true;
            this.btnAddBooking.Click += new System.EventHandler(this.btnAddBooking_Click);
            // 
            // btnCancelBooking
            // 
            this.btnCancelBooking.Location = new System.Drawing.Point(3, 255);
            this.btnCancelBooking.Name = "btnCancelBooking";
            this.btnCancelBooking.Size = new System.Drawing.Size(156, 30);
            this.btnCancelBooking.TabIndex = 7;
            this.btnCancelBooking.Text = "Cancel Booking";
            this.btnCancelBooking.UseVisualStyleBackColor = true;
            this.btnCancelBooking.Click += new System.EventHandler(this.btnCancelBooking_Click);
            // 
            // btnEditSelected
            // 
            this.btnEditSelected.Location = new System.Drawing.Point(3, 291);
            this.btnEditSelected.Name = "btnEditSelected";
            this.btnEditSelected.Size = new System.Drawing.Size(156, 30);
            this.btnEditSelected.TabIndex = 8;
            this.btnEditSelected.Text = "Edit Selected";
            this.btnEditSelected.UseVisualStyleBackColor = true;
            this.btnEditSelected.Click += new System.EventHandler(this.btnEditSelected_Click);
            // 
            // btnDeleteSelected
            // 
            this.btnDeleteSelected.Location = new System.Drawing.Point(3, 327);
            this.btnDeleteSelected.Name = "btnDeleteSelected";
            this.btnDeleteSelected.Size = new System.Drawing.Size(156, 30);
            this.btnDeleteSelected.TabIndex = 9;
            this.btnDeleteSelected.Text = "Delete Selected";
            this.btnDeleteSelected.UseVisualStyleBackColor = true;
            this.btnDeleteSelected.Click += new System.EventHandler(this.btnDeleteSelected_Click);
            // 
            // btnAddUser
            // 
            this.btnAddUser.Location = new System.Drawing.Point(3, 363);
            this.btnAddUser.Name = "btnAddUser";
            this.btnAddUser.Size = new System.Drawing.Size(156, 30);
            this.btnAddUser.TabIndex = 10;
            this.btnAddUser.Text = "Add User";
            this.btnAddUser.UseVisualStyleBackColor = true;
            this.btnAddUser.Click += new System.EventHandler(this.btnAddUser_Click);
            // 
            // btnChangePassword
            // 
            this.btnChangePassword.Location = new System.Drawing.Point(3, 399);
            this.btnChangePassword.Name = "btnChangePassword";
            this.btnChangePassword.Size = new System.Drawing.Size(156, 30);
            this.btnChangePassword.TabIndex = 11;
            this.btnChangePassword.Text = "Change My Password";
            this.btnChangePassword.UseVisualStyleBackColor = true;
            this.btnChangePassword.Click += new System.EventHandler(this.btnChangePassword_Click);
            // 
            // btnResetUserPassword
            // 
            this.btnResetUserPassword.Location = new System.Drawing.Point(3, 435);
            this.btnResetUserPassword.Name = "btnResetUserPassword";
            this.btnResetUserPassword.Size = new System.Drawing.Size(156, 30);
            this.btnResetUserPassword.TabIndex = 12;
            this.btnResetUserPassword.Text = "Reset User Password";
            this.btnResetUserPassword.UseVisualStyleBackColor = true;
            this.btnResetUserPassword.Click += new System.EventHandler(this.btnResetUserPassword_Click);
            // 
            // btnReports
            // 
            this.btnReports.Location = new System.Drawing.Point(3, 471);
            this.btnReports.Name = "btnReports";
            this.btnReports.Size = new System.Drawing.Size(156, 30);
            this.btnReports.TabIndex = 13;
            this.btnReports.Text = "Reports";
            this.btnReports.UseVisualStyleBackColor = true;
            this.btnReports.Click += new System.EventHandler(this.btnReports_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(0, 78);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(824, 522);
            this.dataGridView1.TabIndex = 1;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.panelSidebar);
            this.Controls.Add(this.panelSearch);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hotel Reservation System";
            this.panelSearch.ResumeLayout(false);
            this.panelSearch.PerformLayout();
            this.tableLayoutSearchBar.ResumeLayout(false);
            this.tableLayoutSearchBar.PerformLayout();
            this.flowSearchButtons.ResumeLayout(false);
            this.panelSidebar.ResumeLayout(false);
            this.flowActions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }



        #endregion



        private System.Windows.Forms.Panel panelSearch;

        private System.Windows.Forms.TableLayoutPanel tableLayoutSearchBar;

        private System.Windows.Forms.FlowLayoutPanel flowSearchButtons;

        private System.Windows.Forms.Label lblDbStatus;

        private System.Windows.Forms.Label lblSearch;

        private System.Windows.Forms.TextBox txtSearch;

        private System.Windows.Forms.Button btnSearch;

        private System.Windows.Forms.Button btnClearSearch;

        private System.Windows.Forms.Label lblSearchHint;

        private System.Windows.Forms.Panel panelSidebar;

        private System.Windows.Forms.FlowLayoutPanel flowActions;

        private System.Windows.Forms.Button btnAddCustomer;

        private System.Windows.Forms.Button btnShowCustomers;

        private System.Windows.Forms.Button btnShowRooms;

        private System.Windows.Forms.Button btnShowBookings;

        private System.Windows.Forms.Button btnShowUsers;

        private System.Windows.Forms.Button btnAddRoom;

        private System.Windows.Forms.Button btnAddBooking;

        private System.Windows.Forms.Button btnCancelBooking;

        private System.Windows.Forms.Button btnEditSelected;

        private System.Windows.Forms.Button btnDeleteSelected;

        private System.Windows.Forms.Button btnAddUser;

        private System.Windows.Forms.Button btnChangePassword;

        private System.Windows.Forms.Button btnResetUserPassword;

        private System.Windows.Forms.Button btnReports;

        private System.Windows.Forms.DataGridView dataGridView1;

    }

}

