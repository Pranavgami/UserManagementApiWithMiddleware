using UserManagementApiWithMiddleware.Models;

namespace UserManagementApiWithMiddleware.Data
{
    public class UserRepository
    {
        private static List<User> users = new List<User>();
        private static int nextId = 1;

        public List<User> GetAll() => users;

        public User GetById(int id) =>
            users.FirstOrDefault(u => u.Id == id);

        public User Create(User user)
        {
            user.Id = nextId++;
            users.Add(user);
            return user;
        }

        public bool Update(int id, User updatedUser)
        {
            var user = GetById(id);
            if (user == null) return false;

            user.Name = updatedUser.Name;
            user.Email = updatedUser.Email;
            user.Age = updatedUser.Age;
            return true;
        }

        public bool Delete(int id)
        {
            var user = GetById(id);
            if (user == null) return false;

            users.Remove(user);
            return true;
        }
    }
}