using System;
using SmartClientManager.Helpers;

namespace SmartClientManager.Models
{
    /// <summary>
    /// Represents a registered client record in Smart Client Manager.
    /// Inherits shared identity properties from <see cref="Person"/> and encapsulates validated contact fields.
    /// </summary>
    public class Client : Person
    {
        private string _address = string.Empty;
        private string _phoneNumber = string.Empty;
        private string _email = string.Empty;

        public Client()
        {
            RegisteredAt = DateTime.Now;
            UpdatedAt = RegisteredAt;
        }

        public Client(
            string clientId,
            string clientName,
            string address,
            string phoneNumber,
            string email,
            ProductCategory category,
            DateTime? registeredAt = null,
            DateTime? updatedAt = null)
        {
            ClientId = clientId;
            ClientName = clientName;
            Address = address;
            PhoneNumber = phoneNumber;
            Email = email;
            Category = category;
            RegisteredAt = registeredAt ?? DateTime.Now;
            UpdatedAt = updatedAt ?? RegisteredAt;
        }

        /// <summary>
        /// Unique Client ID (backed by <see cref="Person.Id"/>).
        /// </summary>
        public string ClientId
        {
            get => Id;
            set
            {
                if (!ValidationHelper.IsValidClientId(value))
                {
                    throw new ArgumentException(
                        "Client ID must be 3 to 20 characters and contain only letters, digits, hyphens, or underscores.",
                        nameof(value));
                }

                Id = value.Trim().ToUpperInvariant();
            }
        }

        /// <summary>
        /// Client's full name or company name (backed by <see cref="Person.Name"/>).
        /// </summary>
        public string ClientName
        {
            get => Name;
            set
            {
                if (!ValidationHelper.IsValidName(value))
                {
                    throw new ArgumentException("Client Name must be between 2 and 100 characters.", nameof(value));
                }

                Name = value.Trim();
            }
        }

        /// <summary>
        /// Client physical or mailing address.
        /// </summary>
        public string Address
        {
            get => _address;
            set
            {
                if (!ValidationHelper.IsValidAddress(value))
                {
                    throw new ArgumentException("Address must be between 5 and 250 characters.", nameof(value));
                }

                _address = value.Trim();
            }
        }

        /// <summary>
        /// Client contact phone number.
        /// </summary>
        public string PhoneNumber
        {
            get => _phoneNumber;
            set
            {
                if (!ValidationHelper.IsValidPhoneNumber(value))
                {
                    throw new ArgumentException("Phone number must contain 7 to 15 digits.", nameof(value));
                }

                _phoneNumber = value.Trim();
            }
        }

        /// <summary>
        /// Client contact email address.
        /// </summary>
        public string Email
        {
            get => _email;
            set
            {
                if (!ValidationHelper.IsValidEmail(value))
                {
                    throw new ArgumentException("Please provide a valid email address (e.g., name@example.com).", nameof(value));
                }

                _email = value.Trim();
            }
        }

        /// <summary>
        /// Selected product category for this client.
        /// </summary>
        public ProductCategory Category { get; set; }

        /// <summary>
        /// Friendly display string of <see cref="Category"/> for DataGridView binding and printing.
        /// </summary>
        public string CategoryDisplay => Category.ToDisplayName();

        /// <summary>
        /// Timestamp when the client record was originally registered.
        /// </summary>
        public DateTime RegisteredAt { get; set; }

        /// <summary>
        /// Timestamp when the client record was last updated.
        /// </summary>
        public DateTime UpdatedAt { get; set; }

        /// <summary>
        /// Creates a shallow copy of the client record so callers cannot mutate internal storage directly.
        /// </summary>
        public Client Clone()
        {
            return new Client(
                ClientId,
                ClientName,
                Address,
                PhoneNumber,
                Email,
                Category,
                RegisteredAt,
                UpdatedAt);
        }

        /// <inheritdoc />
        public override string GetSummary()
        {
            return $"{ClientId} - {ClientName} ({CategoryDisplay})";
        }
    }
}
