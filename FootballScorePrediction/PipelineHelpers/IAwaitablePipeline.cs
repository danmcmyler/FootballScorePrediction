using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FootballScorePrediction.PipelineHelpers
{
    public interface IAwaitablePipeline<TOutput>
    {
        Task<TOutput> Execute(object input);
    }
}
