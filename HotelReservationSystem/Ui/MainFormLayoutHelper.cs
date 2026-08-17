using System;
using System.Drawing;
using System.Windows.Forms;

namespace HotelReservationSystem.Ui
{
    public static class MainFormLayoutHelper
    {
        public const int SidebarButtonHeight = 30;
        public const int SidebarButtonSpacing = 4;
        public const int SearchToolbarColumnWidth = 184;

        public static Size CalculateClientSize(
            FlowLayoutPanel actionPanel,
            Panel searchPanel,
            Panel sidebarPanel,
            int defaultWidth)
        {
            int visibleButtons = 0;
            foreach (Control control in actionPanel.Controls)
            {
                if (control is Button button && button.Visible)
                    visibleButtons++;
            }

            int actionAreaHeight = actionPanel.Padding.Vertical
                + (visibleButtons * (SidebarButtonHeight + SidebarButtonSpacing))
                + 8;

            int sidebarHeight = sidebarPanel.Padding.Vertical + actionAreaHeight;
            int clientHeight = searchPanel.Height + sidebarHeight + 8;

            int height = Math.Max(FormLayoutStandards.MainClient.Height, clientHeight);
            return new Size(defaultWidth, height);
        }

        public static void ApplyOptimalSize(
            Form form,
            FlowLayoutPanel actionPanel,
            Panel searchPanel,
            Panel sidebarPanel)
        {
            Size clientSize = CalculateClientSize(
                actionPanel,
                searchPanel,
                sidebarPanel,
                FormLayoutStandards.MainClient.Width);

            form.ClientSize = clientSize;
            form.MinimumSize = new Size(
                FormLayoutStandards.MainMinimum.Width,
                clientSize.Height);
        }
    }
}
