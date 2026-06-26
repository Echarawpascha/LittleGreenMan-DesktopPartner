using System;
using System.Windows;
using System.Windows.Threading;
using LittleGreenMan.DesktopPartner.Models;

namespace LittleGreenMan.DesktopPartner.Services
{
    public class PetBehaviorService : IPetBehaviorService
    {
        private const double PetWidth = 128;
        private const double PetHeight = 128;
        private const double Speed = 2;
        private const double Gravity = 8;
        private const int TickIntervalMs = 40; // ~25 FPS

        private readonly DispatcherTimer _timer;
        private readonly Random _random;
        private int _ticksInCurrentState;

        public PetState PetState { get; }

        public PetBehaviorService()
        {
            PetState = new PetState();
            _random = new Random();
            
            // Set initial position: bottom-center of work area
            double screenWidth = SystemParameters.PrimaryScreenWidth;
            double targetY = SystemParameters.WorkArea.Bottom - PetHeight;
            PetState.X = (screenWidth - PetWidth) / 2;
            PetState.Y = targetY;
            PetState.BehaviorState = PetBehaviorState.Idle;

            _timer = new DispatcherTimer(DispatcherPriority.Background)
            {
                Interval = TimeSpan.FromMilliseconds(TickIntervalMs)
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

        public void SetDragged(bool isDragged)
        {
            if (isDragged)
            {
                PetState.BehaviorState = PetBehaviorState.Dragged;
            }
            else
            {
                // On release, check if we need to fall to the floor
                double targetY = SystemParameters.WorkArea.Bottom - PetHeight;
                if (PetState.Y < targetY)
                {
                    PetState.BehaviorState = PetBehaviorState.Falling;
                }
                else
                {
                    PetState.Y = targetY;
                    PetState.BehaviorState = PetBehaviorState.Idle;
                }
            }
        }

        public void SetPosition(double x, double y)
        {
            PetState.X = x;
            PetState.Y = y;
        }

        public void TriggerReaction()
        {
            if (PetState.BehaviorState != PetBehaviorState.Dragged)
            {
                PetState.BehaviorState = PetBehaviorState.Reacting;
                _ticksInCurrentState = 25; // 25 ticks is about 1 second of reaction time
            }
        }

        private void OnTick(object? sender, EventArgs e)
        {
            if (PetState.BehaviorState == PetBehaviorState.Dragged)
            {
                return;
            }

            double screenWidth = SystemParameters.PrimaryScreenWidth;
            double targetY = SystemParameters.WorkArea.Bottom - PetHeight;

            if (PetState.BehaviorState == PetBehaviorState.Reacting)
            {
                _ticksInCurrentState--;
                if (_ticksInCurrentState <= 0)
                {
                    PetState.BehaviorState = PetBehaviorState.Idle;
                    _ticksInCurrentState = _random.Next(40, 100);
                }
                return;
            }

            if (PetState.BehaviorState == PetBehaviorState.Falling)
            {
                double nextY = PetState.Y + Gravity;
                if (nextY >= targetY)
                {
                    PetState.Y = targetY;
                    PetState.BehaviorState = PetBehaviorState.Idle;
                    _ticksInCurrentState = _random.Next(40, 100);
                }
                else
                {
                    PetState.Y = nextY;
                }
                return;
            }

            // Decrement duration in current state
            _ticksInCurrentState--;

            // Determine if we need to switch state
            if (_ticksInCurrentState <= 0)
            {
                SelectNewState();
            }

            // Apply movement logic based on state
            if (PetState.BehaviorState == PetBehaviorState.WalkingLeft)
            {
                double nextX = PetState.X - Speed;
                if (nextX <= 0)
                {
                    PetState.X = 0;
                    PetState.BehaviorState = PetBehaviorState.WalkingRight;
                    _ticksInCurrentState = _random.Next(40, 100);
                }
                else
                {
                    PetState.X = nextX;
                }
            }
            else if (PetState.BehaviorState == PetBehaviorState.WalkingRight)
            {
                double nextX = PetState.X + Speed;
                double maxConstraint = screenWidth - PetWidth;
                if (nextX >= maxConstraint)
                {
                    PetState.X = maxConstraint;
                    PetState.BehaviorState = PetBehaviorState.WalkingLeft;
                    _ticksInCurrentState = _random.Next(40, 100);
                }
                else
                {
                    PetState.X = nextX;
                }
            }
        }

        private void SelectNewState()
        {
            int choice = _random.Next(0, 10);
            if (choice < 4) // 40% chance Idle
            {
                PetState.BehaviorState = PetBehaviorState.Idle;
                _ticksInCurrentState = _random.Next(30, 80);
            }
            else if (choice < 7) // 30% chance WalkingLeft
            {
                PetState.BehaviorState = PetBehaviorState.WalkingLeft;
                _ticksInCurrentState = _random.Next(40, 100);
            }
            else // 30% chance WalkingRight
            {
                PetState.BehaviorState = PetBehaviorState.WalkingRight;
                _ticksInCurrentState = _random.Next(40, 100);
            }
        }
    }
}
