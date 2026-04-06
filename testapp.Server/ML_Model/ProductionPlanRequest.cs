namespace testapp.Server.ML_Model
{
    public class ProductionPlanRequest
    {
        public float TotalMeters { get; set; }       // e.g. 200000
        public int? DeadlineDays { get; set; }       // optional
        public bool AllowNightShift { get; set; }    // run shift C?
        public List<int> BrokenLooms { get; set; } = new();
    }
}
