using Canteen2.Models;
using Canteen2.Repo.IRepo;
using Canteen2.VeiwModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Canteen2.Controllers
{
    public class StaffController : Controller
    {
        private readonly IStaff _repo;
        private readonly IUser _use;

        public StaffController(IStaff repo,IUser use)
        {
             _repo=repo;
            _use=use;
        }
        // GET: StaffController
        public ActionResult Index()
        {
            return View(_repo.GetAll());
        }

        // GET: StaffController/Details/5
        public ActionResult Details(int id)
        {
            return View(_repo.GetById(id));
        }

        // GET: StaffController/Create
        public ActionResult Create()
        {
            StaffVM vM = new StaffVM()
            {
                users = _use.GetAll().Where(x => x.Role == "Admin").ToList(),
            };
            return View(vM);
        }

        // POST: StaffController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(StaffVM vM)
        {
            Staff staff = new Staff()
            {
                StaffName = vM.StaffName,
                JobTitle = vM.JobTitle,
                Phone = vM.Phone,
                Statue = vM.Statue,
                UserId = vM.UserId,
                StaffId = vM.StaffId,

            };
           
                _repo.Add(staff);
            
                return RedirectToAction("Index");
            
        }

        // GET: StaffController/Edit/5
        public ActionResult Edit(int id)
        {
            var s = _repo.GetById(id);
            if (s == null)
            {
                return NotFound();
            }
            StaffVM vm = new StaffVM()
            {
                StaffId = s.StaffId,
                StaffName = s.StaffName,
                JobTitle = s.JobTitle,
                Phone = s.Phone,
                Statue = s.Statue,
                UserId = s.UserId,
                users = _use.GetAll()
            };
            return View(vm);
        }

        // POST: StaffController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, StaffVM vM)
        {
            Staff staff = new Staff()
            {
                StaffName = vM.StaffName,
                JobTitle = vM.JobTitle,
                Phone = vM.Phone,
                Statue = vM.Statue,
                UserId = vM.UserId,
                StaffId = vM.StaffId,

            };
            
                _repo.Update(staff);
            
                return RedirectToAction("Index");
            
        }

        // GET: StaffController/Delete/5
        public ActionResult Delete(int id)
        {
            _repo.Delete(id);
            return RedirectToAction("Index");
        }

        // POST: StaffController/Delete/5
       
    }
}
