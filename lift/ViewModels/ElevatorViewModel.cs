using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;

namespace lift.ViewModels
{
    public class ElevatorViewModel : ViewModelBase
    {
        private int _currentFloor = 0;
        private string _message = "";

        public int CurrentFloor
        {
            get { return _currentFloor; }
            set { _currentFloor = value; OnPropertyChanged(nameof(CurrentFloor)); OnPropertyChanged(nameof(FloorName)); OnPropertyChanged(nameof(StatusText)); }
        }
        public string Message
        {
            get { return _message; }
            set { _message = value; OnPropertyChanged(nameof(Message)); OnPropertyChanged(nameof(StatusText)); }
        }
        public void MoveUp()
        {
            if (!IsReadyToMove())
            {
                return;
            }
            if (CurrentFloor < 5)
            {
                TravelTo(CurrentFloor + 1);
            }
            else
            {
                Message = "Elevator is already at the top floor.";
            }
        }
        public void MoveDown()
        {
            if (!IsReadyToMove())
            {
                return;
            }
            else
            {
                if (CurrentFloor > 0)
                {
                    TravelTo(CurrentFloor - 1);
                }
                else
                {
                    Message = "Elevator is already at the ground floor.";
                }
            }
        }
        public RelayCommand UpCommand { get; }
        public RelayCommand DownCommand { get; }

        public string FloorName
        {
            get
            {
                if (CurrentFloor == 0)
                {
                    return "Ground Floor";
                }
                else if (CurrentFloor == 1)
                {
                    return "Floor 1";
                }
                else if (CurrentFloor == 2)
                {
                    return "Floor 2";
                }
                else if (CurrentFloor == 3)
                {
                    return "Floor 3";
                }
                else if (CurrentFloor == 4)
                {
                    return "Floor 4";
                }
                else if (CurrentFloor == 5)
                {
                    return "Top Floor";
                }
                else
                {
                    return "Unknown Floor";
                }

            }
        }
        private DoorState _door = DoorState.Closed;
        public DoorState DoorState
        {
            get { return _door; }
            set { _door = value; OnPropertyChanged(nameof(DoorState));}
        }
        public void OpenDoor()
        {
            if (DoorState == DoorState.Closed)
            {
                DoorState = DoorState.Open;
                Message = "";
            }

        }
        public void CloseDoor()
        {
            if (DoorState == DoorState.Open)
            {
                DoorState = DoorState.Closed;
                Message = "";
            }
        }
        public RelayCommand OpenDoorCommand { get; }
        public RelayCommand CloseDoorCommand { get; }

        public ElevatorViewModel()
        {
            UpCommand = new RelayCommand(MoveUp);
            DownCommand = new RelayCommand(MoveDown);
            OpenDoorCommand = new RelayCommand(OpenDoor);
            CloseDoorCommand = new RelayCommand(CloseDoor);
            PassengerInCommand = new RelayCommand(PassengerIn);
            PassengerOutCommand = new RelayCommand(PassengerOut);
            ResetServiceCommand = new RelayCommand(ResetService);
            GoToGroundCommand = new RelayCommand(() => GoToFloor(0));
            GoToTopCommand = new RelayCommand(() => GoToFloor(5));
        }
        private bool IsReadyToMove()
        {   if (IsServiceMode)
            {
                Message = "The Elevator is in service mode.";
                return false;
            }
            if (IsOverloaded)
            {
                Message = "The Elevator is overloaded.";
                return false;
            }
            else
            {
                if (DoorState == DoorState.Open)
                {
                    Message = "Close the door first.";
                    return false;
                }
                else
                {

                    return true;
                }
            }

        }
        private int _passengerCount = 0;
        public int PassengerCount
        {
            get { return _passengerCount; }
            set
            {
                _passengerCount = value; OnPropertyChanged(nameof(PassengerCount));
                OnPropertyChanged(nameof(TotalWeight));
                OnPropertyChanged(nameof(WeightColor));

            }
        }
        public int TotalWeight
        {
            get { return PassengerCount * 75; }
        }
        public bool IsOverloaded
        {
            get
            {
                if (TotalWeight > 400)
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }
        }
        public void PassengerIn()
        {
            if (DoorState == DoorState.Closed)
            {
                Message = "Open the door first.";
            }
            else if (DoorState == DoorState.Open && IsOverloaded)
            {
                Message = "The Elevator is overloaded.";
            }
            else
            {
                PassengerCount++;
                Message = "";
            }
        }
        public void PassengerOut()
        {
            if (DoorState == DoorState.Closed)
            {
                Message = "Open the door first.";
            }
            else if (DoorState == DoorState.Closed && PassengerCount == 0)
            {
                Message = "The Elevator is empty.";
            }
            else
            {
                PassengerCount--;
                Message = "";
            }
        }
        public RelayCommand PassengerInCommand { get; }
        public RelayCommand PassengerOutCommand { get; }
        public string WeightColor { get { return IsOverloaded ? "Red" : "Black"; } }

        private bool _isServiceMode = false;
        public bool IsServiceMode
        {
            get { return _isServiceMode; }
            set { _isServiceMode = value; OnPropertyChanged(nameof(IsServiceMode)); Message = ""; OnPropertyChanged(nameof(StatusText)); }
        }
        public string StatusText { get
            {
                if (IsServiceMode)
                {
                    return "Out of Service";
                }
                else if (IsOverloaded)
                {
                    return "Overloaded";
                }
                else if (DoorState == DoorState.Open)
                {
                    return "Door Open";
                }
                else
                {
                    return $"Ready: {FloorName}";
                }
            }
        }
        private int _floorsTraveled = 0;
        public int FloorsTraveled
        {
            get { return _floorsTraveled; }
            set { _floorsTraveled = value; OnPropertyChanged(nameof(FloorsTraveled)); }
        }
        private void TravelTo(int floor)
        {
            if (IsReadyToMove())
            {
                FloorsTraveled += Math.Abs(floor - CurrentFloor);
                CurrentFloor = floor;
                Message = "";
            }
            if(FloorsTraveled >= 20)
            {
                IsServiceMode = true;
                Message = "Maintenance required.";
            }
        }
        public void ResetService()
        {
            IsServiceMode = false;
            FloorsTraveled = 0;
            
        }
        public RelayCommand ResetServiceCommand { get; }
        public void GoToFloor(int floor)
        {
            if(IsReadyToMove()== false)
            {
                return;
            }
            if (CurrentFloor == floor)
            {
                Message = "The elevator is already on this floor.";
                
            }
            else
            {
             TravelTo(floor);
            }
           

               
        }
        public RelayCommand GoToGroundCommand { get; } 
        public RelayCommand GoToTopCommand { get; }
    }
}   

