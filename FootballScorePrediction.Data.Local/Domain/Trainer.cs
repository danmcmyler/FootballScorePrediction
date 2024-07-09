using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace FootballScorePrediction.Data.Local.Domain
{
    public class Trainer
    {
        [Key]
        public int TrainerId { get; set; }
        public string TrainerName { get; set; }
        public string TrainerType { get; set; }

        public bool PairWiseCoupling { get; set; }
        public bool OneVsAll { get; set; }
    }
}
