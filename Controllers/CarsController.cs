using CarsDisplay.Services;
using Microsoft.AspNetCore.Mvc;

namespace CarsDisplay.Controllers
{
    public class CarsController : Controller
    {
        private readonly CarsService _carsService;
        public CarsController(CarsService carsService)
        {
            _carsService = carsService;
        }
        public async Task<IActionResult> GetCars()
        {
            //var data = await _carsService.GetCarsAsync("Toyota");
            return View();
        }
    }
}
