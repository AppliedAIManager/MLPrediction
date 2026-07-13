using System;
using Microsoft.ML;

namespace MLPrediction.Consumer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("MLPrediction Consumer");

            // Create ML context
            var mlContext = new MLContext();

            // Path to the generated ML.NET model file from the library project
            var modelPath = Path.Combine(AppContext.BaseDirectory, "MLModelPrediction.mlnet");

            try
            {
                // Use the auto-generated consumption helper from the MLPrediction project
                if (!File.Exists(modelPath))
                {
                    Console.WriteLine($"Model file not found: {modelPath}");
                    return;
                }

                Console.WriteLine("Creating sample input and running prediction using MLPrediction.MLModelPrediction.Predict...");

                // Create a sample input - populate with realistic values for your model
                var input = new MLPrediction.MLModelPrediction.ModelInput
                {
                    Vendor_id = "VTS",
                    Passenger_count = 1,
                    Trip_time_in_secons = 600,
                    Trip_distance = 2.5f,
                    Payment_type = "CRD",
                    Fare_amount = 10f
                };

                var result = MLPrediction.MLModelPrediction.Predict(input);

                Console.WriteLine($"Predicted Score: {result.Score}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to load model: {ex.Message}");
            }
        }
    }
}
