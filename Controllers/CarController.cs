using Microsoft.AspNetCore.Mvc;
using RentCar.DataContext;
using RentCar.Models;

namespace RentCar.Controllers
{
    public class CarController : Controller
    {
        private readonly AppDbContext _dbContext;

        public CarController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IActionResult Index()
        {
            var cars = _dbContext.Cars.Take(3).ToList();

            ViewBag.CarCount = _dbContext.Cars.Count();
 
            if (cars == null)
                return NotFound();

            var homeViewModel = new CarViewModel
            {
                Cars = cars
            };

            return View(homeViewModel);
        }

        public IActionResult Partial(int skip)
        {
            var cars = _dbContext.Cars.Skip(skip).Take(3).ToList();
            
            return PartialView("_CarsPartialLoadMore", cars);
        }
    }
}
