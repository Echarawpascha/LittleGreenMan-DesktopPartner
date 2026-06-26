using System;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using LittleGreenMan.DesktopPartner.Services;
using LittleGreenMan.DesktopPartner.ViewModels;
using LittleGreenMan.DesktopPartner.Views;

namespace LittleGreenMan.DesktopPartner
{
    public partial class App : Application
    {
        private readonly IServiceProvider _serviceProvider;

        public App()
        {
            var serviceCollection = new ServiceCollection();
            ConfigureServices(serviceCollection);
            _serviceProvider = serviceCollection.BuildServiceProvider();
        }

        private void ConfigureServices(IServiceCollection services)
        {
            // Services
            services.AddSingleton<IPetBehaviorService, PetBehaviorService>();
            services.AddSingleton<IReminderService, ReminderService>();

            // ViewModels
            services.AddTransient<PetViewModel>();
            services.AddTransient<SettingsViewModel>();

            // Views
            services.AddTransient<PetWindow>();
            services.AddTransient<SettingsWindow>();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var petWindow = _serviceProvider.GetRequiredService<PetWindow>();
            petWindow.Show();
        }
    }
}
