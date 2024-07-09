using FootballScorePrediction.Services.Dtos.OddsPortal;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace FootballScorePrediction.Services.Interfaces
{
    public interface IOddsPortalService
    {
        List<OddsPortalBookMakerDto> GetBookies();
        OddsPortalMatchDto Addmatch(OddsPortalMatchDto match);
        List<OddsPortalMatchDto> GetAllMatches();
        void DeleteMatchById(int oddsportalMatchId);
        string GetLeagueIdByMatchUrl(string baseUrl);
    }
}
