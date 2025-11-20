using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using GMS.Models;

namespace GMS.Controllers
{
    public class GymBranchesController : Controller
    {
        
        private ApplicationDbContext db = new ApplicationDbContext();

       

        public ActionResult Index()
        {
            return View(db.GymBranches.ToList());
        }

       
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            GymBranch gymBranch = db.GymBranches.Find(id);
            if (gymBranch == null)
            {
                return HttpNotFound();
            }
            return View(gymBranch);
        }

      
        public ActionResult Create()
        {
            return View();
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "GymBranchId,BranchName,Address,Phone")] GymBranch gymBranch)
        {
            if (ModelState.IsValid)
            {
                db.GymBranches.Add(gymBranch);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(gymBranch);
        }

      
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            GymBranch gymBranch = db.GymBranches.Find(id);
            if (gymBranch == null)
            {
                return HttpNotFound();
            }
            return View(gymBranch);
        }

     
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "GymBranchId,BranchName,Address,Phone")] GymBranch gymBranch)
        {
            if (ModelState.IsValid)
            {
                db.Entry(gymBranch).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(gymBranch);
        }

        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            GymBranch gymBranch = db.GymBranches.Find(id);
            if (gymBranch == null)
            {
                return HttpNotFound();
            }
            return View(gymBranch);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            GymBranch gymBranch = db.GymBranches.Find(id);
            db.GymBranches.Remove(gymBranch);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
