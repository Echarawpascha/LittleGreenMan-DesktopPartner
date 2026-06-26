using System;

namespace LittleGreenMan.DesktopPartner.Services
{
    public class ReminderItem
    {
        public TimeOnly Time { get; set; }
        public string Note { get; set; } = string.Empty;
        public bool HasFired { get; set; }

        public string TimeString => Time.ToString("HH:mm");
    }
}
