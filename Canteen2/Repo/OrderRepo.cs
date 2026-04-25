using Canteen2.Models;
using Canteen2.Repo.IRepo;
using Microsoft.EntityFrameworkCore;

namespace Canteen2.Repo
{
    public class OrderRepo : IOrder
    {
        private readonly AppDbContext _repo;

        public OrderRepo(AppDbContext repo)
        {
            _repo = repo;
        }
        public void Add(Order order)
        {
            _repo.Add(order);
            _repo.SaveChanges();
        }

        public void Delete(int id)
        {
            var d = GetById(id);
            _repo.Remove(d);
            _repo.SaveChanges();
        }

        public List<Order> GetAll()
        {
            return _repo.OrderItems.Include(x=>x.User).Include(x=>x.Staff).Include(x=>x.FoodItem).ToList();
        }

        public Order GetById(int id)
        {
            return _repo.OrderItems.Find(id);
        }

        public List<Order> Search(string? statue)
        {
            var s = _repo.OrderItems.ToList();
            if (statue != null)
            {
                s=_repo.OrderItems.Where(x=>x.Statue==statue).ToList();
            }
            return s;
        }

        public void Update(Order order)
        {
            _repo.Update(order);
            _repo.SaveChanges();
        }
    }
}
