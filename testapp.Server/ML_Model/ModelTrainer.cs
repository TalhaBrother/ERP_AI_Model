using Microsoft.ML;
using testapp.Server.Models;

namespace testapp.Server.ML_Model
{
    public class ModelTrainer
    {
        public void TrainModel()
        {
            var mlContext = new MLContext(seed: 0);

            var mlFolder = Path.Combine(AppContext.BaseDirectory, "ML");
            // 1. Point to the new 30-day file
            var dataPath = Path.Combine(mlFolder, "data_30_days.csv");
            var modelPath = Path.Combine(mlFolder, "production_model.zip");

            // Check if file exists to avoid errors
            if (!File.Exists(dataPath))
            {
                throw new FileNotFoundException($"The data file was not found at {dataPath}. Please generate data first.");
            }

            // 2. Load data using the updated LoomData class
            IDataView data = mlContext.Data.LoadFromTextFile<OrderData>(
                dataPath,
                hasHeader: true,
                separatorChar: ','
            );

            // 3. Split data (80% train, 20% test)
            var split = mlContext.Data.TrainTestSplit(data, testFraction: 0.2);

            // 4. Build Pipeline
            // We include LoomID and Shift Runtimes as features because they directly affect production.
            var pipeline = mlContext.Transforms.Concatenate("Features",
                   "Day",
                    "LoomID",
                    "RunShiftA",
                    "RunShiftB",
                    "RunShiftC",
                    "TotalRunTime",
                    "Efficiency",
                    "TotalStopTime")
                .Append(mlContext.Regression.Trainers.FastTree(
                    labelColumnName: "Label",
                    numberOfLeaves: 20,
                    numberOfTrees: 100));

            // 5. Train Model
            var model = pipeline.Fit(split.TrainSet);

            // 6. Evaluate
            var predictions = model.Transform(split.TestSet);
            var metrics = mlContext.Regression.Evaluate(predictions, labelColumnName: "Label");

            // Output metrics to help you see how accurate the model is
            Console.WriteLine($"Accuracy (R-Squared): {metrics.RSquared:0.##}");
            Console.WriteLine($"Mean Absolute Error: {metrics.MeanAbsoluteError:0.##} meters");
            Console.WriteLine($"RMSE: {metrics.RootMeanSquaredError:F4}");

            // 7. Save Model
            mlContext.Model.Save(model, data.Schema, modelPath);
        }
    }
}