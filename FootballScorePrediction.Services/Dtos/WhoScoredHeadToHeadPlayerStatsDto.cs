using System;
using System.Collections.Generic;
using System.Text;

namespace FootballScorePrediction.Services.Dtos
{
    public class WhoScoredHeadToHeadPlayerStatsDto
    {
        public int WhoScoredMatchId { get; set; }
        public int WhoScoredPlayerId { get; set; }

        public string PlayerName { get; set; }
        public string PlayerPosition { get; set; }

        //summary
        public int Shots { get; set; }
        public int ShotsOnTarget { get; set; }
        public int KeyPasses { get; set; }
        public double PassAccuracy { get; set; }
        public int AerialsWon { get; set; }
        public int Touches { get; set; }
        public double Rating { get; set; }

        //Offensive
        public int Dribbles { get; set; }
        public int Fouled { get; set; }
        public int Offside { get; set; }
        public int Dispossessed { get; set; }
        public int BadlyControlled { get; set; }

        //Defensive
        public int Tackles { get; set; }
        public int Interceptions { get; set; }
        public int Clearances { get; set; }
        public int BlockedShots { get; set; }
        public int Fouls { get; set; }

        //passing
        public int Passes { get; set; }
        public int Crosses { get; set; }
        public int AccurateCrosses { get; set; }
        public int LongBalls { get; set; }
        public int AccurateLongBalls { get; set; }
        public int ThroughBalls { get; set; }
        public int AccurateThroughBalls { get; set; }

        //head to head (pre match accumalative season stats)
        public int Height { get; set; }
        public int Weight { get; set; }

        //overall
        public int SeasonAppearances { get; set; }
        public int SeasonStarted { get; set; }
        public int SeasonSubbedOn { get; set; }
        public int SeasonSubbedOff { get; set; }
        public int SeasonMinutesPlayed { get; set; }
        public int SeasonGoals { get; set; }
        public int SeasonAssists { get; set; }
        public int SeasonYellows { get; set; }
        public int SeasonReds { get; set; }
        public double SeasonPassSuccess { get; set; }
        public double SeasonAvgAerialsWon { get; set; }
        public int SeasonNoTimesManMatch { get; set; }

        //defensive
        public double SeasonAvgTackles { get; set; }
        public double SeasonAvgInterceptions { get; set; }
        public double SeasonAvgFouls { get; set; }
        public double SeasonAvgOffsides { get; set; }
        public double SeasonAvgClearances { get; set; }
        public double SeasonAvgDribbles { get; set; }
        public double SeasonAvgBlocks { get; set; }
        public int SeasonOwnGoals { get; set; }

        //offensive
        public double SeasonAvgShots { get; set; }
        public double SeasonAvgKeyPasses { get; set; }
        public double SeasonAvgFouled { get; set; }
        public double SeasonAvgOffside { get; set; }
        public double SeasonAvgDispossessed { get; set; }
        public double SeasonAvgBadControl { get; set; }

        //passing
        public double SeasonAvgPassSuccess { get; set; }
        public double SeasonAvgCrosses { get; set; }
        public double SeasonAvgLongBalls { get; set; }
        public double SeasonAvgThroughBalls { get; set; }

        //overall home
        public int SeasonHomeAppearances { get; set; }
        public int SeasonHomeStarted { get; set; }
        public int SeasonHomeSubbedOn { get; set; }
        public int SeasonHomeSubbedOff { get; set; }
        public int SeasonHomeMinutesPlayed { get; set; }
        public int SeasonHomeGoals { get; set; }
        public int SeasonHomeAssists { get; set; }
        public int SeasonHomeYellows { get; set; }
        public int SeasonHomeReds { get; set; }
        public double SeasonHomePassSuccess { get; set; }
        public double SeasonHomeAvgAerialsWon { get; set; }
        public int SeasonHomeNoTimesManMatch { get; set; }

        //defensive home
        public double SeasonHomeAvgTackles { get; set; }
        public double SeasonHomeAvgInterceptions { get; set; }
        public double SeasonHomeAvgFouls { get; set; }
        public double SeasonHomeAvgOffsides { get; set; }
        public double SeasonHomeAvgClearances { get; set; }
        public double SeasonHomeAvgDribbles { get; set; }
        public double SeasonHomeAvgBlocks { get; set; }
        public int SeasonHomeOwnGoals { get; set; }

        //offensive home
        public double SeasonHomeAvgShots { get; set; }
        public double SeasonHomeAvgKeyPasses { get; set; }
        public double SeasonHomeAvgFouled { get; set; }
        public double SeasonHomeAvgOffside { get; set; }
        public double SeasonHomeAvgDispossessed { get; set; }
        public double SeasonHomeAvgBadControl { get; set; }

        //passing home
        public double SeasonHomeAvgPassSuccess { get; set; }
        public double SeasonHomeAvgCrosses { get; set; }
        public double SeasonHomeAvgLongBalls { get; set; }
        public double SeasonHomeAvgThroughBalls { get; set; }

        //overall away
        public int SeasonAwayAppearances { get; set; }
        public int SeasonAwayStarted { get; set; }
        public int SeasonAwaySubbedOn { get; set; }
        public int SeasonAwaySubbedOff { get; set; }
        public int SeasonAwayMinutesPlayed { get; set; }
        public int SeasonAwayGoals { get; set; }
        public int SeasonAwayAssists { get; set; }
        public int SeasonAwayYellows { get; set; }
        public int SeasonAwayReds { get; set; }
        public double SeasonAwayPassSuccess { get; set; }
        public double SeasonAwayAvgAerialsWon { get; set; }
        public int SeasonAwayNoTimesManMatch { get; set; }

        //defensive away
        public double SeasonAwayAvgTackles { get; set; }
        public double SeasonAwayAvgInterceptions { get; set; }
        public double SeasonAwayAvgFouls { get; set; }
        public double SeasonAwayAvgOffsides { get; set; }
        public double SeasonAwayAvgClearances { get; set; }
        public double SeasonAwayAvgDribbles { get; set; }
        public double SeasonAwayAvgBlocks { get; set; }
        public int SeasonAwayOwnGoals { get; set; }

        //offensive away
        public double SeasonAwayAvgShots { get; set; }
        public double SeasonAwayAvgKeyPasses { get; set; }
        public double SeasonAwayAvgFouled { get; set; }
        public double SeasonAwayAvgOffside { get; set; }
        public double SeasonAwayAvgDispossessed { get; set; }
        public double SeasonAwayAvgBadControl { get; set; }

        //passing away
        public double SeasonAwayAvgPassSuccess { get; set; }
        public double SeasonAwayAvgCrosses { get; set; }
        public double SeasonAwayAvgLongBalls { get; set; }
        public double SeasonAwayAvgThroughBalls { get; set; }
    }
}
