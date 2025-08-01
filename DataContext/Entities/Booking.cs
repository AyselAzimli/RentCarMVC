namespace RentCar.DataContext.Entities
{
    public class Booking:BaseEntity
    {
        public DateTime PickUpDateTime { get; set; }
        public DateTime ReturnDateTime { get; set; }

        public string PickUpLocation { get; set; } = null!;
        public string DropOffLocation { get; set; } = null!;

        public int CarId { get; set; }
        public Car? Car { get; set; }

        public string CustomerName { get; set; } = null!;    // Simplified for now
        public decimal TotalPrice { get; set; }
    }
}
