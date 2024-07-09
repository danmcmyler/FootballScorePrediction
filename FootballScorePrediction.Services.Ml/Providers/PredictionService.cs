using AutoMapper;
using FootballScorePrediction.Data.Local.Domain.ModelTesting;
using FootballScorePrediction.Data.Local.IRepos;
using FootballScorePrediction.Services.Ml.Dtos;
using FootballScorePrediction.Services.Ml.Dtos.Prediction;
using FootballScorePrediction.Services.Ml.Helpers;
using FootballScorePrediction.Services.Ml.Interfaces;
using Microsoft.ML;
using Microsoft.ML.AutoML;
using Microsoft.ML.Data;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;

namespace FootballScorePrediction.Services.Ml.Providers
{
    public class PredictionService : IPredictionService
    {
        private IFeatureRepository _featureRepository;
        private IMlHelpers _helpers;

        public PredictionService(IMlHelpers helpers)
        {
            _helpers = helpers;
        }

        public ResultOutputMl PredictSpecifyModelPath(AllStatsForResultTesting input, string modelPath, MLContext mlContext)
        {

            // Create new MLContext
            //  MLContext mlContext = new MLContext();
            ITransformer mlModel = null;
            ResultOutputMl result = new ResultOutputMl();

            var derp = input.GetType().Name;

                mlModel = mlContext.Model.Load(modelPath, out var modelInputSchema);
                var predEngine = mlContext.Model.CreatePredictionEngine<AllStatsForResultTesting, ResultOutputMl>(mlModel);
                result = predEngine.Predict(input);


            return result;

        }

        public ResultOutputMl PredictSpecifyFromDbModel(AllStatsForResultTesting input, byte[] model, MLContext mlContext)
        {

            ResultOutputMl result = new ResultOutputMl();

            ITransformer mlModel;
            using (var stream = new MemoryStream(model))
            {
                mlModel = mlContext.Model.Load(stream, out var schema);
            }

            //mlModel = mlContext.Model.Load(modelPath, out var modelInputSchema);
            var predEngine = mlContext.Model.CreatePredictionEngine<AllStatsForResultTesting, ResultOutputMl>(mlModel);
            result = predEngine.Predict(input);


            return result;
        }

        public GoalScoreOutputMl PredictGoalScoreFromDbModel(AllStatsForGoalScoreTesting input, byte[] model, MLContext mlContext)
        {

            GoalScoreOutputMl result = new GoalScoreOutputMl();

            try
            {

                ITransformer mlModel;
                using (var stream = new MemoryStream(model))
                {
                    mlModel = mlContext.Model.Load(stream, out var schema);
                }

                //mlModel = mlContext.Model.Load(modelPath, out var modelInputSchema);
                var predEngine = mlContext.Model.CreatePredictionEngine<AllStatsForGoalScoreTesting, GoalScoreOutputMl>(mlModel);
                result = predEngine.Predict(input);
            }
            catch (Exception ex)
            {
                var error = ex;
            }


            return result;
        }


        public ResultOutputMl PredictSpecifyFromDbModelAndDataView(dynamic inputObject, byte[] model, DataViewSchema dataViewSchema, MLContext mlContext)
        {

            ResultOutputMl result = new ResultOutputMl();

            try
            {

                var derp = (ExpandoObject)ToExpandoObject(inputObject);

                ITransformer mlModel;
                using (var stream = new MemoryStream(model))
                {
                    mlModel = mlContext.Model.Load(stream, out var schema);
                }

                // Create runtime type from fields and types in a DataViewSchema
                var runtimeType = _helpers.CreateType(dataViewSchema);

                dynamic dynamicPredictionEngine;
                var genericPredictionMethod = mlContext.Model.GetType().GetMethod("CreatePredictionEngine", new[] { typeof(ITransformer), typeof(DataViewSchema) });
                var predictionMethod = genericPredictionMethod.MakeGenericMethod(runtimeType, typeof(ResultOutputMl));
                dynamicPredictionEngine = predictionMethod.Invoke(mlContext.Model, new object[] { mlModel, dataViewSchema });

                var predictMethod = dynamicPredictionEngine.GetType().GetMethod("Predict", new[] { runtimeType });
                var predict = predictMethod.Invoke(dynamicPredictionEngine, new[] { derp });

                result = predict;
            }
            catch (Exception ex)
            {
                var derp = ex;
            }

            return result;
        }


        public string PredictDbDbModelWithDynamicFeatures(MLContext mlContext, byte[] mlNetModel, dynamic feature, string labelName)
        {
            //MLContext mlContext = new MLContext();
            string randomCsvFileName = @$"D:\FootballScorePrediction\Working-Directory\{Guid.NewGuid().ToString()}.csv";

            List<dynamic> features = new List<dynamic>();
            features.Add(feature);

            //byte[] mlNetModel = _savedResultModelRepository.GetUntestedModels().Where(x => x.StoredProcedureName == "OP_New_Stats_Test").Where(x => x.Model != null).FirstOrDefault()?.Model;
            //List<dynamic> features = _featureRepository.GetFeaturesByStoredProcedure("OP_New_Stats_Test");

            JsonSerializerOptions _options = new JsonSerializerOptions() { DefaultIgnoreCondition = JsonIgnoreCondition.Never, WriteIndented = false };
            var trainDataJson = System.Text.Json.JsonSerializer.Serialize(features, _options);

            DataTable bestPFIResultsTrainTable = JsonConvert.DeserializeObject<DataTable>(trainDataJson);
            string trainDataCsv = _helpers.DataTableToCSV(bestPFIResultsTrainTable, char.Parse(","));

            File.WriteAllText(randomCsvFileName, trainDataCsv);

            var inference = mlContext.Auto().InferColumns(randomCsvFileName, labelColumnName: labelName, separatorChar: ',', groupColumns: false);
            var loader = mlContext.Data.CreateTextLoader(inference.TextLoaderOptions);

            IDataView trainDataView = loader.Load(randomCsvFileName);


            ITransformer mlModel;
            using (var stream = new MemoryStream(mlNetModel))
            {
                mlModel = mlContext.Model.Load(stream, out var schema);
            }

            var predictionDV = mlModel.Transform(trainDataView);
            var predictionList = mlContext.Data.CreateEnumerable<GoalScoreOutputMl>(predictionDV, false).ToList();

            File.Delete(randomCsvFileName);

            return predictionList[0].Prediction;
        }

