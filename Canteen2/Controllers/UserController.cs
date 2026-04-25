using Canteen2.Models;
using Canteen2.Repo.IRepo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Canteen2.Controllers
{
    public class UserController : Controller
    {
        private readonly IUser _repo;

        public UserController(IUser repo)
        {
             _repo=repo;
        }
        // GET: UserController
        public ActionResult Index()
        {
             return View(_repo.GetAll());
        }

        // GET: UserController/Details/5
        public ActionResult Details(int id)
        {
            return View(_repo.GetById(id));
        }

        // GET: UserController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: UserController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(User user)
        {
            
                _repo.Add(user);
            
                return RedirectToAction("Index");
            

        }

        // GET: UserController/Edit/5
        public ActionResult Edit(int id)
        {
            return View(_repo.GetById(id));
        }

        // POST: UserController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id,User user)
        {
            
            
                _repo.Update(user);
            
                return RedirectToAction("Index");
            
        }

        // GET: UserController/Delete/5
        public ActionResult Delete(int id)
        {
           _repo.Delete(id);
            return RedirectToAction("Index");
        }

        // POST: UserController/Delete/5
       
    }
}
