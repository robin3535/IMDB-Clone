namespace ImdbApi.Models.RequestModel
{
    public class ReviewRequest
    {
        public string Message { get; set; }
        public int Rating { get; set; }
        public string UpdatedAt { get; set; }
    }
}
