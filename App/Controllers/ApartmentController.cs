using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;

namespace App.Controllers
{
    public class ApartmentController : Controller
    {
        private readonly ModelContainer db = new ModelContainer();

        ~ApartmentController() 
        {
            db.Dispose();
        }
        public ActionResult Index()
        {
            return View(db.Apartments);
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

            var apartment = db.Apartments
                .Include(a => a.UploadedFiles)
                .Include(a => a.Owner)
                .SingleOrDefault(a => a.IDApartment == id);

            if (apartment == null)
            {
                return HttpNotFound();
            }

            return View(apartment);
        }

        public ActionResult Create()
        {
            ViewBag.Owners = db.Owners;
            return View();
        }

        [HttpPost]
        public ActionResult Create(Apartment apartment, IEnumerable<HttpPostedFileBase> files)
        {
            if (ModelState.IsValid)
            {
                apartment.UploadedFiles = new List<UploadedFile>();
                AddFiles(apartment, files);
                db.Apartments.Add(apartment);
                db.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            return View(apartment);
        }

        public ActionResult Edit(int? id)
        {
            ViewBag.Owners = db.Owners;
            return CommonAction(id);
        }

        [HttpPost]
        public ActionResult Edit(int id, IEnumerable<HttpPostedFileBase> files)
        {
            var apartment = db.Apartments.Find(id);

            if (TryUpdateModel(
                apartment,
                "",
                new string[] 
                { 
                    nameof(Apartment.Address),   
                    nameof(Apartment.City),   
                    nameof(Apartment.Contact)   
                }))
            {
                AddFiles(apartment, files);

                db.Entry(apartment).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            return View(apartment);
        }

        private void AddFiles(Apartment apartment, IEnumerable<HttpPostedFileBase> files)
        {
            foreach (var file in files)
            {
                if (file != null && file.ContentLength > 0)
                {
                    var picture = new UploadedFile
                    {
                        ContentType = file.ContentType,
                        Name = file.FileName
                    };
                    using (var reader = new System.IO.BinaryReader(file.InputStream))
                    {
                        picture.Content = reader.ReadBytes(file.ContentLength);
                    }
                    apartment.UploadedFiles.Add(picture);
                }
            }
        }

        public ActionResult Delete(int? id)
        {
            return CommonAction(id);
        }

        [HttpPost]
        public ActionResult Delete(int id)
        {
            db.UploadedFiles
                .RemoveRange(db.UploadedFiles
                .Where(f => f.ApartmentIDApartment == id));

            db.Apartments
                .Remove(db.Apartments.Find(id));

            db.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
}
