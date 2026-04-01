using Microsoft.ML.Data;

namespace testapp.Server.Models
{
    public class OrderData
    {
        [LoadColumn(0)]
        public float Day { get; set; }

        [LoadColumn(2)] // Index 2 is Loom ID
        public float LoomID { get; set; }

        [LoadColumn(3)] // Index 3 is Production (Target)
        [ColumnName("Label")]
        public float Production { get; set; }

        [LoadColumn(6)] // Index 6 is Run Shift A
        public float RunShiftA { get; set; }

        [LoadColumn(7)] // Index 7 is Run Shift B
        public float RunShiftB { get; set; }

        [LoadColumn(8)] // Index 8 is Run Shift C
        public float RunShiftC { get; set; }
    }
}
