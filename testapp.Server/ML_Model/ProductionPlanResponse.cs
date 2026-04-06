namespace testapp.Server.ML_Model
{
    public class ProductionPlanResponse
    {
        public int TotalLoomsToRun { get; set; }
        public List<int> LoomsToRun { get; set; } = new();
        public bool RunShiftA { get; set; }
        public bool RunShiftB { get; set; }
        public bool RunShiftC { get; set; }
        public float DailyProduction { get; set; }
        public float EstimatedDays { get; set; }
        public float EstimatedHours { get; set; }
        public bool WillMeetDeadline { get; set; }
        public string Recommendation { get; set; } = string.Empty;
        public List<DayPlan> DayByDayPlan { get; set; } = new();
    }

    public class DayPlan
    {
        public int Day { get; set; }
        public float ProductionTarget { get; set; }
        public float CumulativeProduction { get; set; }
        public float PercentComplete { get; set; }
    }
}
