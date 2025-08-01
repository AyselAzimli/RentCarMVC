using Microsoft.AspNetCore.Mvc;
using RentCar.DataContext;
using RentCar.Models;

namespace RentCar.ViewComponents
{
    public class HeaderViewComponent : ViewComponent
    {
        private readonly AppDbContext _dbContext;

        public HeaderViewComponent(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var logo = _dbContext.Logos.FirstOrDefault();
            var socials = _dbContext.Socials.ToList();
            var bio = _dbContext.Bios.FirstOrDefault();
            var model = new HeaderViewModel
            {
                Socials = socials,
                Bio = bio,
                LogoUrl = logo?.LogoUrl

            };
            return View(model);
            
        }
    }
}
