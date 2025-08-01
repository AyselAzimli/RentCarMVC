using RentCar.DataContext.Entities;

namespace RentCar.Models
{
    public class HeaderViewModel
    {
        public string? LogoUrl { get; set; }
        public List<Social> Socials { get; set; } = [];
        public Bio? Bio { get; set; }
    }
}
