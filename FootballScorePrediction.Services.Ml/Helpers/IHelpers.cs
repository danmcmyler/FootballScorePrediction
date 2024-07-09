using FootballScorePrediction.Data.Local.Domain;
using FootballScorePrediction.Services.Ml.Dtos;
using Microsoft.ML;
using Microsoft.ML.AutoML;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace FootballScorePrediction.Services.Ml.Helpers
{
    public interface IMlHelpers
    {
        public List<dynamic> HandleNullFeatures(List<dynamic> featureData, bool deleteNullCols);
        IDataView DynamicListToDataView(List<dynamic> featureData, MLContext mlContext);
        MulticlassClassificationTrainer GetTrainer(int trainerId);
        public string DataTableToCSV(DataTable datatable, char seperator);
        Type CreateType(DataViewSchema dataViewSchema);
    }
}
