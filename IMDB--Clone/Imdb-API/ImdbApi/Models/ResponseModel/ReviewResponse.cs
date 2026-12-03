namespace ImdbApi.Models.ResponseModel
{
    public class ReviewResponse
    {
        public int Id { get; set; }
        public string Message { get; set; }
        public int Rating { get; set; }
        public int MovieId { get; set; }

    }
}
