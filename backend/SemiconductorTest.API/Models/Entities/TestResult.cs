namespace SemiconductorTest.API.Models.Entities
{
    public class TestResult
    {
        public int ResultId { get; set; }

        public int DeviceId { get; set; }

        public int ParameterId { get; set; }

        public int UploadId { get; set; }

        public decimal MeasurementValue { get; set; }

        public DateTime TestDate { get; set; }

        public string Status { get; set; } = string.Empty;

        public Device Device { get; set; } = null!;

        public TestParameter TestParameter { get; set; } = null!;

        public UploadBatch UploadBatch { get; set; } = null!;
    }
}