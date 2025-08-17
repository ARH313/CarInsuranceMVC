using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;   // <- needed for EntityState
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using CarInsurance.Models;

namespace CarInsurance.Controllers
{
    public class InsureesController : Controller
    {
        private InsuranceDB_StudentEntities db = new InsuranceDB_StudentEntities();

        // ------------ Quote Calculator ------------
        // Adjust the rules below to match your assignment.
        private decimal CalculateQuote(Insuree insuree)
        {
            decimal quote = 50m; // base

            // Age
            var today = DateTime.Today;
            int age = today.Year - insuree.DateOfBirth.Year;
            if (insuree.DateOfBirth > today.AddYears(-age)) age--;

            if (age <= 18) quote += 100m;
            else if (age >= 19 && age <= 25) quote += 50m;
            else /* > 25 */ quote += 25m;

            // Car year
            if (insuree.CarYear < 2000 || insuree.CarYear > 2015)
                quote += 25m;

            // Car make / model
            if (!string.IsNullOrWhiteSpace(insuree.CarMake) &&
                insuree.CarMake.Trim().ToLower() == "porsche")
            {
                quote += 25m;

                if (!string.IsNullOrWhiteSpace(insuree.CarModel) &&
                    insuree.CarModel.Trim().ToLower() == "911 carrera")
                {
                    quote += 25m;
                }
            }

            // Speeding tickets
            quote += (insuree.SpeedingTickets * 10m);

            // DUI
            if (insuree.DUI) quote *= 1.25m;

            // Coverage type (true = full coverage)
            if (insuree.CoverageType) quote *= 1.50m;

            // Round to 2 decimals so it looks nice
            return Math.Round(quote, 2, MidpointRounding.AwayFromZero);
        }
        // ------------------------------------------

        // GET: Insurees
        public ActionResult Index()
        {
            return View(db.Insurees.ToList());
        }

        // GET: Insurees/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var insuree = db.Insurees.Find(id);
            if (insuree == null) return HttpNotFound();

            return View(insuree);
        }

        // GET: Insurees/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Insurees/Create
        // NOTE: Quote is intentionally NOT bound from the client; we compute it server-side.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include =
            "Id,FirstName,LastName,EmailAddress,DateOfBirth,CarYear,CarMake,CarModel,DUI,SpeedingTickets,CoverageType")]
            Insuree insuree)
        {
            if (ModelState.IsValid)
            {
                insuree.Quote = CalculateQuote(insuree);   // <-- compute here
                db.Insurees.Add(insuree);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(insuree);
        }

        // GET: Insurees/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var insuree = db.Insurees.Find(id);
            if (insuree == null) return HttpNotFound();

            return View(insuree);
        }

        // POST: Insurees/Edit/5
        // NOTE: Quote is recomputed server-side on every edit.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include =
            "Id,FirstName,LastName,EmailAddress,DateOfBirth,CarYear,CarMake,CarModel,DUI,SpeedingTickets,CoverageType")]
            Insuree insuree)
        {
            if (ModelState.IsValid)
            {
                // Recalculate quote based on current inputs
                insuree.Quote = CalculateQuote(insuree);

                // Tell EF we're updating this entity
                db.Entry(insuree).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(insuree);
        }

        // GET: Insurees/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var insuree = db.Insurees.Find(id);
            if (insuree == null) return HttpNotFound();

            return View(insuree);
        }

        // POST: Insurees/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var insuree = db.Insurees.Find(id);
            db.Insurees.Remove(insuree);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}

