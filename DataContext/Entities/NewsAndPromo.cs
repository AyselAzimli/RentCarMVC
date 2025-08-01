namespace RentCar.DataContext.Entities
{
    public class NewsAndPromo:BaseEntity
    {
        public int NewsDate {  get; set; }
        public string NewsAndPromoTitle { get; set; } = null!;
        public string NewsAndPromoContent { get; set; } = null!;
        
    }
}
