using UserService.Domain.Primitives;

namespace UserService.Domain.Entities
{
    public class Role : Entity
    {
        public Role() : base(Guid.NewGuid()) { }
        public string Name { get; set; }

        public ICollection<UserRole> UserRoles { get; set; }
    }
}
