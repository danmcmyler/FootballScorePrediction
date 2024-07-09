using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballScorePrediction.Data.Local.IRepos
{
    public interface IFeatureRepository
    {
        dynamic GetFeaturesByStoredProcedure(string storedProcedureName);
    }
}
