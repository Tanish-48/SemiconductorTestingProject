namespace SemiconductorTest.API.Models.Entities
{
    public class Alert
    {
        public int AlertId { get; set; }

        public int LotId { get; set; }

        public int ParameterId { get; set; }

        public int UploadId { get; set; }

        public string Severity { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;

        public string Status { get; set; } = "Open";

        public DateTime CreatedAt { get; set; }

        public Lot Lot { get; set; } = null!;

        public TestParameter TestParameter { get; set; } = null!;

        public UploadBatch UploadBatch { get; set; } = null!;
    }
}