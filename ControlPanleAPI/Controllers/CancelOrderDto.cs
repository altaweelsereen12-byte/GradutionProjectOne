namespace HandToHand.API.Controllers
{
    public class CancelOrderDto
    {
        public long OrderId { get; set; }
        public string Reason { get; set; }
    }
}