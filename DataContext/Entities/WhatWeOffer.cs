namespace RentCar.DataContext.Entities
{
    public class WhatWeOffer:BaseEntity
    {
        public string WhatWeOfferTitle { get; set; } = null!;
        public string WhatWeOfferContent { get; set; } = null!;
        public int CompletedOrders { get; set; }
        public int HappyCustomers { get; set; }
        public int VehiclesFleet { get; set; }
        public int YearsExperience { get; set; }

    }
}
