using System;
using System.Collections.Generic;
using System.Text;

namespace FootballScorePrediction.Services.Dtos
{
    public class WhoScoredHeadToHeadTeamStatsDto
    {
       

   

        //Global Stage Stats
        public int RegionId { get; set; }
        public string RegionCode { get; set; }
        public int TournamentId { get; set; }
        public string TournamentName { get; set; }
        public int StageId { get; set; }


        // Team1 Stage Stats
        public int Team1Id { get; set; }
        public string Team1Name { get; set; }

        public int Team1GamesPlayed { get; set; }
        public int Team1Goals { get; set; }
        public int Team1Yellow { get; set; }
        public int Team1Red { get; set; }
        public int Team1TotalPasses { get; set; }
        public double Team1Possession { get; set; }
        public int Team1AccuratePasses { get; set; }
        public int Team1AerialWon { get; set; }
        public int Team1AerialLost { get; set; }
        public double Team1Rating { get; set; }
        public int Team1ShotsConcededIBox { get; set; }
        public int Team1ShotsConcededOBox { get; set; }
        public int Team1TotalTackle { get; set; }
        public int Team1Interceptions { get; set; }
        public int Team1Fouls { get; set; }
        public int Team1WasFouled { get; set; }
        public int Team1TotalShots { get; set; }
        public int Team1ShotsBlocked { get; set; }
        public int Team1ShotsOnTarget { get; set; }
        public int Team1Dribbles { get; set; }
        public int Team1Offsides { get; set; }
        public int Team1Corners { get; set; }
        public int Team1Dispossesed { get; set; }
        public int Team1TotalClearance { get; set; }
        public int Team1Turnover { get; set; }


        //Goal Type Stats
        public int Team1NoCornerHeaderGoals { get; set; }
        public int Team1NoCornerLeftFootGoals { get; set; }
        public int Team1NoCornerRightFootGoals { get; set; }
        public int Team1NoCornerOtherBodyPartGoals { get; set; }
        public int Team1NoCornerGoals { get; set; }

        public int Team1NoCrossedFreeKickHeaderGoals { get; set; }
        public int Team1NoCrossedFreeKickLeftFootGoals { get; set; }
        public int Team1NoCrossedFreeKickRightFootGoals { get; set; }
        public int Team1NoCrossedFreeKickOtherBodyPartGoals { get; set; }
        public int Team1NoCrossedFreeKickGoals { get; set; }

        public int Team1NoDirectFreeKickHeaderGoals { get; set; }
        public int Team1NoDirectFreeKickLeftFootGoals { get; set; }
        public int Team1NoDirectFreeKickRightFootGoals { get; set; }
        public int Team1NoDirectFreeKickOtherBodyPartGoals { get; set; }
        public int Team1NoDirectFreeKickGoals { get; set; }

        public int Team1NoOpenPlayHeaderGoals { get; set; }
        public int Team1NoOpenPlayLeftFootGoals { get; set; }
        public int Team1NoOpenPlayRightFootGoals { get; set; }
        public int Team1NoOpenPlayOtherBodyPartGoals { get; set; }
        public int Team1NoOpenPlayGoals { get; set; }

        public int Team1NoPenaltyHeaderGoals { get; set; }
        public int Team1NoPenaltyLeftFootGoals { get; set; }
        public int Team1NoPenaltyRightFootGoals { get; set; }
        public int Team1NoPenaltyOtherBodyPartGoals { get; set; }
        public int Team1NoPenaltyGoals { get; set; }

        //Miss Type Stats
        public int Team1NoCornerHeaderMisses { get; set; }
        public int Team1NoCornerLeftFootMisses { get; set; }
        public int Team1NoCornerRightFootMisses { get; set; }
        public int Team1NoCornerOtherBodyPartMisses { get; set; }
        public int Team1NoCornerMisses { get; set; }

        public int Team1NoCrossedFreeKickHeaderMisses { get; set; }
        public int Team1NoCrossedFreeKickLeftFootMisses { get; set; }
        public int Team1NoCrossedFreeKickRightFootMisses { get; set; }
        public int Team1NoCrossedFreeKickOtherBodyPartMisses { get; set; }
        public int Team1NoCrossedFreeKickMisses { get; set; }

        public int Team1NoDirectFreeKickHeaderMisses { get; set; }
        public int Team1NoDirectFreeKickLeftFootMisses { get; set; }
        public int Team1NoDirectFreeKickRightFootMisses { get; set; }
        public int Team1NoDirectFreeKickOtherBodyPartMisses { get; set; }
        public int Team1NoDirectFreeKickMisses { get; set; }

        public int Team1NoOpenPlayHeaderMisses { get; set; }
        public int Team1NoOpenPlayLeftFootMisses { get; set; }
        public int Team1NoOpenPlayRightFootMisses { get; set; }
        public int Team1NoOpenPlayOtherBodyPartMisses { get; set; }
        public int Team1NoOpenPlayMisses { get; set; }

