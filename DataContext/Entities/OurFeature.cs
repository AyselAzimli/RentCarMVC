using System.Security.Claims;

namespace RentCar.DataContext.Entities
{
    public class OurFeature:BaseEntity
    {
        public string OurFeatureTitle { get; set; } = null!;
        public string OurFeatureContent { get; set; } = null!;
        public string OurFeatureSubTitle { get; set; } = null!;
    }
}
