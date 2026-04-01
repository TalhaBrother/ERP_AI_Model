namespace testapp.Server.ML_Model
{
    public class OrderTotalRequest
    {
        public float TargetMeters { get; set; } // e.g., 200000
        public int PlannedMinutesPerShift { get; set; } = 440;
    }
}
