using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Gym.Model;

namespace CMS.gym.Controllers
{
    public class BlogController : Controller
    {
        // GET: Blog
        public ActionResult BlogIndex()
        {
            return View();
        }
        public ActionResult BlogInsert()
        {
            return View("BlogInsert");
        }
        [HttpPost]
        [ValidateInput(false)]
        [ValidateAntiForgeryToken]
        public ActionResult BlogInsert(Admin ad)
        {
          


            return RedirectToAction("BlogInsert");

        }
    }
}