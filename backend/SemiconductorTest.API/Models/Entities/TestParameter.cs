namespace SemiconductorTest.API.Models.Entities
{
    public class TestParameter
    {
        public int ParameterId { get; set; }

        public string ParameterName { get; set; } = string.Empty;

        public string Unit { get; set; } = string.Empty;

        public decimal LSL { get; set; }

        public decimal USL { get; set; }

        public ICollection<TestResult> TestResults { get; set; } = new List<TestResult>();

        public ICollection<Alert> Alerts { get; set; } = new List<Alert>();
    }
}