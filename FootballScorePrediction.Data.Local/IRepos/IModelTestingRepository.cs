using FootballScorePrediction.Data.Local.Domain.ModelTesting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballScorePrediction.Data.Local.IRepos
{
    public interface IModelTestingRepository
    {
        Task<List<AllStatsForResultTesting>> GetAllStatsForResultTestingByLeagueSeasonId(string leagueId, string seasonId);
        Task<List<AllStatsForResultTesting>> GetAllStatsForResultTestingByLeagueId(string leagueId);

        Task<List<AllStatsForGoalScoreTesting>> GetAllStatsForGoalScoreTestingByLeagueSeasonId(string leagueId, string seasonId);
        Task<List<AllStatsForGoalScoreTesting>> GetAllStatsForGoalScoreTestingByLeagueId(string leagueId);

        Task<List<dynamic>> GetDynamicStatsForTestingByStoredProcedureName(string storedProcedureName);
      
    }
}
