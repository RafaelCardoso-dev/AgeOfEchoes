using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Engine.Factories;
using Engine.Models;

namespace Engine.ViewModel
{
    /// <summary>
    /// Represents the main game session, managing the player, world, and current location  
    /// </summary>
    public class GameSession : INotifyPropertyChanged
    {
        /// <summary>
        /// Backing field for the CurrentLocation property  
        /// </summary>
        private Location _currentLocation;

        /// <summary>
        /// The world in which the game takes place  
        /// </summary>
        public World CurrentWorld { get; set; }

        /// <summary>
        /// The player character in the game  
        /// </summary>
        public Player CurrentPlayer { get; set; }

        /// <summary>
        /// The current location of the player in the world  
        /// </summary>
        public Location CurrentLocation
        {
            get { return _currentLocation; }
            set
            {
                // Update the current location and notify property changes  
                _currentLocation = value;

                OnPropertyChanged("CurrentLocation");
                OnPropertyChanged("HasLocationToNorth");
                OnPropertyChanged("HasLocationToEast");
                OnPropertyChanged("HasLocationToWest");
                OnPropertyChanged("HasLocationToSouth");
            }
        }

        #region Properties to check for locations in each direction  

        /// <summary>
        /// Checks if there is a location to the north of the current location  
        /// </summary>
        public bool HasLocationToNorth
        {
            get
            {
                return CurrentWorld.LocationAt(CurrentLocation.XCoordinate, CurrentLocation.YCoordinate + 1) != null;
            }
        }

        /// <summary>
        /// Checks if there is a location to the east of the current location  
        /// </summary>
        public bool HasLocationToEast
        {
            get
            {
                return CurrentWorld.LocationAt(CurrentLocation.XCoordinate + 1, CurrentLocation.YCoordinate) != null;
            }
        }

        /// <summary>
        /// Checks if there is a location to the south of the current location  
        /// </summary>
        public bool HasLocationToSouth
        {
            get
            {
                return CurrentWorld.LocationAt(CurrentLocation.XCoordinate, CurrentLocation.YCoordinate - 1) != null;
            }
        }

        /// <summary>
        /// Checks if there is a location to the west of the current location  
        /// </summary>
        public bool HasLocationToWest
        {
            get
            {
                return CurrentWorld.LocationAt(CurrentLocation.XCoordinate - 1, CurrentLocation.YCoordinate) != null;
            }
        }

        #endregion

        /// <summary>
        /// Constructor to initialize the game session  
        /// </summary>
        public GameSession()
        {
            #region Initialize player data  

            // Create a new player and set default values  
            CurrentPlayer = new Player();
            CurrentPlayer.Name = "Scott";
            CurrentPlayer.CharacterClass = "Fighter";
            CurrentPlayer.HitPoints = 10;
            CurrentPlayer.Gold = 1000000;
            CurrentPlayer.ExperiencePoints = 0;
            CurrentPlayer.Level = 1;

            #endregion

            /// Create the game world using the WorldFactory  
            WorldFactory factory = new WorldFactory();
            CurrentWorld = factory.CreateWorld();

            /// Set the initial location of the player  
            CurrentLocation = CurrentWorld.LocationAt(0, 0);
        }

        #region Movement methods for each direction  

        /// <summary>
        /// Move the player to the location north of the current location  
        /// </summary>
        public void MoveNorth()
        {
            CurrentLocation = CurrentWorld.LocationAt(CurrentLocation.XCoordinate, CurrentLocation.YCoordinate + 1);
        }

        // Move the player to the location east of the current location  
        public void MoveEast()
        {
            CurrentLocation = CurrentWorld.LocationAt(CurrentLocation.XCoordinate + 1, CurrentLocation.YCoordinate);
        }

        // Move the player to the location south of the current location  
        public void MoveSouth()
        {
            CurrentLocation = CurrentWorld.LocationAt(CurrentLocation.XCoordinate, CurrentLocation.YCoordinate - 1);
        }

        // Move the player to the location west of the current location  
        public void MoveWest()
        {
            CurrentLocation = CurrentWorld.LocationAt(CurrentLocation.XCoordinate - 1, CurrentLocation.YCoordinate);
        }

        #endregion

        #region INotifyPropertyChanged Implementation  

        // Event to notify when a property value changes  
        public event PropertyChangedEventHandler PropertyChanged;

        // Method to raise the PropertyChanged event  
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion
    }
}
