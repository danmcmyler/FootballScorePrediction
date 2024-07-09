using System;
using System.Collections.Generic;
using System.Text;

namespace FootballScorePrediction.Services.Ml.Dtos
{
    public class TrainerDto
    {
        public int TrainerId { get; set; }
        public string TrainerName { get; set; }
        public string TrainerType { get; set; }

        public bool PairWiseCoupling { get; set; }
        public bool OneVsAll { get; set; }
        public bool Binary { get; set; }
        public bool MultiClassification { get; set; }
    }
}
