using LittleGreenMan.DesktopPartner.Models;

namespace LittleGreenMan.DesktopPartner.Services
{
    public interface IPetBehaviorService
    {
        PetState PetState { get; }
        void Start();
        void Stop();
        void SetDragged(bool isDragged);
        void SetPosition(double x, double y);
        void TriggerReaction();
    }
}
