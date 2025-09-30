using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Lab02_24DH111420.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
        public ActionResult Table1()
        {


            return View();
        }
        public ActionResult Bai2()
        {


            return View();
        }
        public ActionResult s()
        {


            return View();
        }

        public ActionResult Bai3()
        {


            return View();
        }
        public ActionResult Bai4()
        {


            return View();
        }
        public ActionResult list()
        {


            return View();
        }
        public ActionResult list2()
        {


            return View();
        }
        public ActionResult list3()
        {
            return View();
        }
        public ActionResult Lab02a()
        {
            return View();
        }
    }
}