        public int Team1NoPenaltyHeaderMisses { get; set; }
        public int Team1NoPenaltyLeftFootMisses { get; set; }
        public int Team1NoPenaltyRightFootMisses { get; set; }
        public int Team1NoPenaltyOtherBodyPartMisses { get; set; }
        public int Team1NoPenaltyMisses { get; set; }



        //Team2
        public int Team2Id { get; set; }
        public string Team2Name { get; set; }

        public int Team2GamesPlayed { get; set; }
        public int Team2Goals { get; set; }
        public int Team2Yellow { get; set; }
        public int Team2Red { get; set; }
        public int Team2TotalPasses { get; set; }
        public double Team2Possession { get; set; }
        public int Team2AccuratePasses { get; set; }
        public int Team2AerialWon { get; set; }
        public int Team2AerialLost { get; set; }
        public double Team2Rating { get; set; }
        public int Team2ShotsConcededIBox { get; set; }
        public int Team2ShotsConcededOBox { get; set; }
        public int Team2TotalTackle { get; set; }
        public int Team2Interceptions { get; set; }
        public int Team2Fouls { get; set; }
        public int Team2WasFouled { get; set; }
        public int Team2TotalShots { get; set; }
        public int Team2ShotsBlocked { get; set; }
        public int Team2ShotsOnTarget { get; set; }
        public int Team2Dribbles { get; set; }
        public int Team2Offsides { get; set; }
        public int Team2Corners { get; set; }
        public int Team2Dispossesed { get; set; }
        public int Team2TotalClearance { get; set; }
        public int Team2Turnover { get; set; }

        //Goal Type Stats
        public int Team2NoCornerHeaderGoals { get; set; }
        public int Team2NoCornerLeftFootGoals { get; set; }
        public int Team2NoCornerRightFootGoals { get; set; }
        public int Team2NoCornerOtherBodyPartGoals { get; set; }
        public int Team2NoCornerGoals { get; set; }

        public int Team2NoCrossedFreeKickHeaderGoals { get; set; }
        public int Team2NoCrossedFreeKickLeftFootGoals { get; set; }
        public int Team2NoCrossedFreeKickRightFootGoals { get; set; }
        public int Team2NoCrossedFreeKickOtherBodyPartGoals { get; set; }
        public int Team2NoCrossedFreeKickGoals { get; set; }

        public int Team2NoDirectFreeKickHeaderGoals { get; set; }
        public int Team2NoDirectFreeKickLeftFootGoals { get; set; }
        public int Team2NoDirectFreeKickRightFootGoals { get; set; }
        public int Team2NoDirectFreeKickOtherBodyPartGoals { get; set; }
        public int Team2NoDirectFreeKickGoals { get; set; }

        public int Team2NoOpenPlayHeaderGoals { get; set; }
        public int Team2NoOpenPlayLeftFootGoals { get; set; }
        public int Team2NoOpenPlayRightFootGoals { get; set; }
        public int Team2NoOpenPlayOtherBodyPartGoals { get; set; }
        public int Team2NoOpenPlayGoals { get; set; }

        public int Team2NoPenaltyHeaderGoals { get; set; }
        public int Team2NoPenaltyLeftFootGoals { get; set; }
        public int Team2NoPenaltyRightFootGoals { get; set; }
        public int Team2NoPenaltyOtherBodyPartGoals { get; set; }
        public int Team2NoPenaltyGoals { get; set; }

        //Miss Type Stats
        public int Team2NoCornerHeaderMisses { get; set; }
        public int Team2NoCornerLeftFootMisses { get; set; }
        public int Team2NoCornerRightFootMisses { get; set; }
        public int Team2NoCornerOtherBodyPartMisses { get; set; }
        public int Team2NoCornerMisses { get; set; }

        public int Team2NoCrossedFreeKickHeaderMisses { get; set; }
        public int Team2NoCrossedFreeKickLeftFootMisses { get; set; }
        public int Team2NoCrossedFreeKickRightFootMisses { get; set; }
        public int Team2NoCrossedFreeKickOtherBodyPartMisses { get; set; }
        public int Team2NoCrossedFreeKickMisses { get; set; }

        public int Team2NoDirectFreeKickHeaderMisses { get; set; }
        public int Team2NoDirectFreeKickLeftFootMisses { get; set; }
        public int Team2NoDirectFreeKickRightFootMisses { get; set; }
        public int Team2NoDirectFreeKickOtherBodyPartMisses { get; set; }
        public int Team2NoDirectFreeKickMisses { get; set; }

        public int Team2NoOpenPlayHeaderMisses { get; set; }
        public int Team2NoOpenPlayLeftFootMisses { get; set; }
        public int Team2NoOpenPlayRightFootMisses { get; set; }
        public int Team2NoOpenPlayOtherBodyPartMisses { get; set; }
        public int Team2NoOpenPlayMisses { get; set; }

        public int Team2NoPenaltyHeaderMisses { get; set; }
        public int Team2NoPenaltyLeftFootMisses { get; set; }
        public int Team2NoPenaltyRightFootMisses { get; set; }
        public int Team2NoPenaltyOtherBodyPartMisses { get; set; }
        public int Team2NoPenaltyMisses { get; set; }
















    }
}
