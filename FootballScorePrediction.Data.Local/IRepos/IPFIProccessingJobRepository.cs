using FootballScorePrediction.Data.Local.Domain;
using System.Linq;
using System.Threading.Tasks;

namespace FootballScorePrediction.Data.Local.IRepos
{
    public interface IPFIProccessingJobRepository : IRepository<PFIProccessingJob>
    {
        PFIProccessingJob UpdatePFIJob(PFIProccessingJob pfiJob);
        PFIProccessingJob GetPfiProccessingJobById(int id);
        PFIProccessingJob AddPFIJob(PFIProccessingJob pfiJob);
        //dynamic GetFeaturesByStoredProcedure(string storedProcedureName);
    }
}
