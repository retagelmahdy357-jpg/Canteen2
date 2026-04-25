using Canteen2.Models;

namespace Canteen2.Repo.IRepo
{
    public interface IOrder
    {
        List<Order> GetAll();
        Order GetById(int id);
        void Add(Order order);
        void Update(Order order);
        void Delete(int id);
        List<Order> Search(string? statue);
    }
}
