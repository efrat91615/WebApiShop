using Repositories;
using Entities;
using System.Text.Json;
namespace Services
{
     
    public class UserService
    {
        UesrRepository repository= new UesrRepository();
        PasswordService pass = new PasswordService();
        public User GetUserById(int id)
        {
            return repository.GetUserById(id);
        }
        public User AddUser(User user)
        {
            if (pass.CheckPassword(user.Password).Level < 3)
                return null;
            return repository.AddUser(user);
        }
        public User Login(User user)
        {
            return repository.Login(user);
        }
        public void UpdateUser(int id, User user)
        {
            repository.UpdateUser(id,user);
        }
    }
}
