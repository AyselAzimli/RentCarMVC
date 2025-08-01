using RentCar.DataContext.Entities;

namespace RentCar.Models
{
    public class HomeViewModel
    {
        public List<Car> Cars { get; set; } = [];
        public List<Booking> Bookings { get; set; } = [];
        public List<Logo> Logos { get; set; } = null!;
        public List<SliderImage> SliderImages { get; set;} = [];
        public List<CustomerReview> CustomerReviews { get; set; } = [];
        public List<WhatWeOffer> WhatWeOffers { get; set; } = [];
        public List<NewsAndPromo> NewsAndPromos { get; set; } = [];
        public List<OurFeature> OurFeatures { get; set; } = [];
        public List<SliderImage> sliderImages { get; set; } = [];


    }
}
