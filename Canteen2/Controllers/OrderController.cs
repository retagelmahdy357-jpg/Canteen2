using Canteen2.Models;
using Canteen2.Repo.IRepo;
using Canteen2.VeiwModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Canteen2.Controllers
{
    public class OrderController : Controller
    {
        private readonly IOrder _repo;
        private readonly IUser _use;
        private readonly IStaff _stf;
        private readonly IFoodItem _fod;

        public OrderController(IOrder repo,IUser use,IStaff stf,IFoodItem fod)
        {
             _repo=repo;
            _use=use;
            _stf=stf;
            _fod=fod;
        }
        // GET: OrderController
        public ActionResult Index(string? statue)
        {
            
             return View(_repo.Search(statue));
        }

        // GET: OrderController/Details/5
        public ActionResult Details(int id)
        {
            return View(_repo.GetById(id));
        }

        // GET: OrderController/Create
        public ActionResult Create()
        {
            OrderVM vM = new OrderVM()
            {

                users = _use.GetAll().ToList(),
                staffs=_stf.GetAll().ToList(),
                foodItems = _fod.GetAll().ToList(),
            };
            return View(vM);
        }

        // POST: OrderController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(OrderVM vM)
        {
           
            Order ord = new Order()
            { 
                OrderDate=vM.OrderDate,
     
                Statue = vM.Statue,
                TotalPrice = vM.TotalPrice,
                UserId = vM.UserId,
                StaffId = vM.StaffId,
                FoodItemId  = vM.FoodItemId,

            };   
                _repo.Add(ord);     
            return RedirectToAction("Index");           
        }

        // GET: OrderController/Edit/5
        public ActionResult Edit(int id)
        {
            var s = _repo.GetById(id);
            if (s == null)
            {
                return NotFound();
            }
            OrderVM vm = new OrderVM()
            {
                OrderDate= s.OrderDate,
                OrderId = s.OrderId,
                Statue = s.Statue,
                TotalPrice = s.TotalPrice,
                UserId = s.UserId,
                StaffId= s.StaffId,
                FoodItemId= s.FoodItemId,
                users=_use.GetAll(),
                staffs=_stf.GetAll(),
                foodItems=_fod.GetAll(),

            };
            return View(vm);
        }

        // POST: OrderController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, Order vM)
        {
            
            Order ord = new Order()
            {
                OrderDate= vM.OrderDate,
                
                OrderId = vM.OrderId,
                Statue = vM.Statue,
                TotalPrice = vM.TotalPrice,
                UserId = vM.UserId,
                StaffId = vM.StaffId,
                FoodItemId = vM.FoodItemId,

            };
          
            
                _repo.Update(ord);
            
            
            
                return RedirectToAction("Index");
            
        }

        // GET: OrderController/Delete/5
        public ActionResult Delete(int id)
        {
            _repo.Delete(id);
            return RedirectToAction("Index");
           
        }

        // POST: OrderController/Delete/5
        
    }
}
