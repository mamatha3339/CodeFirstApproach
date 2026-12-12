using CodeFirstApproach.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace CodeFirstApproach.Controllers
{
    public class CompanyController : Controller
    {
        private Companycontext db = new Companycontext();
        // GET: Company
        public ActionResult Index()
        {
            return View( db.Products.ToList());
        }
       
            public ActionResult Create()
            {
                return View();
            }
            [HttpPost]
            public ActionResult Create(Product Products)
            {
                if (ModelState.IsValid)
                {
                    db.Products.Add(Products);
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
                return View(Products);

            }
            public ActionResult Details(int id)
            {
                var user = db.Products.Find(id);
                if (user == null)
                {
                    return HttpNotFound();
                }
                return View(user);
            }
            public ActionResult Edit(int id)
            {
                var user = db.Products.Find(id);
                if (user == null)
                {
                    return HttpNotFound();
                }
                return View(user);
            }
            [HttpPost]
            public ActionResult Edit(Product user)
            {
                if (ModelState.IsValid)
                {
                    db.Entry(user).State = System.Data.Entity.EntityState.Modified;
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
                return View(user);
            }
            public ActionResult Delete(int id)
            {
                var user = db.Products.Find(id);
                if (user == null)
                {
                    return HttpNotFound();
                }
                return View(user);
            }
            [HttpPost, ActionName("Delete")]
            public ActionResult DelteConfirmed(int id)
            {
                var user = db.Products.Find(id);
                if (user == null)
                {
                    return HttpNotFound();
                }
                db.Products.Remove(user);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
        }
    }

