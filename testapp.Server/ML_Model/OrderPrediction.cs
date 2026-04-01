using Microsoft.ML.Data;

namespace testapp.Server.Models
{
    public class OrderPrediction
    {
        [ColumnName("Score")]
        public float EstimatedProduction { get; set; }
    }
}
