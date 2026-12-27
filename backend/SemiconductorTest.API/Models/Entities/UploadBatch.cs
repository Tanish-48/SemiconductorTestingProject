namespace SemiconductorTest.API.Models.Entities
{
    public class UploadBatch
    {
        public int UploadId { get; set; }

        public string FileName { get; set; } = string.Empty;

        public DateTime UploadedAt { get; set; }

        public string Status { get; set; } = string.Empty;

        public ICollection<TestResult> TestResults { get; set; } = new List<TestResult>();

        public ICollection<Alert> Alerts { get; set; } = new List<Alert>();
    }
}