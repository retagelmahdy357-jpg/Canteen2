using Canteen2.Models;

namespace Canteen2.Repo.IRepo
{
    public interface IStaff
    {
        List<Staff> GetAll();
        Staff GetById(int id);
        void Add(Staff staff);
        void Update(Staff staff);
        void Delete(int id);
    }
}
