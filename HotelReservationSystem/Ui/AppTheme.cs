using System.Drawing;
using System.Windows.Forms;

namespace HotelReservationSystem.Ui
{
    public static class AppTheme
    {
        public static readonly Color Background = Color.FromArgb(243, 246, 249);
        public static readonly Color Surface = Color.White;
        public static readonly Color Primary = Color.FromArgb(15, 76, 92);
        public static readonly Color PrimaryHover = Color.FromArgb(26, 118, 142);
        public static readonly Color PrimaryLight = Color.FromArgb(232, 241, 244);
        public static readonly Color Accent = Color.FromArgb(184, 134, 11);
        public static readonly Color AccentHover = Color.FromArgb(201, 148, 26);
        public static readonly Color Text = Color.FromArgb(33, 43, 54);
        public static readonly Color TextMuted = Color.FromArgb(95, 107, 122);
        public static readonly Color Border = Color.FromArgb(210, 218, 226);
        public static readonly Color Danger = Color.FromArgb(176, 42, 55);
        public static readonly Color DangerHover = Color.FromArgb(198, 58, 72);
        public static readonly Color GridAlternate = Color.FromArgb(248, 250, 252);
        public static readonly Color GridSelection = Color.FromArgb(214, 232, 238);

        public static Font UiFont => new Font("Segoe UI", 9F, FontStyle.Regular);
        public static Font UiFontBold => new Font("Segoe UI", 9F, FontStyle.Bold);
        public static Font SectionFont => new Font("Segoe UI", 8.25F, FontStyle.Bold);
        public static Font TitleFont => new Font("Segoe UI", 18F, FontStyle.Bold);
        public static Font SubtitleFont => new Font("Segoe UI", 10F, FontStyle.Regular);
    }
}
