using Microsoft.ML.Data;

namespace testapp.Server.Models
{
    public class OrderData
    {
        [LoadColumn(0)]
        public float Day { get; set; }

        [LoadColumn(1)] // Index 2 is Loom ID
        public float LoomID { get; set; }

        [LoadColumn(2)] 
        [ColumnName("Label")]
        public float Production { get; set; }

        [LoadColumn(3)]
        public float Efficiency { get; set; }

        [LoadColumn(4)] 
        public float TotalRunTime { get; set; }

        [LoadColumn(5)] 
        public float RunShiftA { get; set; }

        [LoadColumn(6)] 
        public float RunShiftB { get; set; }

        [LoadColumn(7)] 
        public float RunShiftC { get; set; }

        [LoadColumn(8)]
        public float TotalStopTime { get; set; }
    }
}
