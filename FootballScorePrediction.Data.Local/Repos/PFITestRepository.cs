using Dapper;
using FootballScorePrediction.Data.Local.Context;
using FootballScorePrediction.Data.Local.Domain;
using FootballScorePrediction.Data.Local.IRepos;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System.Linq;

namespace FootballScorePrediction.Data.Local.Repos
{
    public class PFITestRepository : Repository<PFITest>, IPFITestRepository
    {
        private readonly IConfiguration configuration;
        private readonly FootballScorePredictionContext _dbContext;

        public PFITestRepository(IConfiguration configuration, FootballScorePredictionContext dbContext) : base(dbContext)
        {
            this.configuration = configuration;
            _dbContext = dbContext;
        }

    }
}
