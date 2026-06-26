using System;
using System.Collections.ObjectModel;

namespace LittleGreenMan.DesktopPartner.Services
{
    public interface IReminderService
    {
        ObservableCollection<ReminderItem> Reminders { get; }
        void AddReminder(TimeOnly time, string note);
        void RemoveReminder(ReminderItem item);
        event EventHandler<ReminderItem> ReminderTriggered;
        void Start();
        void Stop();
    }
}
