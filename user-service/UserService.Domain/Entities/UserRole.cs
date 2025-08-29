using System.ComponentModel.DataAnnotations.Schema;
using UserService.Domain.Primitives;

namespace UserService.Domain.Entities
{
    public class UserRole : Entity
    {
        public Guid UserId { get; set; }
        public Guid RoleId { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }

        [ForeignKey("RoleId")]
        public Role Role { get; set; }
    }
}
