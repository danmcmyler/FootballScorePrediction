using Dapper;
using FootballScorePrediction.Data.Local.Context;
using FootballScorePrediction.Data.Local.IRepos;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballScorePrediction.Data.Local.Repos
{
    public class FeatureRepository : IFeatureRepository
    {
        private readonly IConfiguration configuration;

        public FeatureRepository(IConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public dynamic GetFeaturesByStoredProcedure(string storedProcedureName)
        {
            dynamic features = null;

            try
            {
                var sql = $"EXECUTE {storedProcedureName}";
                using (var connection = new SqlConnection(configuration.GetConnectionString("DefaultConnection")))
                {
                    connection.Open();
                    var result = connection.Query<dynamic>(sql, commandTimeout: 300); // Set the timeout in seconds (e.g., 5 minutes)
                    features = result;
                }
            }
            catch (Exception ex)
            {
                var error = ex;
            }
            return features;
        }

    }
}
