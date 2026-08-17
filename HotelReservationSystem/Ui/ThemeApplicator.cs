using System;
using System.Drawing;
using System.Windows.Forms;

namespace HotelReservationSystem.Ui
{
    public enum ButtonStyle
    {
        Primary,
        Secondary,
        Accent,
        Danger
    }

    public static class ThemeApplicator
    {
        public static void ApplyForm(Form form)
        {
            form.BackColor = AppTheme.Background;
            form.Font = AppTheme.UiFont;
            form.ForeColor = AppTheme.Text;
            AppBranding.ApplyToForm(form);
        }

        public static void ApplyDialog(Form form)
        {
            ApplyForm(form);
            form.StartPosition = FormStartPosition.CenterParent;
            form.FormBorderStyle = FormBorderStyle.FixedDialog;
            form.MaximizeBox = false;
            form.MinimizeBox = false;
        }

        public static void StyleButton(Button button, ButtonStyle style, bool preserveLayout = false)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.Font = AppTheme.UiFont;
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
            button.UseCompatibleTextRendering = false;
            button.TextAlign = ContentAlignment.MiddleCenter;

            if (!preserveLayout)
                button.Height = Math.Max(button.Height, 30);

            Color normal;
            Color hover;
            Color fore;

            switch (style)
            {
                case ButtonStyle.Primary:
                    normal = AppTheme.Primary;
                    hover = AppTheme.PrimaryHover;
                    fore = Color.White;
                    break;
                case ButtonStyle.Accent:
                    normal = AppTheme.Accent;
                    hover = AppTheme.AccentHover;
                    fore = Color.White;
                    break;
                case ButtonStyle.Danger:
                    normal = AppTheme.Danger;
                    hover = AppTheme.DangerHover;
                    fore = Color.White;
                    break;
                default:
                    normal = AppTheme.Surface;
                    hover = AppTheme.PrimaryLight;
                    fore = AppTheme.Primary;
                    button.FlatAppearance.BorderColor = AppTheme.Primary;
                    button.FlatAppearance.BorderSize = 1;
                    break;
            }

            button.BackColor = normal;
            button.ForeColor = fore;
            button.FlatAppearance.BorderSize = style == ButtonStyle.Secondary ? 1 : 0;

            AttachButtonHover(button, normal, hover);
        }

        public static void StyleSearchToolbar(Button searchButton, Button clearButton)
        {
            const int buttonWidth = 88;
            const int buttonHeight = 32;

            searchButton.AutoSize = false;
            clearButton.AutoSize = false;
            searchButton.Size = new Size(buttonWidth, buttonHeight);
            clearButton.Size = new Size(buttonWidth, buttonHeight);
            searchButton.Margin = new Padding(0, 0, 8, 0);
            clearButton.Margin = Padding.Empty;
            searchButton.Padding = Padding.Empty;
            clearButton.Padding = Padding.Empty;

            StyleButton(searchButton, ButtonStyle.Primary, preserveLayout: true);
            StyleButton(clearButton, ButtonStyle.Secondary, preserveLayout: true);

            searchButton.Size = new Size(buttonWidth, buttonHeight);
            clearButton.Size = new Size(buttonWidth, buttonHeight);
        }

        public static void StylePanel(Panel panel, bool header = false)
        {
            panel.BackColor = header ? AppTheme.Primary : AppTheme.Surface;
            panel.ForeColor = header ? Color.White : AppTheme.Text;
        }

        public static void StyleLabel(Label label, bool muted = false, bool section = false)
        {
            label.ForeColor = muted ? AppTheme.TextMuted : AppTheme.Text;
            label.Font = section ? AppTheme.SectionFont : AppTheme.UiFont;
        }

        public static void StyleTextBox(TextBox textBox)
        {
            textBox.BorderStyle = BorderStyle.FixedSingle;
            textBox.BackColor = AppTheme.Surface;
            textBox.ForeColor = AppTheme.Text;
            textBox.Font = AppTheme.UiFont;
        }

        public static void StyleComboBox(ComboBox comboBox)
        {
            comboBox.FlatStyle = FlatStyle.Flat;
            comboBox.BackColor = AppTheme.Surface;
            comboBox.ForeColor = AppTheme.Text;
            comboBox.Font = AppTheme.UiFont;
        }

