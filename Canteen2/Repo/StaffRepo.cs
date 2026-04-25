using Canteen2.Models;
using Canteen2.Repo.IRepo;
using Microsoft.EntityFrameworkCore;

namespace Canteen2.Repo
{
    public class StaffRepo : IStaff
    {
        private readonly AppDbContext _repo;

        public StaffRepo(AppDbContext repo)
        {
            _repo = repo;
        }
        public void Add(Staff staff)
        {
            _repo.Add(staff);
            _repo.SaveChanges();
        }

        public void Delete(int id)
        {
            var d = GetById(id);
            _repo.Remove(d);
            _repo.SaveChanges();
        }

        public List<Staff> GetAll()
        {
            return _repo.Staffs.Include(x => x.User).ToList();
        }

        public Staff GetById(int id)
        {
            return _repo.Staffs.Find(id);
        }

        public void Update(Staff staff)
        {
            _repo.Update(staff);
            _repo.SaveChanges();
        }
    }
}
