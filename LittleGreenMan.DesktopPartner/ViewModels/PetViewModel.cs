using System;
using System.Windows;
using System.Windows.Threading;
using Microsoft.Extensions.DependencyInjection;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LittleGreenMan.DesktopPartner.Models;
using LittleGreenMan.DesktopPartner.Services;
using LittleGreenMan.DesktopPartner.Views;

namespace LittleGreenMan.DesktopPartner.ViewModels
{
    public partial class PetViewModel : ObservableObject
    {
        private readonly IPetBehaviorService _behaviorService;
        private readonly IReminderService _reminderService;
        private readonly IServiceProvider _serviceProvider;

        public PetState PetState => _behaviorService.PetState;

        [ObservableProperty]
        private bool _isBubbleVisible;

        [ObservableProperty]
        private string _reminderBubbleText = string.Empty;

        public PetViewModel(
            IPetBehaviorService behaviorService,
            IReminderService reminderService,
            IServiceProvider serviceProvider)
        {
            _behaviorService = behaviorService;
            _reminderService = reminderService;
            _serviceProvider = serviceProvider;

            _behaviorService.Start();
            _reminderService.Start();

            _reminderService.ReminderTriggered += OnReminderTriggered;
        }

        private void OnReminderTriggered(object? sender, ReminderItem reminder)
        {
            ReminderBubbleText = reminder.Note;
            IsBubbleVisible = true;

            // Auto-hide the chat bubble after 10 seconds
            var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(10) };
            timer.Tick += (s, args) =>
            {
                IsBubbleVisible = false;
                timer.Stop();
            };
            timer.Start();
        }

        [RelayCommand]
        private void DragStarted()
        {
            _behaviorService.SetDragged(true);
        }

        [RelayCommand]
        private void DragEnded()
        {
            _behaviorService.SetDragged(false);
        }

        [RelayCommand]
        private void BellyDoubleClicked()
        {
            try
            {
                var settingsWindow = _serviceProvider.GetRequiredService<SettingsWindow>();
                settingsWindow.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to open settings: {ex.Message}");
            }
        }

        [RelayCommand]
        private void HeadDoubleClicked()
        {
            _behaviorService.TriggerReaction();
        }

        [RelayCommand]
        private void CloseBubble()
        {
            IsBubbleVisible = false;
        }

        [RelayCommand]
        private void Exit()
        {
            _behaviorService.Stop();
            _reminderService.Stop();
            Application.Current.Shutdown();
        }
    }
}
