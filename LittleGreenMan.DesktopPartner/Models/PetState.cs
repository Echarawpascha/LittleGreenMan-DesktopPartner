using CommunityToolkit.Mvvm.ComponentModel;

namespace LittleGreenMan.DesktopPartner.Models
{
    public partial class PetState : ObservableObject
    {
        [ObservableProperty]
        private double _x;

        [ObservableProperty]
        private double _y;

        [ObservableProperty]
        private PetBehaviorState _behaviorState = PetBehaviorState.Idle;
    }
}
