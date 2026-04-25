using Canteen2.Models;

namespace Canteen2.Repo.IRepo
{
    public interface IUser
    {
        List<User> GetAll();
        User GetById(int id);
        void Add(User user);
        void Update(User user);
        void Delete(int id);

    }
}
