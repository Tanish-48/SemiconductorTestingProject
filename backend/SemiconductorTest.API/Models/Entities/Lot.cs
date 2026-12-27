namespace SemiconductorTest.API.Models.Entities
{
    public class Lot
    {
        public int LotId { get; set; }

        public string LotNumber { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; }

        public ICollection<Device> Devices { get; set; } = new List<Device>();

        public ICollection<Alert> Alerts { get; set; } = new List<Alert>();
    }
}