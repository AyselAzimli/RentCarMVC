namespace RentCar.DataContext.Entities
{
    public class CustomerReview:BaseEntity
    {
        public string CustomerReviewStatement { get; set; } = null!;
        public string CustomerReviewContent { get; set; } = null!;
        public string CustomerReviewUserName { get; set; } = null!;

    }
}
