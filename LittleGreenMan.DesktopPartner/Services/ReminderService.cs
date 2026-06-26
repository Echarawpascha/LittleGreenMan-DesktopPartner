using System;
using System.Collections.ObjectModel;
using System.Windows.Threading;

namespace LittleGreenMan.DesktopPartner.Services
{
    public class ReminderService : IReminderService
    {
        private readonly DispatcherTimer _timer;
        public ObservableCollection<ReminderItem> Reminders { get; } = new();

        public event EventHandler<ReminderItem>? ReminderTriggered;

        public ReminderService()
        {
            _timer = new DispatcherTimer(DispatcherPriority.Background)
            {
                Interval = TimeSpan.FromSeconds(1)
            };
            _timer.Tick += OnTick;
        }

        public void Start()
        {
            _timer.Start();
        }

        public void Stop()
        {
            _timer.Stop();
        }

        public void AddReminder(TimeOnly time, string note)
        {
            Reminders.Add(new ReminderItem { Time = time, Note = note, HasFired = false });
        }

        public void RemoveReminder(ReminderItem item)
        {
            Reminders.Remove(item);
        }

        private void OnTick(object? sender, EventArgs e)
        {
            var now = TimeOnly.FromDateTime(DateTime.Now);
            
            foreach (var reminder in Reminders)
            {
                // Reset fire flag when we are no longer in the matching minute
                if (reminder.HasFired && (now.Hour != reminder.Time.Hour || now.Minute != reminder.Time.Minute))
                {
                    reminder.HasFired = false;
                }

                // Trigger if it's the exact hour and minute and hasn't fired yet
                if (!reminder.HasFired && now.Hour == reminder.Time.Hour && now.Minute == reminder.Time.Minute)
                {
                    reminder.HasFired = true;
                    ReminderTriggered?.Invoke(this, reminder);
                }
            }
        }
    }
}