        public string PredictGoalScoreModelWithDynamicFeatures(MLContext mlContext, dynamic feature, string labelName, string modelPath)
        {
            string modelFullpath = Path.GetFullPath(modelPath);


            string prediction = "";
            string randomCsvFileName = @$"D:\FootballScorePrediction\Working-Directory\{Guid.NewGuid().ToString()}.csv";

            List<dynamic> features = new List<dynamic>();
            features.Add(feature);

            JsonSerializerOptions _options = new JsonSerializerOptions() { DefaultIgnoreCondition = JsonIgnoreCondition.Never, WriteIndented = false };
            var trainDataJson = System.Text.Json.JsonSerializer.Serialize(features, _options);
            try
            {

                DataTable bestPFIResultsTrainTable = JsonConvert.DeserializeObject<DataTable>(trainDataJson);
                string trainDataCsv = DataTableToCSV(bestPFIResultsTrainTable, char.Parse(","));

                File.WriteAllText(randomCsvFileName, trainDataCsv);

                var inference = mlContext.Auto().InferColumns(randomCsvFileName, labelColumnName: labelName, separatorChar: ',', groupColumns: false);
                var loader = mlContext.Data.CreateTextLoader(inference.TextLoaderOptions);

                IDataView trainDataView = loader.Load(randomCsvFileName);


                ITransformer mlModel;
                mlModel = mlContext.Model.Load(modelFullpath, out var modelInputSchema);

                var predictionDV = mlModel.Transform(trainDataView);
                var predictionList = mlContext.Data.CreateEnumerable<GoalScoreOutputMl>(predictionDV, false).ToList();

                File.Delete(randomCsvFileName);

                prediction = predictionList[0].Prediction.ToString();
            }
            catch (Exception ex)
            {
                var derp = ex;
            }

            return prediction;
        }

        public string PredictResultModelWithDynamicFeatures(MLContext mlContext, dynamic feature, string labelName, string modelPath)
        {
            string modelFullpath = Path.GetFullPath(modelPath);

            string prediction = "";
            string randomCsvFileName = @$"D:\FootballScorePrediction\Working-Directory\{Guid.NewGuid().ToString()}.csv";

            List<dynamic> features = new List<dynamic>();
            features.Add(feature);

            JsonSerializerOptions _options = new JsonSerializerOptions() { DefaultIgnoreCondition = JsonIgnoreCondition.Never, WriteIndented = false };
            var trainDataJson = System.Text.Json.JsonSerializer.Serialize(features, _options);
            try
            {

                DataTable bestPFIResultsTrainTable = JsonConvert.DeserializeObject<DataTable>(trainDataJson);


           


                string trainDataCsv = DataTableToCSV(bestPFIResultsTrainTable, char.Parse(","));

                File.WriteAllText(randomCsvFileName, trainDataCsv);

                var inference = mlContext.Auto().InferColumns(randomCsvFileName, labelColumnName: labelName, separatorChar: ',', groupColumns: false);
                var loader = mlContext.Data.CreateTextLoader(inference.TextLoaderOptions);

                

                IDataView trainDataView = loader.Load(randomCsvFileName);


                ITransformer mlModel;
                mlModel = mlContext.Model.Load(modelFullpath, out var modelInputSchema);

                var predictionDV = mlModel.Transform(trainDataView);
                var predictionList = mlContext.Data.CreateEnumerable<ResultOutputMl>(predictionDV, false).ToList();

                File.Delete(randomCsvFileName);

                prediction = predictionList[0].Prediction.ToString();
            }
            catch (Exception ex)
            {
                var derp = ex;
            }

            return prediction;
        }

        public dynamic ToExpandoObject(object value)
        {
            IDictionary<string, object> dapperRowProperties = value as IDictionary<string, object>;

            IDictionary<string, object> expando = new ExpandoObject();

            foreach (KeyValuePair<string, object> property in dapperRowProperties)
                expando.Add(property.Key, property.Value);

            return expando as ExpandoObject;
        }

        public string DataTableToCSV(DataTable datatable, char seperator)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < datatable.Columns.Count; i++)
            {
                sb.Append(datatable.Columns[i]);
                if (i < datatable.Columns.Count - 1)
                    sb.Append(seperator);
            }
            sb.AppendLine();
            foreach (DataRow dr in datatable.Rows)
            {
                for (int i = 0; i < datatable.Columns.Count; i++)
                {
                    sb.Append(dr[i].ToString());

                    if (i < datatable.Columns.Count - 1)
                        sb.Append(seperator);
                }
                sb.AppendLine();
            }
            return sb.ToString();
        }

    }
}
