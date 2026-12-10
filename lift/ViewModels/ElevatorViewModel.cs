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
            set { _currentFloor = value; OnPropertyChanged(nameof(CurrentFloor)); OnPropertyChanged(nameof(FloorName)); }
        }
        public string Message
        {
            get { return _message; }
            set { _message = value; OnPropertyChanged(nameof(Message)); }
        }
        public void MoveUp()
        {
            if (!IsReadyToMove())
            {
                return;
            }
            if (CurrentFloor < 5)
            {
                CurrentFloor++;
                Message = "";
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
                    CurrentFloor--;
                    Message = "";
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
            set { _door = value; OnPropertyChanged(nameof(DoorState)); }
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
        }
        private bool IsReadyToMove()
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
    }

