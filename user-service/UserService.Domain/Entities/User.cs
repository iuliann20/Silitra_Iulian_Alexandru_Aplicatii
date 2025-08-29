using UserService.Domain.Events.User;
using UserService.Domain.Primitives;

namespace UserService.Domain.Entities
{
    public sealed class User : AggregateRoot
    {
        public string Email { get;  set; } = default!;
        public string PasswordHash { get;  set; } = default!;
        public string? FirstName { get;  set; }
        public string? LastName { get;  set; }
        public string? PhoneNumber { get;  set; }
        public DateTime CreatedAt { get;  set; }
        public bool IsActive { get; set; }

        public ICollection<UserRole> UserRoles { get;  set; } = new List<UserRole>();
        public ICollection<Address> Addresses { get;  set; } = new List<Address>();

        public User() { } 

        public User(Guid id, string email, string passwordHash, string? firstName, string? lastName, string? phoneNumber)
            : base(id)
        {
            Email = email.Trim().ToLowerInvariant();
            PasswordHash = passwordHash;
            FirstName = firstName;
            LastName = lastName;
            PhoneNumber = phoneNumber;
            CreatedAt = DateTime.UtcNow;
            IsActive = true;

            RaiseDomainEvent(new UserRegisteredDomainEvent(Id, Email, LastName + " " + FirstName, DateTime.UtcNow));
        }

        public static User Register(string email, string passwordHash, string? firstName, string? lastName, string? phoneNumber)
            => new(Guid.NewGuid(), email, passwordHash, firstName, lastName, phoneNumber);

    }
}
