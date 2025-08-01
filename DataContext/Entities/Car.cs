namespace RentCar.DataContext.Entities
{
    public class Car:BaseEntity
    {
        public string Brend { get; set; } = null!;        // e.g., "BMW"
        public string Model { get; set; } = null!;      // e.g., "M2"
        public string Type { get; set; } = null!;         // e.g., "Sedan"w
        public int Seats { get; set; }           // e.g., 5
        public int Bags { get; set; }            // e.g., 2
        public int Doors { get; set; }           // e.g., 4
        public decimal DailyRate { get; set; }   // e.g., 244.00
        public string ImageUrl { get; set; } = null!;     // link to the image
        public int Likes { get; set; }

        // Navigation
        public List<Booking> Bookings { get; set; } = [];
    }
}