        public static void StyleDateTimePicker(DateTimePicker picker)
        {
            picker.CalendarForeColor = AppTheme.Text;
            picker.CalendarMonthBackground = AppTheme.Surface;
            picker.Font = AppTheme.UiFont;
        }

        public static void StyleDataGridView(DataGridView grid)
        {
            grid.BackgroundColor = AppTheme.Surface;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.GridColor = AppTheme.Border;
            grid.EnableHeadersVisualStyles = false;
            grid.RowHeadersVisible = false;
            grid.AllowUserToResizeRows = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.DefaultCellStyle.BackColor = AppTheme.Surface;
            grid.DefaultCellStyle.ForeColor = AppTheme.Text;
            grid.DefaultCellStyle.SelectionBackColor = AppTheme.GridSelection;
            grid.DefaultCellStyle.SelectionForeColor = AppTheme.Text;
            grid.DefaultCellStyle.Font = AppTheme.UiFont;
            grid.DefaultCellStyle.Padding = new Padding(4, 2, 4, 2);
            grid.AlternatingRowsDefaultCellStyle.BackColor = AppTheme.GridAlternate;
            grid.ColumnHeadersDefaultCellStyle.BackColor = AppTheme.Primary;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = AppTheme.UiFontBold;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = AppTheme.Primary;
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 4, 6, 4);
            grid.ColumnHeadersHeight = 36;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.RowTemplate.Height = 28;
        }

        public static void StyleTabControl(TabControl tabControl)
        {
            tabControl.Font = AppTheme.UiFont;
            tabControl.Padding = new Point(12, 6);
            foreach (TabPage page in tabControl.TabPages)
            {
                page.BackColor = AppTheme.Background;
                page.Padding = new Padding(8);
            }
        }

        public static void ApplyMainShell(
            Form form,
            Panel searchPanel,
            Panel sidebarPanel,
            DataGridView grid,
            params Button[] buttons)
        {
            ApplyForm(form);
            FormLayoutStandards.Apply(form, FormLayoutKind.Main);

            StylePanel(searchPanel);
            searchPanel.Padding = new Padding(12, 10, 12, 8);
            searchPanel.Height = 78;

            StylePanel(sidebarPanel);
            sidebarPanel.Padding = new Padding(10, 12, 10, 12);

            StyleDataGridView(grid);

            foreach (Button button in buttons)
            {
                if (button == null)
                    continue;

                ButtonStyle style = ResolveMainButtonStyle(button.Name);
                StyleButton(button, style);
                button.Width = 156;
                button.Margin = new Padding(0, 0, 0, MainFormLayoutHelper.SidebarButtonSpacing);
            }
        }

        public static void ApplyLoginForm(
            Form form,
            Panel headerPanel,
            Panel bodyPanel,
            Label titleLabel,
            Label subtitleLabel,
            Label usernameLabel,
            Label passwordLabel,
            TextBox usernameBox,
            TextBox passwordBox,
            Button loginButton)
        {
            ApplyForm(form);
            bodyPanel.BackColor = AppTheme.Background;
            form.FormBorderStyle = FormBorderStyle.FixedDialog;
            form.MaximizeBox = false;
            form.MinimizeBox = false;
            form.StartPosition = FormStartPosition.CenterScreen;
            FormLayoutStandards.Apply(form, FormLayoutKind.Login);

            StylePanel(headerPanel, header: true);
            headerPanel.Height = 110;
            headerPanel.Dock = DockStyle.Top;

            titleLabel.Text = "Hotel Reservation";
            titleLabel.Font = AppTheme.TitleFont;
            titleLabel.ForeColor = Color.White;
            titleLabel.AutoSize = false;
            titleLabel.TextAlign = ContentAlignment.MiddleCenter;
            titleLabel.Dock = DockStyle.Top;
            titleLabel.Height = 52;
            titleLabel.Padding = new Padding(0, 18, 0, 0);

            subtitleLabel.Text = "Sign in to your account";
            subtitleLabel.Font = AppTheme.SubtitleFont;
            subtitleLabel.ForeColor = Color.FromArgb(210, 228, 234);
            subtitleLabel.AutoSize = false;
            subtitleLabel.TextAlign = ContentAlignment.TopCenter;
            subtitleLabel.Dock = DockStyle.Fill;

            StyleLabel(usernameLabel);
            StyleLabel(passwordLabel);
            StyleTextBox(usernameBox);
            StyleTextBox(passwordBox);
            usernameBox.Width = 280;
            passwordBox.Width = 280;

            StyleButton(loginButton, ButtonStyle.Primary);
            loginButton.Width = 280;
            loginButton.Height = 36;
            loginButton.Text = "Sign in";

            form.AcceptButton = loginButton;
        }

        public static void ApplyDialogForm(
            Form form,
            Button saveButton,
            Button cancelButton,
            FormLayoutKind layoutKind = FormLayoutKind.DialogMedium)
        {
            ApplyDialog(form);
            FormLayoutStandards.Apply(form, layoutKind);
            if (saveButton != null)
                StyleButton(saveButton, ButtonStyle.Primary);
            if (cancelButton != null)
                StyleButton(cancelButton, ButtonStyle.Secondary);

            foreach (Control control in form.Controls)
            {
                ApplyControlTree(control);
            }
        }

        public static void ApplyReportsForm(
            Form form,
            TabControl tabs,
            Button closeButton,
            params DataGridView[] grids)
        {
            ApplyForm(form);
            FormLayoutStandards.Apply(form, FormLayoutKind.Reports);
            StyleTabControl(tabs);

            foreach (DataGridView grid in grids)
                StyleDataGridView(grid);

            StyleButton(closeButton, ButtonStyle.Secondary);

            foreach (Control control in form.Controls)
            {
                if (control is Button button && button != closeButton)
                    StyleButton(button, ButtonStyle.Primary);
                else if (control is Label label)
                {
                    bool section = label.Font != null && label.Font.Bold;
                    StyleLabel(label, section: section);
                }
                else if (control is DateTimePicker picker)
                    StyleDateTimePicker(picker);
            }

            foreach (TabPage page in tabs.TabPages)
            {
                foreach (Control control in page.Controls)
                    ApplyControlTree(control);
            }
        }

        private static void ApplyControlTree(Control parent)
        {
            if (parent is TextBox textBox)
                StyleTextBox(textBox);
            else if (parent is ComboBox comboBox)
                StyleComboBox(comboBox);
            else if (parent is DateTimePicker picker)
                StyleDateTimePicker(picker);
            else if (parent is DataGridView grid)
                StyleDataGridView(grid);
            else if (parent is Label label && !(parent is LinkLabel))
            {
                bool muted = label.ForeColor == SystemColors.GrayText;
                bool section = label.Font != null && label.Font.Bold;
                StyleLabel(label, muted, section);
            }
            else if (parent is Button button)
            {
                ButtonStyle style = button.Name.IndexOf("Cancel", StringComparison.OrdinalIgnoreCase) >= 0
                    ? ButtonStyle.Secondary
                    : ButtonStyle.Primary;
                StyleButton(button, style);
            }

            foreach (Control child in parent.Controls)
                ApplyControlTree(child);
        }

        private static ButtonStyle ResolveMainButtonStyle(string name)
        {
            if (name.IndexOf("Delete", StringComparison.OrdinalIgnoreCase) >= 0
                || name.IndexOf("CancelBooking", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return ButtonStyle.Danger;
            }

            if (name.IndexOf("Reports", StringComparison.OrdinalIgnoreCase) >= 0)
                return ButtonStyle.Accent;

            if (name.IndexOf("Show", StringComparison.OrdinalIgnoreCase) >= 0
                || name.IndexOf("Search", StringComparison.OrdinalIgnoreCase) >= 0
                || name.IndexOf("Clear", StringComparison.OrdinalIgnoreCase) >= 0
                || name.IndexOf("Edit", StringComparison.OrdinalIgnoreCase) >= 0
                || name.IndexOf("ChangePassword", StringComparison.OrdinalIgnoreCase) >= 0
                || name.IndexOf("Reset", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return ButtonStyle.Secondary;
            }

            return ButtonStyle.Primary;
        }

        private static void AttachButtonHover(Button button, Color normal, Color hover)
        {
            button.MouseEnter += (sender, args) =>
            {
                if (button.Enabled)
                    button.BackColor = hover;
            };

            button.MouseLeave += (sender, args) =>
            {
                if (button.Enabled)
                    button.BackColor = normal;
            };

            button.EnabledChanged += (sender, args) =>
            {
                button.BackColor = button.Enabled ? normal : SystemColors.Control;
            };
        }
    }
}
