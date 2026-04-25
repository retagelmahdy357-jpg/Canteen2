using Canteen2.Models;
using Canteen2.Repo.IRepo;

namespace Canteen2.Repo
{
    public class UserRepo : IUser
    {
        private readonly AppDbContext _repo;

        public UserRepo(AppDbContext repo)
        {
             _repo=repo;
        }
        public void Add(User user)
        {
            _repo.Add(user);
            _repo.SaveChanges();
        }

        public void Delete(int id)
        {
           var d=GetById(id);
            _repo.Remove(d);
            _repo.SaveChanges();
        }

        public List<User> GetAll()
        {
           return _repo.Users.ToList();
        }

        public User GetById(int id)
        {
            return _repo.Users.Find(id);
        }

        public void Update(User user)
        {
            _repo.Update(user);
            _repo.SaveChanges();
        }
    }
}
