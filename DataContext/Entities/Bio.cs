namespace RentCar.DataContext.Entities
{
    public class Bio:BaseEntity
    {
        public string Location { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Brochure { get; set; } = null!;
        public string About {  get; set; } = null!;
        public string WorkingDayAndHour {  get; set; } = null!;

    }
}
