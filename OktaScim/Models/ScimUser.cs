using System.Xml.Linq;

namespace OktaScim.Models
{
    public class ScimUser
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string UserName { get; set; } = default!;
        public bool Active { get; set; } = true;

        public Name Name { get; set; } = new();
        public List<Email> Emails { get; set; } = new();
    }
}
