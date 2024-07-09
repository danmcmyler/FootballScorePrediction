using AutoMapper;
using FootballScorePrediction.Services.Dtos;
using FootballScorePrediction.Services.Dtos.OddsPortal;
using FootballScorePrediction.Services.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FootballScorePrediction.Services.AutoMapper
{
    public class ServiceMappings : Profile
    {
        public ServiceMappings()
        {
            //external data
            CreateMap<WhoScoredHeadToHeadTeamStatsResponseDto, WhoScoredHeadToHeadTeamStatsDto>()

                .ForMember(x => x.RegionId, opts => opts.MapFrom(source => source.HomeF9StageStats[0].RegionId))
                .ForMember(x => x.RegionCode, opts => opts.MapFrom(source => source.HomeF9StageStats[0].RegionCode))
                .ForMember(x => x.TournamentId, opts => opts.MapFrom(source => source.HomeF9StageStats[0].TournamentId))
                .ForMember(x => x.TournamentName, opts => opts.MapFrom(source => source.HomeF9StageStats[0].TournamentName))
                .ForMember(x => x.StageId, opts => opts.MapFrom(source => source.HomeF9StageStats[0].StageId))


                 //Team 1 Stage Stats
                 .ForMember(destination => destination.Team1Id, opts => opts.MapFrom(source => source.HomeTeamId))
                 .ForMember(destination => destination.Team1Name, opts => opts.MapFrom(source => source.HomeTeamName))
                 .ForMember(destination => destination.Team1GamesPlayed, opts => opts.MapFrom(source => source.HomeF9StageStats[0].GamesPlayed))
                 .ForMember(destination => destination.Team1Goals, opts => opts.MapFrom(source => source.HomeF9StageStats[0].Goals))
                 .ForMember(destination => destination.Team1Yellow, opts => opts.MapFrom(source => source.HomeF9StageStats[0].Yellow))
                 .ForMember(destination => destination.Team1Red, opts => opts.MapFrom(source => source.HomeF9StageStats[0].Red))
                 .ForMember(destination => destination.Team1TotalPasses, opts => opts.MapFrom(source => source.HomeF9StageStats[0].TotalPasses))
                 .ForMember(destination => destination.Team1Possession, opts => opts.MapFrom(source => source.HomeF9StageStats[0].Possession))
                 .ForMember(destination => destination.Team1AccuratePasses, opts => opts.MapFrom(source => source.HomeF9StageStats[0].AccuratePasses))
                 .ForMember(destination => destination.Team1AerialWon, opts => opts.MapFrom(source => source.HomeF9StageStats[0].AerialWon))
                 .ForMember(destination => destination.Team1AerialLost, opts => opts.MapFrom(source => source.HomeF9StageStats[0].AerialLost))
                 .ForMember(destination => destination.Team1Rating, opts => opts.MapFrom(source => source.HomeF9StageStats[0].Rating))
                 .ForMember(destination => destination.Team1ShotsConcededIBox, opts => opts.MapFrom(source => source.HomeF9StageStats[0].ShotsConcededIBox))
                 .ForMember(destination => destination.Team1ShotsConcededOBox, opts => opts.MapFrom(source => source.HomeF9StageStats[0].ShotsConcededOBox))
                 .ForMember(destination => destination.Team1TotalTackle, opts => opts.MapFrom(source => source.HomeF9StageStats[0].TotalTackle))
                 .ForMember(destination => destination.Team1Interceptions, opts => opts.MapFrom(source => source.HomeF9StageStats[0].Interceptions))
                 .ForMember(destination => destination.Team1Fouls, opts => opts.MapFrom(source => source.HomeF9StageStats[0].Fouls))
                 .ForMember(destination => destination.Team1WasFouled, opts => opts.MapFrom(source => source.HomeF9StageStats[0].WasFouled))
                 .ForMember(destination => destination.Team1TotalShots, opts => opts.MapFrom(source => source.HomeF9StageStats[0].TotalShots))
                 .ForMember(destination => destination.Team1ShotsBlocked, opts => opts.MapFrom(source => source.HomeF9StageStats[0].ShotsBlocked))
                 .ForMember(destination => destination.Team1ShotsOnTarget, opts => opts.MapFrom(source => source.HomeF9StageStats[0].ShotsOnTarget))
                 .ForMember(destination => destination.Team1Dribbles, opts => opts.MapFrom(source => source.HomeF9StageStats[0].Dribbles))
                 .ForMember(destination => destination.Team1Offsides, opts => opts.MapFrom(source => source.HomeF9StageStats[0].Offsides))
                 .ForMember(destination => destination.Team1Corners, opts => opts.MapFrom(source => source.HomeF9StageStats[0].Corners))
                 .ForMember(destination => destination.Team1Dispossesed, opts => opts.MapFrom(source => source.HomeF9StageStats[0].Dispossesed))
                 .ForMember(destination => destination.Team1TotalClearance, opts => opts.MapFrom(source => source.HomeF9StageStats[0].TotalClearance))
                 .ForMember(destination => destination.Team1Turnover, opts => opts.MapFrom(source => source.HomeF9StageStats[0].Turnover))
                   //Team 2  Stage Stats
                 .ForMember(destination => destination.Team2Id, opts => opts.MapFrom(source => source.HomeTeamId))
                 .ForMember(destination => destination.Team2Name, opts => opts.MapFrom(source => source.HomeTeamName))
                 .ForMember(destination => destination.Team2GamesPlayed, opts => opts.MapFrom(source => source.HomeF9StageStats[0].GamesPlayed))
                 .ForMember(destination => destination.Team2Goals, opts => opts.MapFrom(source => source.HomeF9StageStats[0].Goals))
                 .ForMember(destination => destination.Team2Yellow, opts => opts.MapFrom(source => source.HomeF9StageStats[0].Yellow))
                 .ForMember(destination => destination.Team2Red, opts => opts.MapFrom(source => source.HomeF9StageStats[0].Red))
                 .ForMember(destination => destination.Team2TotalPasses, opts => opts.MapFrom(source => source.HomeF9StageStats[0].TotalPasses))
                 .ForMember(destination => destination.Team2Possession, opts => opts.MapFrom(source => source.HomeF9StageStats[0].Possession))
                 .ForMember(destination => destination.Team2AccuratePasses, opts => opts.MapFrom(source => source.HomeF9StageStats[0].AccuratePasses))
                 .ForMember(destination => destination.Team2AerialWon, opts => opts.MapFrom(source => source.HomeF9StageStats[0].AerialWon))
                 .ForMember(destination => destination.Team2AerialLost, opts => opts.MapFrom(source => source.HomeF9StageStats[0].AerialLost))
                 .ForMember(destination => destination.Team2Rating, opts => opts.MapFrom(source => source.HomeF9StageStats[0].Rating))
                 .ForMember(destination => destination.Team2ShotsConcededIBox, opts => opts.MapFrom(source => source.HomeF9StageStats[0].ShotsConcededIBox))
                 .ForMember(destination => destination.Team2ShotsConcededOBox, opts => opts.MapFrom(source => source.HomeF9StageStats[0].ShotsConcededOBox))
                 .ForMember(destination => destination.Team2TotalTackle, opts => opts.MapFrom(source => source.HomeF9StageStats[0].TotalTackle))
                 .ForMember(destination => destination.Team2Interceptions, opts => opts.MapFrom(source => source.HomeF9StageStats[0].Interceptions))
                 .ForMember(destination => destination.Team2Fouls, opts => opts.MapFrom(source => source.HomeF9StageStats[0].Fouls))
                 .ForMember(destination => destination.Team2WasFouled, opts => opts.MapFrom(source => source.HomeF9StageStats[0].WasFouled))
                 .ForMember(destination => destination.Team2TotalShots, opts => opts.MapFrom(source => source.HomeF9StageStats[0].TotalShots))
                 .ForMember(destination => destination.Team2ShotsBlocked, opts => opts.MapFrom(source => source.HomeF9StageStats[0].ShotsBlocked))
                 .ForMember(destination => destination.Team2ShotsOnTarget, opts => opts.MapFrom(source => source.HomeF9StageStats[0].ShotsOnTarget))
                 .ForMember(destination => destination.Team2Dribbles, opts => opts.MapFrom(source => source.HomeF9StageStats[0].Dribbles))
                 .ForMember(destination => destination.Team2Offsides, opts => opts.MapFrom(source => source.HomeF9StageStats[0].Offsides))
                 .ForMember(destination => destination.Team2Corners, opts => opts.MapFrom(source => source.HomeF9StageStats[0].Corners))
                 .ForMember(destination => destination.Team2Dispossesed, opts => opts.MapFrom(source => source.HomeF9StageStats[0].Dispossesed))
                 .ForMember(destination => destination.Team2TotalClearance, opts => opts.MapFrom(source => source.HomeF9StageStats[0].TotalClearance))
                 .ForMember(destination => destination.Team2Turnover, opts => opts.MapFrom(source => source.HomeF9StageStats[0].Turnover));




            CreateMap<OddsPortalMatch, OddsPortalMatchDto>();
            CreateMap<OddsPortalBookMaker, OddsPortalBookMakerDto>();
            CreateMap<OddsPortalAsianHandicapOdds, OddsPortalAsianHandicapOddsDto>();
            CreateMap<OddsPortalBothTeamsScoreOdds, OddsPortalBothTeamsScoreOddsDto>();
            CreateMap<OddsPortalCorrectScoreOdds, OddsPortalCorrectScoreOddsDto>();
            CreateMap<OddsPortalDrawNoBetOdds, OddsPortalDrawNoBetOddsDto>();
            CreateMap<OddsPortalEuropeanHandicapOdds, OddsPortalEuropeanHandicapOddsDto>();
            CreateMap<OddsPortalOneTwoOdds, OddsPortalOneTwoOddsDto>();
            CreateMap<OddsPortalOverUnderOdds, OddsPortalOverUnderOddsDto>();

            CreateMap<OddsPortalMatchDto, OddsPortalMatch>();
            CreateMap<OddsPortalBookMakerDto, OddsPortalBookMaker>();
            CreateMap<OddsPortalAsianHandicapOddsDto, OddsPortalAsianHandicapOdds>();
            CreateMap<OddsPortalBothTeamsScoreOddsDto, OddsPortalBothTeamsScoreOdds>();
            CreateMap<OddsPortalCorrectScoreOddsDto, OddsPortalCorrectScoreOdds>();
            CreateMap<OddsPortalDrawNoBetOddsDto, OddsPortalDrawNoBetOdds>();
            CreateMap<OddsPortalEuropeanHandicapOddsDto, OddsPortalEuropeanHandicapOdds>();
            CreateMap<OddsPortalOneTwoOddsDto, OddsPortalOneTwoOdds>();
            CreateMap<OddsPortalOverUnderOddsDto, OddsPortalOverUnderOdds>();




            //Team 1 Goal Stats
            // .ForMember(destination => destination.GoalCornerHeaderNo, opts => opts.MapFrom(source => source.HomeGoalTypeStat.FirstOrDefault(x => x[0].First().ToString() == "goal" && (string)x[1].First().ToString() == "corner" && (string)x[2].First().ToString() == "header").ToList().Skip(3).Take(1).First()));







            //.ForMember(destination => destination.Team1NoGamesPlayed, opts => opts.MapFrom(source => source.HomeF9StageStats[0].GamesPlayed))
            //.ForMember(destination => destination.Team1NoHomeGamesPlayed, opts => opts.MapFrom(source => source.HomePlayed[0]))
            //.ForMember(destination => destination.Team1NoAwayGamesPlayed, opts => opts.MapFrom(source => source.HomePlayed[1]))
            //.ForMember(destination => destination.Team1TotalPasses, opts => opts.MapFrom(source => source.HomeF9StageStats[0].TotalPasses))
            //.ForMember(destination => destination.Team1TotalShots, opts => opts.MapFrom(source => source.HomeF9StageStats[0].TotalShots));
            //.ForMember(destination => destination.Team1NoGoals, opts => opts.MapFrom(source => source.HomeF9StageStats[0].Goals))
            //.ForMember(destination => destination.Team1NoYellows, opts => opts.MapFrom(source => source.HomeF9StageStats[0].Yellow))
            //.ForMember(destination => destination.Team1NoReds, opts => opts.MapFrom(source => source.HomeF9StageStats[0].Red))

            //.ForMember(destination => destination.Team1TotalPossession, opts => opts.MapFrom(source => source.HomeF9StageStats[0].Possession))
            //.ForMember(destination => destination.Team1TotalAccuratePasses, opts => opts.MapFrom(source => source.HomeF9StageStats[0].AccuratePasses))
            //.ForMember(destination => destination.Team1TotalAerialsWon, opts => opts.MapFrom(source => source.HomeF9StageStats[0].AerialWon))
            //.ForMember(destination => destination.Team1TotalAerialsLost, opts => opts.MapFrom(source => source.HomeF9StageStats[0].AerialLost))
            //.ForMember(destination => destination.Team1TotalRating, opts => opts.MapFrom(source => source.HomeF9StageStats[0].Rating))
            //.ForMember(destination => destination.Team1TotalShotsConcededInBox, opts => opts.MapFrom(source => source.HomeF9StageStats[0].ShotsConcededIBox))
            //.ForMember(destination => destination.Team1TotalshotsConcededOutOfBox, opts => opts.MapFrom(source => source.HomeF9StageStats[0].ShotsConcededOBox))
            //.ForMember(destination => destination.Team1TotalTackles, opts => opts.MapFrom(source => source.HomeF9StageStats[0].TotalTackle))
            //.ForMember(destination => destination.Team1TotalInterceptions, opts => opts.MapFrom(source => source.HomeF9StageStats[0].Interceptions))
            //.ForMember(destination => destination.Team1TotalFouls, opts => opts.MapFrom(source => source.HomeF9StageStats[0].Fouls))
            //.ForMember(destination => destination.Team1TotalFoulsConceded, opts => opts.MapFrom(source => source.HomeF9StageStats[0].WasFouled))

            //.ForMember(destination => destination.Team1TotalShotsBlocked, opts => opts.MapFrom(source => source.HomeF9StageStats[0].ShotsBlocked))
            //.ForMember(destination => destination.Team1TotalShotsOnTarget, opts => opts.MapFrom(source => source.HomeF9StageStats[0].ShotsOnTarget))
            //.ForMember(destination => destination.Team1TotalDribbles, opts => opts.MapFrom(source => source.HomeF9StageStats[0].Dribbles))
            //.ForMember(destination => destination.Team1TotalOffsides, opts => opts.MapFrom(source => source.HomeF9StageStats[0].Offsides))
            //.ForMember(destination => destination.Team1TotalCorners, opts => opts.MapFrom(source => source.HomeF9StageStats[0].Corners))
            //.ForMember(destination => destination.Team1TotalThrowIns, opts => opts.MapFrom(source => source.HomeF9StageStats[0].Throws))
            //.ForMember(destination => destination.Team1TotalTimesDispossessed, opts => opts.MapFrom(source => source.HomeF9StageStats[0].Dispossesed))
            //.ForMember(destination => destination.Team1TotalTurnOver, opts => opts.MapFrom(source => source.HomeF9StageStats[0].Turnover))

            //.ForMember(destination => destination.Team1TotalLeftWingAttacks, opts => opts.MapFrom(source => source.HomeTouchChannelsStat[0]))
            //.ForMember(destination => destination.Team1TotalCenterAttacks, opts => opts.MapFrom(source => source.HomeTouchChannelsStat[1]))
            //.ForMember(destination => destination.Team1TotalRightWingAttacks, opts => opts.MapFrom(source => source.HomeTouchChannelsStat[2]))

            //.ForMember(destination => destination.Team1TotalLeftWingAttacks, opts => opts.MapFrom(source => source.AwayTouchChannelsStat[2]))
            //.ForMember(destination => destination.Team1TotalCenterAttacks, opts => opts.MapFrom(source => source.AwayTouchChannelsStat[1]))
            //.ForMember(destination => destination.Team1TotalRightWingAttacks, opts => opts.MapFrom(source => source.AwayTouchChannelsStat[0]));



        }
    }
}


