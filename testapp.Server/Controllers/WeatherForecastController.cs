using Microsoft.AspNetCore.Mvc;
using Microsoft.ML;
using System.Text;
using testapp.Server.ML_Model;
using testapp.Server.Models;

namespace testapp.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries =
        [
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        ];

        [HttpGet(Name = "GetWeatherForecast")]
        public IEnumerable<WeatherForecast> Get()
        {
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();
        }
        [HttpGet("status")]
        public IActionResult GetStatus()
        {
            var Status = new
            {
                Message = "This is a Status Message",
                Code = 200,
            };

            return Ok(Status);
        }
        [HttpGet("train-model")]
        public IActionResult TrainModel()
        {
            var trainer = new ModelTrainer();
            trainer.TrainModel();

            return Ok("Model trained successfully!");
        }

        [HttpPost("generate-data")]
        public IActionResult GenerateData()
        {
            var random = new Random(42);
            var sb = new StringBuilder();

            // 1. Added "Day" column to the header
            sb.AppendLine("Day,Rank,Loom ID,Production (Meters),Efficiency,Total Run Time (Min),Run Shift A (Min),Run Shift B (Min),Run Shift C (Min),Total Stop Time (Min)");

            for (int day = 1; day <= 30; day++) // Outer Loop for Days
            {
                for (int i = 1; i <= 168; i++) // Inner Loop for Looms
                {
                    // 2. Performance Tier Logic (keep this consistent)
                    double baseEfficiency = (i <= 60) ? 0.90 : (i <= 130) ? 0.75 : 0.50;
                    int rpm = (i <= 60) ? 650 : 600;
                    if (i > 160) baseEfficiency = 0;

                    // 3. Add "Day-to-Day" Variance (Realistic fluctuation)
                    // Some days are just better/worse for the whole factory
                    double dayFactor = (random.NextDouble() * 0.04 - 0.02); // +/- 2% factory-wide noise

                    int runA = (int)(480 * (baseEfficiency + dayFactor + (random.NextDouble() * 0.1 - 0.05)));
                    int runB = (int)(480 * (baseEfficiency + dayFactor + (random.NextDouble() * 0.1 - 0.05)));
                    int runC = (int)(480 * (baseEfficiency + dayFactor + (random.NextDouble() * 0.1 - 0.05)));

                    runA = Math.Max(0, Math.Min(480, runA));
                    runB = Math.Max(0, Math.Min(480, runB));
                    runC = Math.Max(0, Math.Min(480, runC));

                    int totalRun = runA + runB + runC;
                    int totalStop = 1440 - totalRun;
                    double finalEff = (totalRun / 1440.0) * 100;
                    int production = (int)((rpm * totalRun) / 1600);

                    // 4. Append row with Day number
                    sb.AppendLine($"{day},{i},{i},{production},{finalEff:F2},{totalRun},{runA},{runB},{runC},{totalStop}");
                }
            }

            var mlFolder = Path.Combine(AppContext.BaseDirectory, "ML");
            Directory.CreateDirectory(mlFolder);
            var path = Path.Combine(mlFolder, "data_30_days.csv");
            System.IO.File.WriteAllText(path, sb.ToString());

            return Ok(new { message = "30-Day History Generated!", rows = 168 * 30, path = path });
        }

        //[HttpPost("generate-data")]
        //public IActionResult GenerateData()
        //{
        //    var random = new Random(42);
        //    var sb = new StringBuilder();

        //    // Header exactly as your Excel
        //    sb.AppendLine("Rank,Loom ID,Production (Meters),Efficiency,Total Run Time (Min),Run Shift A (Min),Run Shift B (Min),Run Shift C (Min),Total Stop Time (Min)");

        //    for (int i = 1; i <= 168; i++)
        //    {
        //        // 1. Set Loom Performance Tier
        //        double baseEfficiency = (i <= 60) ? 0.90 : (i <= 130) ? 0.75 : 0.50;
        //        int rpm = (i <= 60) ? 650 : 600; // Better looms run faster
        //        if (i > 160) baseEfficiency = 0; // Down looms

        //        // 2. Simulate Shift Runtimes (480 mins per shift)
        //        int runA = (int)(480 * (baseEfficiency + (random.NextDouble() * 0.1 - 0.05)));
        //        int runB = (int)(480 * (baseEfficiency + (random.NextDouble() * 0.1 - 0.05)));
        //        int runC = (int)(480 * (baseEfficiency + (random.NextDouble() * 0.1 - 0.05)));

        //        // Ensure no negative runtime
        //        runA = Math.Max(0, runA); runB = Math.Max(0, runB); runC = Math.Max(0, runC);

        //        int totalRun = runA + runB + runC;
        //        int totalStop = 1440 - totalRun;
        //        double finalEff = (totalRun / 1440.0) * 100;

        //        // 3. Calculate Production (Picks calculation)
        //        // Production = (RPM * Minutes) / Picks Per Meter (assumed 1600)
        //        int production = (int)((rpm * totalRun) / 1600);

        //        sb.AppendLine($"{i},#{i},{production}m,{finalEff:F2}%,{totalRun},{runA},{runB},{runC},{totalStop}");
        //    }

        //    var mlFolder = Path.Combine(AppContext.BaseDirectory, "ML");
        //    Directory.CreateDirectory(mlFolder);
        //    var path = Path.Combine(mlFolder, "data.csv");

        //    System.IO.File.WriteAllText(path, sb.ToString());

        //    return Ok(new
        //    {
        //        message = "data.csv generated with 2000 rows!",
        //        savedAt = path
        //    });
        //}


        //[HttpPost("generate-data")]
        //public IActionResult GenerateData()
        //{
        //    var random = new Random(42);
        //    var sb = new StringBuilder();
        //    sb.AppendLine("Day,Production");

        //    for (int i = 1; i <= 2000; i++)
        //    {
        //        float day = i;

        //        // Simulate realistic production numbers
        //        float baseProduction = 10000;
        //        float growth = i * 10;                              // slight growth each day
        //        float noise = random.Next(-500, 500);              // random variation
        //        float production = baseProduction + growth + noise;

        //        sb.AppendLine($"{day},{production}");
        //    }

        //    var mlFolder = Path.Combine(AppContext.BaseDirectory, "ML");
        //    Directory.CreateDirectory(mlFolder);
        //    var path = Path.Combine(mlFolder, "data.csv");

        //    System.IO.File.WriteAllText(path, sb.ToString());

        //    return Ok(new
        //    {
        //        message = "data.csv generated with 2000 rows!",
        //        savedAt = path
        //    });
        //}
        [HttpGet("paths")]
        public IActionResult GetPaths()
        {
            return Ok(new
            {
                baseDirectory = AppContext.BaseDirectory,
                dataPath = Path.Combine(AppContext.BaseDirectory, "ML", "data.csv"),
                modelPath = Path.Combine(AppContext.BaseDirectory, "ML", "model.zip"),
                currentDirectory = Directory.GetCurrentDirectory()
            });
        }
        [HttpPost("predict")]
        public IActionResult Predict([FromBody] OrderData input)
        {
            var mlContext = new MLContext();
            var modelPath = Path.Combine(AppContext.BaseDirectory, "ML", "production_model.zip");
            var model = mlContext.Model.Load(modelPath, out var schema);
            var engine = mlContext.Model.CreatePredictionEngine<OrderData, OrderPrediction>(model);

            var prediction = engine.Predict(input);

            return Ok(new
            {
                day = input.Day,
                Estimated_Production = prediction.EstimatedProduction
            });
        }
        [HttpPost("predict-order-completion")]
        public IActionResult PredictCompletion([FromBody] OrderTotalRequest request)
        {
            var mlContext = new MLContext();
            var modelPath = Path.Combine(AppContext.BaseDirectory, "ML", "production_model.zip");

            if (!System.IO.File.Exists(modelPath)) return BadRequest("Model not trained.");

            ITransformer model = mlContext.Model.Load(modelPath, out var schema);
            var engine = mlContext.Model.CreatePredictionEngine<OrderData, OrderPrediction>(model);

            float totalDailyFleetProduction = 0;
            int totalActiveLooms = 0;

            // 1. Simulate the whole factory for "Tomorrow" (Day 31)
            for (int i = 1; i <= 168; i++)
            {
                var loomInput = new OrderData
                {
                    Day = 31, // Predicting the next upcoming day
                    LoomID = i,
                    RunShiftA = request.PlannedMinutesPerShift,
                    RunShiftB = request.PlannedMinutesPerShift,
                    RunShiftC = request.PlannedMinutesPerShift
                };

                var prediction = engine.Predict(loomInput);

                // Only count looms the model predicts will actually produce something
                if (prediction.EstimatedProduction > 1)
                {
                    totalDailyFleetProduction += prediction.EstimatedProduction;
                    totalActiveLooms++;
                }
            }

            // 2. Calculate the Time Required
            // Days = Total Target / What the whole factory makes in 1 day
            double daysRequired = request.TargetMeters / totalDailyFleetProduction;

            return Ok(new
            {
                Target = $"{request.TargetMeters} meters",
                Daily_Factory_Capacity = $"{Math.Round(totalDailyFleetProduction)} meters/day",
                Active_Looms_Count = totalActiveLooms,
                Estimated_Days_to_Finish = Math.Round(daysRequired, 2),
                Estimated_Hours = Math.Round(daysRequired * 24, 1)
            });
        }
    }
}