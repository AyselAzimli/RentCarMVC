using Microsoft.EntityFrameworkCore;
using RentCar.DataContext.Entities;

namespace RentCar.DataContext
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }
        public DbSet<Car> Cars {  get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Logo> Logos { get; set; }
        public DbSet<Social> Socials { get; set; }
        public DbSet<Bio> Bios { get; set; }
        public DbSet<CustomerReview> CustomerReviews { get; set; }
        public DbSet<NewsAndPromo>  NewsAndPromos { get; set; }
        public DbSet<OurFeature> OurFeatures { get; set; }
        public DbSet<WhatWeOffer> WhatWeOffers { get; set; }

        public DbSet<SliderImage> sliderImages { get; set; }


    }
}
