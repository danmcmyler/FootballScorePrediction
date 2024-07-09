using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace FootballScorePrediction.Services.Interfaces
{
    public interface IJobSchedulingService
    {

        Task InitializeJobs();
    }
}
