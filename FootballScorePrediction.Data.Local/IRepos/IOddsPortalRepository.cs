using FootballScorePrediction.Data.Local.Domain;
using FootballScorePrediction.Data.Local.Repos;
using FootballScorePrediction.Services.Dtos.OddsPortal;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FootballScorePrediction.Data.Local.IRepos
{
    public interface IOddsPortalRepository
    {
        OddsPortalMatch AddOddsPortalMatch(OddsPortalMatch match);
        List<OddsPortalMatch> GetAllMatches();
        List<OddsPortalBookMaker> GetBookies();
        void DeleteOddsPortalMatchById(int id);
        //PFIProccessingJob GetPfiProccessingJobById(int id);
        //PFIProccessingJob AddPFIJob(PFIProccessingJob pfiJob);
        //dynamic GetFeaturesByStoredProcedure(string storedProcedureName);
    }
}
