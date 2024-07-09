using FootballScorePrediction.Services.Dtos.OddsPortal;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace FootballScorePrediction.Services.Interfaces
{
    public interface IOddsPortalDataImportService
    {
        Task<List<string>> GetOddsPortalMatchLinksByLeagueId(string leagueId);
        OddsPortalMatchDto GetMatchData(string eventDataJson);
        List<OddsPortalBookMakerDto> GetBookies(string eventDataJson);
        Task<List<OddsPortalOneTwoOddsDto>> GetOneTwoStats(string statsJson, List<OddsPortalBookMakerDto> bookMakers);
        Task<List<OddsPortalDrawNoBetOddsDto>> GetDrawNoBetStats(string statsJson, List<OddsPortalBookMakerDto> bookMakers);
        Task<List<OddsPortalBothTeamsScoreOddsDto>> GetBothTeamScoreStats(string statsJson, List<OddsPortalBookMakerDto> bookMakers);
        Task<List<OddsPortalAsianHandicapOddsDto>> GetAsianHandicapStats(string statsJson, List<OddsPortalBookMakerDto> bookMakers);
        Task<List<OddsPortalEuropeanHandicapOddsDto>> GetEuropeanHandicapStats(string statsJson, List<OddsPortalBookMakerDto> bookMakers);
        Task<List<OddsPortalOverUnderOddsDto>> GetOverUnderStats(string statsJson, List<OddsPortalBookMakerDto> bookMakers);
        Task<List<OddsPortalCorrectScoreOddsDto>> GetCorrectScoreStats(string statsJson, List<OddsPortalBookMakerDto> bookMakers);

        Task<List<string>> GetOddsPortalLiveMatchLinksByLeagueId(string leagueId);
        Task<OddsPortalMatchDto> ProcessLiveOddsPortalmatchLink(string matchUrl, List<OddsPortalBookMakerDto> bookMakers, string leagueId);

        Task<OddsPortalMatchDto> ProcessOddsPortalmatchLink(string matchUrl, List<OddsPortalBookMakerDto> bookMakers, string leagueId);
    }
}
