using System;
using System.Windows;
using System.Windows.Input;
using LittleGreenMan.DesktopPartner.ViewModels;

namespace LittleGreenMan.DesktopPartner.Views
{
    public partial class PetWindow : Window
    {
        public PetWindow(PetViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }

        private void OnWindowMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
            {
                var viewModel = DataContext as PetViewModel;
                viewModel?.DragStartedCommand.Execute(null);

                try
                {
                    DragMove();
                }
                catch (InvalidOperationException)
                {
                }

                viewModel?.DragEndedCommand.Execute(null);
            }
        }

        private void OnHeadMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2 && e.ChangedButton == MouseButton.Left)
            {
                var viewModel = DataContext as PetViewModel;
                viewModel?.HeadDoubleClickedCommand.Execute(null);
                e.Handled = true; // Stops event bubbling so DragMove isn't initiated
            }
        }

        private void OnBellyMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount == 2 && e.ChangedButton == MouseButton.Left)
            {
                var viewModel = DataContext as PetViewModel;
                viewModel?.BellyDoubleClickedCommand.Execute(null);
                e.Handled = true; // Stops event bubbling so DragMove isn't initiated
            }
        }

        private void OnBubbleMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
            {
                var viewModel = DataContext as PetViewModel;
                viewModel?.CloseBubbleCommand.Execute(null);
                e.Handled = true; // Stops event bubbling so DragMove isn't initiated
            }
        }
    }
}
