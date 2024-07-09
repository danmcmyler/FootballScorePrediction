using FootballScorePrediction.Data.Local.Domain;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FootballScorePrediction.Data.Local.IRepos
{
    public interface IPFIJobSavedResultModelRepository : IRepository<PFIJobSavedModel>
    {
        List<PFIJobSavedModel> GetUntestedModels();
        PFIJobSavedModel AddSavedModel(PFIJobSavedModel savedModel);
        List<PFIJobSavedModel> AddSavedModels(List<PFIJobSavedModel> savedModels);
        PFIJobSavedModel UpdateSavedModel(PFIJobSavedModel savedModel);
    }
}
