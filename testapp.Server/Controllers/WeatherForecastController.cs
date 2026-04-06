using Microsoft.AspNetCore.Mvc;
using Microsoft.ML;
using System.Text;
using testapp.Server.ML_Model;
using testapp.Server.Models;
using System.Text.Json;

namespace testapp.Server.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private static readonly string[] Summaries =
        [
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        ];
        public WeatherForecastController(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _httpClientFactory = httpClientFactory; // Assigns the injected service to your field
            _configuration = configuration;         // Assigns the config to your field
        }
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
            sb.AppendLine("Day,Loom ID,Production (Meters),Efficiency,Total Run Time (Min),Run Shift A (Min),Run Shift B (Min),Run Shift C (Min),Total Stop Time (Min)");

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
                    sb.AppendLine($"{day},{i},{production},{finalEff:F2},{totalRun},{runA},{runB},{runC},{totalStop}");
                }
            }

            var mlFolder = Path.Combine(AppContext.BaseDirectory, "ML");
            Directory.CreateDirectory(mlFolder);
            var path = Path.Combine(mlFolder, "data_30_days.csv");
            System.IO.File.WriteAllText(path, sb.ToString());

            return Ok(new { message = "30-Day History Generated!", rows = 168 * 30, path = path });
        }

       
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
        //[HttpPost("predict")]
        //public IActionResult Predict([FromBody] OrderData input)
        //{
        //    var mlContext = new MLContext();
        //    var modelPath = Path.Combine(AppContext.BaseDirectory, "ML", "production_model.zip");
        //    var model = mlContext.Model.Load(modelPath, out var schema);
        //    var engine = mlContext.Model.CreatePredictionEngine<OrderData, OrderPrediction>(model);

        //    var prediction = engine.Predict(input);

        //    return Ok(new
        //    {
        //        day = input.Day,
        //        Estimated_Production = prediction.EstimatedProduction
        //    });
        //}
       

        //[HttpPost("predict-order-completion")]
        //// FIX 1: Change return type to Task<IActionResult> for async methods
        //public async Task<IActionResult> PredictCompletion([FromBody] OrderTotalRequest request)
        //{
        //    var mlContext = new MLContext();
        //    var modelPath = Path.Combine(AppContext.BaseDirectory, "ML", "production_model.zip");

        //    if (!System.IO.File.Exists(modelPath)) return BadRequest("Model not trained.");

        //    ITransformer model = mlContext.Model.Load(modelPath, out var schema);
        //    var engine = mlContext.Model.CreatePredictionEngine<OrderData, OrderPrediction>(model);

        //    float totalDailyFleetProduction = 0;
        //    int totalActiveLooms = 0;

        //    for (int i = 1; i <= 168; i++)
        //    {
        //        var loomInput = new OrderData { /* ... your logic ... */ };
        //        var prediction = engine.Predict(loomInput);
        //        if (prediction.EstimatedProduction > 1)
        //        {
        //            totalDailyFleetProduction += prediction.EstimatedProduction;
        //            totalActiveLooms++;
        //        }
        //    }

        //    // FIX 2: Define variables before using them in the string
        //    double daysRequired = request.TargetMeters / totalDailyFleetProduction;
        //    var dailyCap = Math.Round(totalDailyFleetProduction);
        //    var estHours = Math.Round(daysRequired * 24, 1);

        //    string whatsappMessage = $"📊 *Hantex Order Prediction*\n\n" +
        //                     $"🎯 *Target:* {request.TargetMeters} meters\n" +
        //                     $"🏗️ *Daily Capacity:* {dailyCap} m/day\n" +
        //                     $"⚙️ *Active Looms:* {totalActiveLooms}\n" +
        //                     $"⏳ *Est. Completion:* {Math.Round(daysRequired, 2)} Days ({estHours} hours)";

        //    string groupId = _configuration["WhatsAppSettings:GroupId"];

        //    try
        //    {
        //        var client = _httpClientFactory.CreateClient();
        //        var payload = new { number = groupId, message = whatsappMessage };

        //        // FIX 3: Fix Argument 3 conversion by using the correct StringContent constructor
        //        // Use "application/json" as a string, it maps to the MediaTypeHeaderValue automatically
        //        var jsonPayload = JsonSerializer.Serialize(payload);
        //        var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

        //        await client.PostAsync("http://localhost:3000/send-whatsapp", content);
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"WhatsApp Sync Failed: {ex.Message}");
        //    }

        //    return Ok(new
        //    {
        //        Target = $"{request.TargetMeters} meters",
        //        Daily_Factory_Capacity = $"{dailyCap} meters/day",
        //        Active_Looms_Count = totalActiveLooms,
        //        Estimated_Days_to_Finish = Math.Round(daysRequired, 2),
        //        Estimated_Hours = estHours
        //    });
        //}

        [HttpPost("get-production-plan")]
        public async Task<IActionResult> GetProductionPlan([FromBody] ProductionPlanRequest request)
        {
            var mlContext = new MLContext();
            var modelPath = Path.Combine(AppContext.BaseDirectory, "ML", "production_model.zip");

            if (!System.IO.File.Exists(modelPath))
                return BadRequest("Model not trained yet! Call /train first.");

            var model = mlContext.Model.Load(modelPath, out var schema);
            var engine = mlContext.Model.CreatePredictionEngine<OrderData, OrderPrediction>(model);

            // Step 1 — decide shifts
            bool runShiftA = true;
            bool runShiftB = true;
            bool runShiftC = request.AllowNightShift;

            // Shift times based on your data generator (480 mins per shift)
            float shiftATime = runShiftA ? 480 : 0;
            float shiftBTime = runShiftB ? 480 : 0;
            float shiftCTime = runShiftC ? 480 : 0;
            float totalRunTime = shiftATime + shiftBTime + shiftCTime;
            float totalStopTime = 1440 - totalRunTime;
            float efficiency = (totalRunTime / 1440f) * 100f;

            // Step 2 — predict production per loom
            var loomProductions = new Dictionary<int, float>();

            for (int loomId = 1; loomId <= 168; loomId++)
            {
                if (request.BrokenLooms.Contains(loomId)) continue;

                var prediction = engine.Predict(new OrderData
                {
                    Day = 31,           // next day after training data
                    LoomID = loomId,
                    RunShiftA = shiftATime,
                    RunShiftB = shiftBTime,
                    RunShiftC = shiftCTime,
                    TotalRunTime = totalRunTime,
                    Efficiency = efficiency,
                    TotalStopTime = totalStopTime
                });

                if (prediction.Score > 1)
                    loomProductions[loomId] = prediction.Score;
            }

            // Step 3 — sort looms best first
            var sortedLooms = loomProductions
                .OrderByDescending(x => x.Value)
                .ToList();

            // Step 4 — select minimum looms needed
            var selectedLooms = new List<int>();
            float dailyProduction = 0;
            float targetMeters = request.TotalMeters;

            if (request.DeadlineDays.HasValue)
            {
                float metersPerDay = targetMeters / request.DeadlineDays.Value;

                foreach (var loom in sortedLooms)
                {
                    if (dailyProduction >= metersPerDay) break;
                    selectedLooms.Add(loom.Key);
                    dailyProduction += loom.Value;
                }
            }
            else
            {
                foreach (var loom in sortedLooms)
                {
                    selectedLooms.Add(loom.Key);
                    dailyProduction += loom.Value;
                }
            }

            // Step 5 — calculate time
            float estimatedDays = targetMeters / dailyProduction;
            float estimatedHours = estimatedDays * 24;
            bool willMeetDeadline = request.DeadlineDays.HasValue
                ? estimatedDays <= request.DeadlineDays.Value
                : true;

            // Step 6 — day by day plan
            var dayByDayPlan = new List<DayPlan>();
            float cumulative = 0;

            for (int day = 1; day <= Math.Ceiling(estimatedDays); day++)
            {
                cumulative += dailyProduction;
                cumulative = Math.Min(cumulative, targetMeters);

                dayByDayPlan.Add(new DayPlan
                {
                    Day = day,
                    ProductionTarget = MathF.Round(dailyProduction, 0),
                    CumulativeProduction = MathF.Round(cumulative, 0),
                    PercentComplete = MathF.Round((cumulative / targetMeters) * 100, 1)
                });
            }

            // Step 7 — recommendation
            string shifts = $"Shift A + Shift B{(runShiftC ? " + Shift C" : "")}";
            string recommendation = willMeetDeadline
                ? $"✅ Run {selectedLooms.Count} looms on {shifts} → complete in {MathF.Round(estimatedDays, 1)} days ({MathF.Round(estimatedHours, 0)} hours)"
                : $"❌ Even with {selectedLooms.Count} looms on {shifts} → takes {MathF.Round(estimatedDays, 1)} days. Deadline missed! Try enabling night shift.";

            //Whatsapp Integration
            // Build day by day plan text
            var dayPlanText = new StringBuilder();
            foreach (var day in dayByDayPlan)
            {
                dayPlanText.AppendLine($"  📅 Day {day.Day}: {day.ProductionTarget} m → {day.CumulativeProduction} m cumulative ({day.PercentComplete}%)");
            }

            // Build looms list text
            // ✅ Show ALL looms
            string loomsText = string.Join(", ", selectedLooms);

            string whatsappMessage =
                $"📊 *Hantex Production Plan*\n" +
                $"━━━━━━━━━━━━━━━━━━━━\n\n" +

                $"🎯 *Order Details*\n" +
                $"  • Target: *{request.TotalMeters:N0} meters*\n" +
                $"  • Deadline: *{(request.DeadlineDays.HasValue ? request.DeadlineDays + " days" : "No deadline")}*\n\n" +

                $"⚙️ *Loom Plan*\n" +
                $"  • Total Looms to Run: *{selectedLooms.Count}*\n" +
                $"  • Looms: {loomsText}\n\n" +

                $"🔄 *Shifts*\n" +
                $"  • Shift A: *{(runShiftA ? "✅ Running" : "❌ Off")}*\n" +
                $"  • Shift B: *{(runShiftB ? "✅ Running" : "❌ Off")}*\n" +
                $"  • Shift C (Night): *{(runShiftC ? "✅ Running" : "❌ Off")}*\n\n" +

                $"📈 *Production Estimates*\n" +
                $"  • Daily Output: *{MathF.Round(dailyProduction, 0):N0} meters/day*\n" +
                $"  • Est. Days: *{MathF.Round(estimatedDays, 2)} days*\n" +
                $"  • Est. Hours: *{MathF.Round(estimatedHours, 1)} hours*\n\n" +

                $"📋 *Day by Day Plan*\n" +
                dayPlanText.ToString() + "\n" +

                $"━━━━━━━━━━━━━━━━━━━━\n" +
                $"{recommendation}";

            string groupId = _configuration["WhatsAppSettings:GroupId"];

            try
            {
                var client = _httpClientFactory.CreateClient();
                var payload = new { number = groupId, message = whatsappMessage };
                var jsonPayload = JsonSerializer.Serialize(payload);
                var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

                await client.PostAsync("http://localhost:3000/send-whatsapp", content);
                Console.WriteLine("✅ WhatsApp message sent!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ WhatsApp Failed: {ex.Message}");
            }

            return Ok(new ProductionPlanResponse
            {
                TotalLoomsToRun = selectedLooms.Count,
                LoomsToRun = selectedLooms,
                RunShiftA = runShiftA,
                RunShiftB = runShiftB,
                RunShiftC = runShiftC,
                DailyProduction = MathF.Round(dailyProduction, 0),
                EstimatedDays = MathF.Round(estimatedDays, 2),
                EstimatedHours = MathF.Round(estimatedHours, 1),
                WillMeetDeadline = willMeetDeadline,
                Recommendation = recommendation,
                DayByDayPlan = dayByDayPlan
            });
        }
   
    }
}

