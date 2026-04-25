using Canteen2.Models;

namespace Canteen2.Repo.IRepo
{
    public interface IFoodItem
    {
        List<FoodItem> GetAll();
        FoodItem GetById(int id);
        void Add(FoodItem foodItem);
        void Update(FoodItem foodItem);
        void Delete(int id);
    }
}
