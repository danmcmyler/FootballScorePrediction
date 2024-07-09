using FootballScorePrediction.Data.Local.Domain.ModelTesting;
using FootballScorePrediction.Services.Ml.Dtos;
using FootballScorePrediction.Services.Ml.Dtos.Prediction;
using Microsoft.ML;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballScorePrediction.Services.Ml.Interfaces
{
    public interface IPredictionService
    {
        ResultOutputMl PredictSpecifyModelPath(AllStatsForResultTesting input, string modelPath, MLContext mlContext);
        ResultOutputMl PredictSpecifyFromDbModel(AllStatsForResultTesting input, byte[] model, MLContext mlContext);
        ResultOutputMl PredictSpecifyFromDbModelAndDataView(dynamic inputObject, byte[] model, DataViewSchema dataViewSchema, MLContext mlContext);
        GoalScoreOutputMl PredictGoalScoreFromDbModel(AllStatsForGoalScoreTesting input, byte[] model, MLContext mlContext);
        string PredictDbDbModelWithDynamicFeatures(MLContext mlContext, byte[] mlNetModel, dynamic features, string labelName);
        string PredictGoalScoreModelWithDynamicFeatures(MLContext mlContext, dynamic feature, string labelName, string modelPath);

        string PredictResultModelWithDynamicFeatures(MLContext mlContext, dynamic feature, string labelName, string modelPath);
    }
}
