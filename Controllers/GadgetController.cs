using Microsoft.AspNetCore.Mvc;
using GadgetInventory.Models;
using System.Collections.Generic;

namespace GadgetInventory.Controllers
{
    // In-memory data storage
    public class GadgetController : Controller
    {
        private static List<Gadget> _gadgets = new List<Gadget>
        {
            new Gadget { Id = 1, Brand = "Apple", ModelName = "iPhone 15", Price = 799.00m},
            new Gadget { Id = 2, Brand = "Samsung", ModelName = "Galaxy S24", Price = 849.00m}
        };

        // GET: /Gadget/Index
        public IActionResult Index()
        {
            return View(_gadgets);
        }

        // GET: /Gadget/Create (Displays the blank form)
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Gadget/Create (Handles form submission)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Gadget newGadget)
        {
            if (!ModelState.IsValid)
            {
                return View(newGadget); // Return the form with validation errors
            }

            newGadget.Id = _gadgets.Count + 1; // Simple ID assignment
            _gadgets.Add(newGadget);
            
            return RedirectToAction("Index"); // PRG: Redirect to the Index action after successful creation
        }
    }
}