using Microsoft.AspNetCore.Mvc;
using RentCar.DataContext;
using RentCar.Models;

namespace RentCar.ViewComponents
{
    public class CarViewComponent : ViewComponent
    {
        private readonly AppDbContext _dbContext;

        public CarViewComponent(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var cars = _dbContext.Cars.ToList();
            
            var model = new CarViewModel
            {
                Cars = cars

            };
            return View(model);

        }
    }
}
