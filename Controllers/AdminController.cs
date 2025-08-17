using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using CarInsurance.Models;

namespace CarInsurance.Controllers
{
    public class AdminController : Controller
    {
        private readonly InsuranceDB_StudentEntities db = new InsuranceDB_StudentEntities();

        // GET: /Admin
        public ActionResult Index()
        {
            var model = db.Insurees
                .Select(i => new AdminQuoteVM
                {
                    Id = i.Id,
                    FirstName = i.FirstName,
                    LastName = i.LastName,
                    EmailAddress = i.EmailAddress,
                    Quote = i.Quote
                })
                .OrderBy(i => i.LastName).ThenBy(i => i.FirstName)
                .ToList();

            return View(model);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
