using OktaScim.Models;

namespace OktaScim.Services
{
    public class UserStore
    {
        private readonly List<ScimUser> _users = new();

        public IEnumerable<ScimUser> GetAll() => _users;
        public ScimUser? Get(string id) => _users.FirstOrDefault(x => x.Id == id);

        public ScimUser Add(ScimUser user)
        {
            _users.Add(user);
            return user;
        }

        public ScimUser Update(ScimUser user)
        {
            var existing = Get(user.Id);
            if (existing != null)
            {
                existing.UserName = user.UserName;
                existing.Active = user.Active;
                existing.Name = user.Name;
                existing.Emails = user.Emails;
            }
            return user;
        }

        public void Deactivate(string id)
        {
            var user = Get(id);
            if (user != null)
                user.Active = false;
        }
    }
}
