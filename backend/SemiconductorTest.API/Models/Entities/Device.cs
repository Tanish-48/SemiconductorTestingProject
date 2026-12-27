namespace SemiconductorTest.API.Models.Entities
{
    public class Device
    {
        public int DeviceId { get; set; }

        public string DeviceNumber { get; set; } = string.Empty;

        public int LotId { get; set; }

        public Lot Lot { get; set; } = null!;

        public ICollection<TestResult> TestResults { get; set; } = new List<TestResult>();
    }
}