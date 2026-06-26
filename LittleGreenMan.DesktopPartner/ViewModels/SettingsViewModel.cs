using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LittleGreenMan.DesktopPartner.Services;

namespace LittleGreenMan.DesktopPartner.ViewModels
{
    public partial class SettingsViewModel : ObservableObject
    {
        private readonly IReminderService _reminderService;

        public ObservableCollection<ReminderItem> Reminders => _reminderService.Reminders;

        [ObservableProperty]
        private string _newReminderNote = string.Empty;

        [ObservableProperty]
        private string _newReminderTime = DateTime.Now.AddMinutes(2).ToString("HH:mm");

        [ObservableProperty]
        private string _errorMessage = string.Empty;

        public SettingsViewModel(IReminderService reminderService)
        {
            _reminderService = reminderService;
        }

        [RelayCommand]
        private void AddReminder()
        {
            ErrorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(NewReminderNote))
            {
                ErrorMessage = "Note content cannot be empty.";
                return;
            }

            if (!TimeOnly.TryParse(NewReminderTime, out var time))
            {
                ErrorMessage = "Time format is invalid. Use HH:mm.";
                return;
            }

            _reminderService.AddReminder(time, NewReminderNote);
            NewReminderNote = string.Empty;
        }

        [RelayCommand]
        private void RemoveReminder(ReminderItem item)
        {
            if (item != null)
            {
                _reminderService.RemoveReminder(item);
            }
        }
    }
}
