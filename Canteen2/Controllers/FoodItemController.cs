using Canteen2.Models;
using Canteen2.Repo.IRepo;
using Canteen2.VeiwModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Canteen2.Controllers
{
    public class FoodItemController : Controller
    {
        private readonly IFoodItem _repo;
        private readonly IUser _use;

        public FoodItemController(IFoodItem repo,IUser use)
        {
            _repo=repo;
            _use=use;
             
        }
        // GET: FoodItemController
        public ActionResult Index()
        {
            return View(_repo.GetAll());
        }

        // GET: FoodItemController/Details/5
        public ActionResult Details(int id)
        {
            return View(_repo.GetById(id));
        }

        // GET: FoodItemController/Create
        public ActionResult Create()
        {
            FoodItemVM vM = new FoodItemVM()
            {
                users = _use.GetAll().ToList(),
            };
            return View(vM);
        }

        // POST: FoodItemController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(FoodItemVM vM)
        {
            FoodItem food = new FoodItem()
            {

                FoodItemId = vM.FoodItemId,
                Name = vM.Name,
                Category = vM.Category,
                Price = vM.Price,
                UserId = vM.UserId,

            };
               _repo.Add(food);
            
                return RedirectToAction("Index");
            
        }

        // GET: FoodItemController/Edit/5
        public ActionResult Edit(int id)
        {
            var s = _repo.GetById(id);
            if (s == null)
            {
                return NotFound();
            }
            FoodItemVM vm = new FoodItemVM()
            {
                FoodItemId = s.FoodItemId,
                Name = s.Name,
                Category = s.Category,
                Price = s.Price,
                UserId = s.UserId,
                users = _use.GetAll()

            };
            return View(vm);
        }

        // POST: FoodItemController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, FoodItemVM vM)
        {
            FoodItem food = new FoodItem()
            {
                
                FoodItemId = vM.FoodItemId,
                Name = vM.Name,
                Category = vM.Category,
                Price = vM.Price,
                UserId= vM.UserId,

            };
            
                _repo.Update(food);
            
                return RedirectToAction("Index");
            
        }

        // GET: FoodItemController/Delete/5
        public ActionResult Delete(int id)
        {
            _repo.Delete(id);
            return RedirectToAction("Index");
        }

        // POST: FoodItemController/Delete/5
        
    }
}
