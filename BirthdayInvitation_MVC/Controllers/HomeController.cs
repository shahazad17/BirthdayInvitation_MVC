using BirthdayInvitation_MVC.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BirthdayInvitation_MVC.Controllers
{
    public class HomeController : Controller
    {
        // GET: Home/Index
        public ViewResult Index()
        {
            int hour = DateTime.Now.Hour;
            if (hour < 12)
                ViewBag.Greeting = "Good Morning!";
            else if (hour < 16)
                ViewBag.Greeting = "Good Afternoon!";
            else
                ViewBag.Greeting = "Good Evening!";
            return View();
        }

        // GET: Home/RsvpForm
        public ViewResult RsvpForm()
        {
            return View();
        }

        // POST: Home/RsvpForm
        [HttpPost]
        public ViewResult RsvpForm(GuestResponse guestResponse)
        {
            // Here model binding fills guestResponse automatically
            return View("Thanks", guestResponse);
        }
    }
}