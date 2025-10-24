using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Engine.Models
{
    internal class StateCondition
    {
        public string StateName { get; set; }
        public string StateValue { get; set; }

        // Property to indicate if the location is active
        public bool IsActive { get; set; }

        // Property to store the description of the location's status
        public string Description { get; set; }

        // Method to check if the state matches a given name and value
        public bool MatchesState(string name, string value)
        {
            return StateName.Equals(name, StringComparison.OrdinalIgnoreCase) &&
                   StateValue.Equals(value, StringComparison.OrdinalIgnoreCase);
        }

        // Method to reset the state to default values
        public void ResetState()
        {
            StateName = string.Empty;
            StateValue = string.Empty;
            IsActive = false;
            Description = string.Empty;
        }

        // Method to update the state with new values
        public void UpdateState(string name, string value, bool isActive, string description)
        {
            StateName = name;
            StateValue = value;
            IsActive = isActive;
            Description = description;
        }

        // Method to provide a formatted string representation of the state
        public override string ToString()
        {
            return $"StateName: {StateName}, StateValue: {StateValue}, IsActive: {IsActive}, Description: {Description}";
        }
    }
}
