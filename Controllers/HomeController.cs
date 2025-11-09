using System.Diagnostics;
using CarsDisplay.Models;
using CarsDisplay.Services;
using Microsoft.AspNetCore.Mvc;

namespace CarsDisplay.Controllers
{
    public class HomeController : Controller
    {
        private readonly CarsService _carsService;

        public HomeController(CarsService carsService)
        {
            _carsService = carsService;
        }

        public async Task<IActionResult> Index()
        {
            var cars = await _carsService.GetCarsAsync(2004);
            return View(cars);
        }
    }
}
