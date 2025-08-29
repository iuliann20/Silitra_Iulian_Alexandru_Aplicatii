using System.ComponentModel.DataAnnotations.Schema;
using UserService.Domain.Primitives;

namespace UserService.Domain.Entities
{
    public class Address : Entity
    {
        public Guid UserId { get; set; }

        [ForeignKey("UserId")]
        public User User { get; set; }

        public string Street { get; set; }
        public string City { get; set; }
        public string ZipCode { get; set; }
        public string Country { get; set; }
        public bool IsDefault { get; set; }
    }
}
