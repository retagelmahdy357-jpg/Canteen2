using Canteen2.Models;
using Canteen2.Repo.IRepo;
using Microsoft.EntityFrameworkCore;

namespace Canteen2.Repo
{
    public class FoodItemRepo : IFoodItem
    {
        private readonly AppDbContext _repo;

        public FoodItemRepo(AppDbContext repo)
        {
            _repo = repo;
        }
        public void Add(FoodItem foodItem)
        {
            _repo.Add(foodItem);
            _repo.SaveChanges();
        }

        public void Delete(int id)
        {
            var d = GetById(id);
            _repo.Remove(d);
            _repo.SaveChanges();
        }

        public List<FoodItem> GetAll()
        {
            return _repo.FoodItems.Include(x=>x.User).ToList();
        }

        public FoodItem GetById(int id)
        {
            return _repo.FoodItems.Find(id);
        }

        public void Update(FoodItem foodItem)
        {
            _repo.Update(foodItem);
            _repo.SaveChanges();
        }
    }
}
