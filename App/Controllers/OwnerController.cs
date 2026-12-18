using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace App.Controllers
{
    public class OwnerController : Controller
    {
        private ModelContainer _container = new ModelContainer();

        ~OwnerController() 
        {
            _container.Dispose();
        }

        public ActionResult Index()
        {
            return View(_container.Owners);
        }

        public ActionResult Details(int? id)
        {
            return CommonAction(id);
        }

        private ActionResult CommonAction(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
            }
            var owner = _container.Owners.SingleOrDefault(o => o.IDOwner == id);

            if (owner == null)
            {
                return HttpNotFound("No such owner!");
            }

            return View(owner);
        }

        public ActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Add(Owner owner)
        {
            if (ModelState.IsValid)
            {
                _container.Owners.Add(owner);
                _container.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            return View(owner);
        }

        public ActionResult Edit(int? id)
        {
            return CommonAction(id);
        }

        [HttpPost]
        public ActionResult Edit(int id)
        {
            var owner = _container.Owners.Find(id);

            if (TryUpdateModel(
                owner,
                "",
                new string[]
                {
                    nameof(Owner.Name),
                    nameof(Owner.Surname)
                }))
            {
                _container.Entry(owner).State = EntityState.Modified;
                _container.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(owner);
        }

        public ActionResult Delete(int id)
        {
            return CommonAction(id);
        }

        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            _container.Apartments
                .RemoveRange(_container.Apartments
                .Where(a => a.IDApartment == id));

            _container.Owners
                .Remove(_container.Owners
                .Find(id));

            _container
                .SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
}
