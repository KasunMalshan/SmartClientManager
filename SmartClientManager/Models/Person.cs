using System;

namespace SmartClientManager.Models
{
    /// <summary>
    /// Abstract base class representing a person in the system (user or client).
    /// Demonstrates abstraction and shared encapsulation for identifiers and names.
    /// </summary>
    public abstract class Person
    {
        private string _id = string.Empty;
        private string _name = string.Empty;

        protected Person()
        {
        }

        protected Person(string id, string name)
        {
            Id = id;
            Name = name;
        }

        /// <summary>
        /// Unique identifier for the person.
        /// </summary>
        public string Id
        {
            get => _id;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Identifier cannot be empty.", nameof(value));
                }

                _id = value.Trim();
            }
        }

        /// <summary>
        /// Full name of the person.
        /// </summary>
        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Name cannot be empty.", nameof(value));
                }

                _name = value.Trim();
            }
        }

        /// <summary>
        /// Returns a formatted summary describing this entity. Overridden by derived classes.
        /// </summary>
        public abstract string GetSummary();
    }
}
