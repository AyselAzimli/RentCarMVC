using Microsoft.AspNetCore.Mvc;
using RentCar.DataContext;
using RentCar.Models;
namespace RentCar.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _dbContext;

        public HomeController(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IActionResult Index()
        {
            var cars = _dbContext.Cars.ToList();
            var bookings = _dbContext.Bookings.ToList();
            var customerReviews = _dbContext.CustomerReviews.ToList();
            var newsPromos = _dbContext.NewsAndPromos.ToList();
            var ourFeatures = _dbContext.OurFeatures.ToList();
            var whatWeOffer = _dbContext.WhatWeOffers.ToList();
            var images = _dbContext.sliderImages.ToList();


            var homeViewModel = new HomeViewModel
            {
                Cars = cars,
                Bookings = bookings,
                CustomerReviews= customerReviews,
                NewsAndPromos= newsPromos,
                OurFeatures= ourFeatures,
                WhatWeOffers= whatWeOffer,
                sliderImages= images
            };
            return View(homeViewModel);
        }
    }
}
