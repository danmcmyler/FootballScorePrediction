using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace FootballScorePrediction.Services.Responses
{
    // Root myDeserializedClass = JsonSerializer.Deserialize<Root>(myJsonResponse);
    //public class CardType
    //{
    //    [JsonPropertyName("value")]
    //    public int Value { get; set; }

    //    [JsonPropertyName("displayName")]
    //    public string DisplayName { get; set; }
    //}

    //public class Incident
    //{
    //    [JsonPropertyName("id")]
    //    public double Id { get; set; }

    //    [JsonPropertyName("eventId")]
    //    public int EventId { get; set; }

    //    [JsonPropertyName("minute")]
    //    public int Minute { get; set; }

    //    [JsonPropertyName("second")]
    //    public int Second { get; set; }

    //    [JsonPropertyName("teamId")]
    //    public int TeamId { get; set; }

    //    [JsonPropertyName("playerId")]
    //    public int PlayerId { get; set; }

    //    [JsonPropertyName("relatedEventId")]
    //    public int? RelatedEventId { get; set; }

    //    [JsonPropertyName("relatedPlayerId")]
    //    public int? RelatedPlayerId { get; set; }

    //    [JsonPropertyName("x")]
    //    public double X { get; set; }

    //    [JsonPropertyName("y")]
    //    public double Y { get; set; }

    //    [JsonPropertyName("expandedMinute")]
    //    public int ExpandedMinute { get; set; }

    //    [JsonPropertyName("period")]
    //    public Period Period { get; set; }

    //    [JsonPropertyName("type")]
    //    public Type Type { get; set; }

    //    [JsonPropertyName("outcomeType")]
    //    public OutcomeType OutcomeType { get; set; }

    //    [JsonPropertyName("qualifiers")]
    //    public List<Qualifier> Qualifiers { get; set; }

    //    [JsonPropertyName("satisfiedEventsTypes")]
    //    public List<int> SatisfiedEventsTypes { get; set; }

    //    [JsonPropertyName("isTouch")]
    //    public bool IsTouch { get; set; }

    //    [JsonPropertyName("endX")]
    //    public object EndX { get; set; }

    //    [JsonPropertyName("endY")]
    //    public object EndY { get; set; }

    //    [JsonPropertyName("blockedX")]
    //    public object BlockedX { get; set; }

    //    [JsonPropertyName("blockedY")]
    //    public object BlockedY { get; set; }

    //    [JsonPropertyName("goalMouthZ")]
    //    public object GoalMouthZ { get; set; }

    //    [JsonPropertyName("goalMouthY")]
    //    public object GoalMouthY { get; set; }

    //    [JsonPropertyName("isOwnGoal")]
    //    public object IsOwnGoal { get; set; }

    //    [JsonPropertyName("isGoal")]
    //    public object IsGoal { get; set; }

    //    [JsonPropertyName("isShot")]
    //    public object IsShot { get; set; }

    //    [JsonPropertyName("cardType")]
    //    public CardType CardType { get; set; }
    //}

    //public class OutcomeType
    //{
    //    [JsonPropertyName("value")]
    //    public int Value { get; set; }

    //    [JsonPropertyName("displayName")]
    //    public string DisplayName { get; set; }
    //}

    //public class Period
    //{
    //    [JsonPropertyName("value")]
    //    public int Value { get; set; }

    //    [JsonPropertyName("displayName")]
    //    public string DisplayName { get; set; }
    //}

    //public class PlayerTableStat
    //{
    //    [JsonPropertyName("incidents")]
    //    public List<Incident> Incidents { get; set; }

    //    [JsonPropertyName("playedPositionsShort")]
    //    public string PlayedPositionsShort { get; set; }

    //    [JsonPropertyName("height")]
    //    public int Height { get; set; }

    //    [JsonPropertyName("weight")]
    //    public int Weight { get; set; }

    //    [JsonPropertyName("age")]
    //    public int Age { get; set; }

    //    [JsonPropertyName("isManOfTheMatch")]
    //    public bool IsManOfTheMatch { get; set; }

    //    [JsonPropertyName("isActive")]
    //    public bool IsActive { get; set; }

    //    [JsonPropertyName("playedPositions")]
    //    public object PlayedPositions { get; set; }

    //    [JsonPropertyName("teamRegionId")]
    //    public int TeamRegionId { get; set; }

    //    [JsonPropertyName("teamRegionName")]
    //    public object TeamRegionName { get; set; }

    //    [JsonPropertyName("regionCode")]
    //    public string RegionCode { get; set; }

    //    [JsonPropertyName("tournamentShortName")]
    //    public object TournamentShortName { get; set; }

    //    [JsonPropertyName("apps")]
    //    public int Apps { get; set; }

    //    [JsonPropertyName("subOn")]
    //    public int SubOn { get; set; }

    //    [JsonPropertyName("positionOrder")]
    //    public int PositionOrder { get; set; }

    //    [JsonPropertyName("manOfTheMatch")]
    //    public int ManOfTheMatch { get; set; }

    //    [JsonPropertyName("shotSixYardBox")]
    //    public double ShotSixYardBox { get; set; }

    //    [JsonPropertyName("shotPenaltyArea")]
    //    public double ShotPenaltyArea { get; set; }

    //    [JsonPropertyName("shotOboxTotal")]
    //    public double ShotOboxTotal { get; set; }

    //    [JsonPropertyName("shotOpenPlay")]
    //    public double ShotOpenPlay { get; set; }

    //    [JsonPropertyName("shotCounter")]
    //    public double ShotCounter { get; set; }

    //    [JsonPropertyName("shotSetPiece")]
    //    public double ShotSetPiece { get; set; }

    //    [JsonPropertyName("shotOnTarget")]
    //    public double ShotOnTarget { get; set; }

    //    [JsonPropertyName("shotOffTarget")]
    //    public double ShotOffTarget { get; set; }

    //    [JsonPropertyName("shotOnPost")]
    //    public double ShotOnPost { get; set; }

    //    [JsonPropertyName("shotBlocked")]
    //    public double ShotBlocked { get; set; }

    //    [JsonPropertyName("shotRightFoot")]
    //    public double ShotRightFoot { get; set; }

    //    [JsonPropertyName("shotLeftFoot")]
    //    public double ShotLeftFoot { get; set; }

    //    [JsonPropertyName("shotHead")]
    //    public double ShotHead { get; set; }

    //    [JsonPropertyName("shotObp")]
    //    public double ShotObp { get; set; }

    //    [JsonPropertyName("goalSixYardBox")]
    //    public double GoalSixYardBox { get; set; }

    //    [JsonPropertyName("goalPenaltyArea")]
    //    public double GoalPenaltyArea { get; set; }

    //    [JsonPropertyName("goalObox")]
    //    public double GoalObox { get; set; }

    //    [JsonPropertyName("goalOpenPlay")]
    //    public double GoalOpenPlay { get; set; }

    //    [JsonPropertyName("goalCounter")]
    //    public double GoalCounter { get; set; }

    //    [JsonPropertyName("goalSetPiece")]
    //    public double GoalSetPiece { get; set; }

    //    [JsonPropertyName("penaltyScored")]
    //    public double PenaltyScored { get; set; }

    //    [JsonPropertyName("penaltyMissed")]
    //    public double PenaltyMissed { get; set; }

    //    [JsonPropertyName("goalNormal")]
    //    public double GoalNormal { get; set; }

    //    [JsonPropertyName("passLongBallTotal")]
    //    public double PassLongBallTotal { get; set; }

    //    [JsonPropertyName("accuratePassTotal")]
    //    public double AccuratePassTotal { get; set; }

    //    [JsonPropertyName("passCrossTotal")]
    //    public double PassCrossTotal { get; set; }

    //    [JsonPropertyName("passCornerAccurate")]
    //    public double PassCornerAccurate { get; set; }

    //    [JsonPropertyName("passCornerInaccurate")]
    //    public double PassCornerInaccurate { get; set; }

    //    [JsonPropertyName("passFreekickAccurate")]
    //    public double PassFreekickAccurate { get; set; }

    //    [JsonPropertyName("passFreekickInaccurate")]
    //    public double PassFreekickInaccurate { get; set; }

    //    [JsonPropertyName("passBackAccurate")]
    //    public double PassBackAccurate { get; set; }

    //    [JsonPropertyName("passBackInaccurate")]
    //    public double PassBackInaccurate { get; set; }

    //    [JsonPropertyName("passForwardAccurate")]
    //    public double PassForwardAccurate { get; set; }

    //    [JsonPropertyName("passForwardInaccurate")]
    //    public double PassForwardInaccurate { get; set; }

    //    [JsonPropertyName("passLeftInaccurate")]
    //    public double PassLeftInaccurate { get; set; }

    //    [JsonPropertyName("passLeftAccurate")]
    //    public double PassLeftAccurate { get; set; }

    //    [JsonPropertyName("passRightInaccurate")]
    //    public double PassRightInaccurate { get; set; }

    //    [JsonPropertyName("passRightAccurate")]
    //    public double PassRightAccurate { get; set; }

    //    [JsonPropertyName("passCrossInaccurate")]
    //    public double PassCrossInaccurate { get; set; }

    //    [JsonPropertyName("passThroughBallTotal")]
    //    public double PassThroughBallTotal { get; set; }

    //    [JsonPropertyName("passThroughBallInaccurate")]
    //    public double PassThroughBallInaccurate { get; set; }

    //    [JsonPropertyName("keyPassCross")]
    //    public double KeyPassCross { get; set; }

    //    [JsonPropertyName("keyPassCorner")]
    //    public double KeyPassCorner { get; set; }

    //    [JsonPropertyName("keyPassThroughball")]
    //    public double KeyPassThroughball { get; set; }

    //    [JsonPropertyName("keyPassFreekick")]
    //    public double KeyPassFreekick { get; set; }

    //    [JsonPropertyName("keyPassThrowin")]
    //    public double KeyPassThrowin { get; set; }

    //    [JsonPropertyName("keyPassOther")]
    //    public double KeyPassOther { get; set; }

    //    [JsonPropertyName("keyPassTotal")]
    //    public double KeyPassTotal { get; set; }

    //    [JsonPropertyName("assistCross")]
    //    public double AssistCross { get; set; }

    //    [JsonPropertyName("assistCorner")]
    //    public double AssistCorner { get; set; }

    //    [JsonPropertyName("assistThroughball")]
    //    public double AssistThroughball { get; set; }

    //    [JsonPropertyName("assistFreekick")]
    //    public double AssistFreekick { get; set; }

    //    [JsonPropertyName("assistThrowin")]
    //    public double AssistThrowin { get; set; }

    //    [JsonPropertyName("assistOther")]
    //    public double AssistOther { get; set; }

    //    [JsonPropertyName("dribbleLost")]
    //    public double DribbleLost { get; set; }

    //    [JsonPropertyName("dribbleTotal")]
    //    public double DribbleTotal { get; set; }

    //    [JsonPropertyName("tackleLost")]
    //    public double TackleLost { get; set; }

    //    [JsonPropertyName("tackleWonTotal")]
    //    public double TackleWonTotal { get; set; }

    //    [JsonPropertyName("tackleTotalAttempted")]
    //    public double TackleTotalAttempted { get; set; }

    //    [JsonPropertyName("interceptionWon")]
    //    public double InterceptionWon { get; set; }

    //    [JsonPropertyName("interceptionLost")]
    //    public double InterceptionLost { get; set; }

    //    [JsonPropertyName("penaltyTaken")]
    //    public double PenaltyTaken { get; set; }

    //    [JsonPropertyName("passCrossBlockedDefensive")]
    //    public double PassCrossBlockedDefensive { get; set; }

    //    [JsonPropertyName("outfielderBlockedPass")]
    //    public double OutfielderBlockedPass { get; set; }

    //    [JsonPropertyName("clearanceEffective")]
    //    public double ClearanceEffective { get; set; }

    //    [JsonPropertyName("clearanceHead")]
    //    public double ClearanceHead { get; set; }

    //    [JsonPropertyName("clearanceOther")]
    //    public double ClearanceOther { get; set; }

    //    [JsonPropertyName("secondYellow")]
    //    public double SecondYellow { get; set; }

    //    [JsonPropertyName("saveLowLeft")]
    //    public double SaveLowLeft { get; set; }

    //    [JsonPropertyName("saveHighLeft")]
    //    public double SaveHighLeft { get; set; }

    //    [JsonPropertyName("saveLowCentre")]
    //    public double SaveLowCentre { get; set; }

    //    [JsonPropertyName("saveHighCentre")]
    //    public double SaveHighCentre { get; set; }

    //    [JsonPropertyName("saveLowRight")]
    //    public double SaveLowRight { get; set; }

    //    [JsonPropertyName("saveHighRight")]
    //    public double SaveHighRight { get; set; }

    //    [JsonPropertyName("saveSixYardBox")]
    //    public double SaveSixYardBox { get; set; }

    //    [JsonPropertyName("savePenaltyArea")]
    //    public double SavePenaltyArea { get; set; }

    //    [JsonPropertyName("saveObox")]
    //    public double SaveObox { get; set; }

    //    [JsonPropertyName("saveTotal")]
    //    public double SaveTotal { get; set; }

    //    [JsonPropertyName("divingSave")]
    //    public double DivingSave { get; set; }

    //    [JsonPropertyName("standingSave")]
    //    public double StandingSave { get; set; }

    //    [JsonPropertyName("duelAerialLost")]
    //    public double DuelAerialLost { get; set; }

    //    [JsonPropertyName("duelAerialTotal")]
    //    public double DuelAerialTotal { get; set; }

    //    [JsonPropertyName("touches")]
    //    public double Touches { get; set; }

    //    [JsonPropertyName("conversionSixYardBox")]
    //    public double ConversionSixYardBox { get; set; }

    //    [JsonPropertyName("conversionPenaltyArea")]
    //    public double ConversionPenaltyArea { get; set; }

    //    [JsonPropertyName("conversionOboxTotal")]
    //    public double ConversionOboxTotal { get; set; }

    //    [JsonPropertyName("conversionTotal")]
    //    public double ConversionTotal { get; set; }

    //    [JsonPropertyName("conversionOpenPlay")]
    //    public double ConversionOpenPlay { get; set; }

    //    [JsonPropertyName("conversionCounter")]
    //    public double ConversionCounter { get; set; }

    //    [JsonPropertyName("conversionSetPiece")]
    //    public double ConversionSetPiece { get; set; }

    //    [JsonPropertyName("conversionPenalty")]
    //    public double ConversionPenalty { get; set; }

    //    [JsonPropertyName("conversionRightFoot")]
    //    public double ConversionRightFoot { get; set; }

    //    [JsonPropertyName("conversionLeftFoot")]
    //    public double ConversionLeftFoot { get; set; }

    //    [JsonPropertyName("conversionHeader")]
    //    public double ConversionHeader { get; set; }

    //    [JsonPropertyName("conversionObp")]
    //    public double ConversionObp { get; set; }

    //    [JsonPropertyName("goal")]
    //    public int Goal { get; set; }

    //    [JsonPropertyName("assistTotal")]
    //    public int AssistTotal { get; set; }

    //    [JsonPropertyName("shotsPerGame")]
    //    public double ShotsPerGame { get; set; }

    //    [JsonPropertyName("aerialWonPerGame")]
    //    public double AerialWonPerGame { get; set; }

    //    [JsonPropertyName("tacklePerGame")]
    //    public double TacklePerGame { get; set; }

    //    [JsonPropertyName("interceptionPerGame")]
    //    public double InterceptionPerGame { get; set; }

    //    [JsonPropertyName("foulsPerGame")]
    //    public double FoulsPerGame { get; set; }

    //    [JsonPropertyName("offsideWonPerGame")]
    //    public double OffsideWonPerGame { get; set; }

    //    [JsonPropertyName("clearancePerGame")]
    //    public double ClearancePerGame { get; set; }

    //    [JsonPropertyName("wasDribbledPerGame")]
    //    public double WasDribbledPerGame { get; set; }

    //    [JsonPropertyName("outfielderBlockPerGame")]
    //    public double OutfielderBlockPerGame { get; set; }

    //    [JsonPropertyName("keyPassPerGame")]
    //    public double KeyPassPerGame { get; set; }

    //    [JsonPropertyName("dribbleWonPerGame")]
    //    public double DribbleWonPerGame { get; set; }

    //    [JsonPropertyName("foulGivenPerGame")]
    //    public double FoulGivenPerGame { get; set; }

    //    [JsonPropertyName("offsideGivenPerGame")]
    //    public double OffsideGivenPerGame { get; set; }

    //    [JsonPropertyName("dispossessedPerGame")]
    //    public double DispossessedPerGame { get; set; }

    //    [JsonPropertyName("turnoverPerGame")]
    //    public double TurnoverPerGame { get; set; }

    //    [JsonPropertyName("totalPassesPerGame")]
    //    public double TotalPassesPerGame { get; set; }

    //    [JsonPropertyName("accurateCrossesPerGame")]
    //    public double AccurateCrossesPerGame { get; set; }

    //    [JsonPropertyName("accurateLongPassPerGame")]
    //    public double AccurateLongPassPerGame { get; set; }

    //    [JsonPropertyName("accurateThroughBallPerGame")]
    //    public double AccurateThroughBallPerGame { get; set; }

    //    [JsonPropertyName("passSuccessInMatch")]
    //    public double PassSuccessInMatch { get; set; }

    //    [JsonPropertyName("name")]
    //    public string Name { get; set; }

    //    [JsonPropertyName("firstName")]
    //    public object FirstName { get; set; }

    //    [JsonPropertyName("lastName")]
    //    public object LastName { get; set; }

    //    [JsonPropertyName("knownName")]
    //    public object KnownName { get; set; }

    //    [JsonPropertyName("wSName")]
    //    public string WSName { get; set; }

    //    [JsonPropertyName("playerId")]
    //    public int PlayerId { get; set; }

    //    [JsonPropertyName("accumulation")]
    //    public object Accumulation { get; set; }

    //    [JsonPropertyName("positionText")]
    //    public string PositionText { get; set; }

    //    [JsonPropertyName("teamId")]
    //    public int TeamId { get; set; }

    //    [JsonPropertyName("teamName")]
    //    public object TeamName { get; set; }

    //    [JsonPropertyName("teamShortName")]
    //    public object TeamShortName { get; set; }

    //    [JsonPropertyName("seasonId")]
    //    public int SeasonId { get; set; }

    //    [JsonPropertyName("seasonName")]
    //    public object SeasonName { get; set; }

    //    [JsonPropertyName("isOpta")]
    //    public bool IsOpta { get; set; }

    //    [JsonPropertyName("tournamentId")]
    //    public int TournamentId { get; set; }

    //    [JsonPropertyName("tournamentRegionId")]
    //    public int TournamentRegionId { get; set; }

    //    [JsonPropertyName("tournamentRegionCode")]
    //    public object TournamentRegionCode { get; set; }

    //    [JsonPropertyName("tournamentRegionName")]
    //    public object TournamentRegionName { get; set; }

    //    [JsonPropertyName("tournamentName")]
    //    public object TournamentName { get; set; }

    //    [JsonPropertyName("rating")]
    //    public double? Rating { get; set; }

    //    [JsonPropertyName("minsPlayed")]
    //    public int MinsPlayed { get; set; }

    //    [JsonPropertyName("shotsTotal")]
    //    public double ShotsTotal { get; set; }

    //    [JsonPropertyName("goalTotal")]
    //    public double GoalTotal { get; set; }

    //    [JsonPropertyName("goalRightFoot")]
    //    public double GoalRightFoot { get; set; }

    //    [JsonPropertyName("goalLeftFoot")]
    //    public double GoalLeftFoot { get; set; }

    //    [JsonPropertyName("goalHead")]
    //    public double GoalHead { get; set; }

    //    [JsonPropertyName("goalObp")]
    //    public double GoalObp { get; set; }

    //    [JsonPropertyName("passTotal")]
    //    public double PassTotal { get; set; }

    //    [JsonPropertyName("passLongBallAccurate")]
    //    public double PassLongBallAccurate { get; set; }

    //    [JsonPropertyName("passLongBallInaccurate")]
    //    public double PassLongBallInaccurate { get; set; }

    //    [JsonPropertyName("shortPassAccurate")]
    //    public double ShortPassAccurate { get; set; }

    //    [JsonPropertyName("shortPassInaccurate")]
    //    public double ShortPassInaccurate { get; set; }

    //    [JsonPropertyName("passCrossAccurate")]
    //    public double PassCrossAccurate { get; set; }

    //    [JsonPropertyName("passThroughBallAccurate")]
    //    public double PassThroughBallAccurate { get; set; }

    //    [JsonPropertyName("keyPassLong")]
    //    public double KeyPassLong { get; set; }

    //    [JsonPropertyName("keyPassShort")]
    //    public double KeyPassShort { get; set; }

    //    [JsonPropertyName("keyPassesTotal")]
    //    public double KeyPassesTotal { get; set; }

    //    [JsonPropertyName("assist")]
    //    public double Assist { get; set; }

    //    [JsonPropertyName("dribbleWon")]
    //    public double DribbleWon { get; set; }

    //    [JsonPropertyName("tackleWon")]
    //    public double TackleWon { get; set; }

    //    [JsonPropertyName("interceptionAll")]
    //    public double InterceptionAll { get; set; }

    //    [JsonPropertyName("challengeLost")]
    //    public double ChallengeLost { get; set; }

    //    [JsonPropertyName("offsideProvoked")]
    //    public double OffsideProvoked { get; set; }

    //    [JsonPropertyName("clearanceTotal")]
    //    public double ClearanceTotal { get; set; }

    //    [JsonPropertyName("outfielderBlock")]
    //    public double OutfielderBlock { get; set; }

    //    [JsonPropertyName("goalOwn")]
    //    public double GoalOwn { get; set; }

    //    [JsonPropertyName("offsideGiven")]
    //    public double OffsideGiven { get; set; }

    //    [JsonPropertyName("foulGiven")]
    //    public double FoulGiven { get; set; }

    //    [JsonPropertyName("foulCommitted")]
    //    public double FoulCommitted { get; set; }

    //    [JsonPropertyName("yellowCard")]
    //    public double YellowCard { get; set; }

    //    [JsonPropertyName("redCard")]
    //    public double RedCard { get; set; }

    //    [JsonPropertyName("turnover")]
    //    public double Turnover { get; set; }

    //    [JsonPropertyName("dispossessed")]
    //    public double Dispossessed { get; set; }

    //    [JsonPropertyName("duelAerialWon")]
    //    public double DuelAerialWon { get; set; }

    //    [JsonPropertyName("totalAccuratePasses")]
    //    public double TotalAccuratePasses { get; set; }

    //    [JsonPropertyName("totalPasses")]
    //    public double TotalPasses { get; set; }

    //    [JsonPropertyName("passSuccess")]
    //    public double PassSuccess { get; set; }

    //    [JsonPropertyName("ranking")]
    //    public int Ranking { get; set; }
    //}

    //public class Qualifier
    //{
    //    [JsonPropertyName("type")]
    //    public Type Type { get; set; }

    //    [JsonPropertyName("value")]
    //    public string Value { get; set; }
    //}

    public class WhoScoredPlayerStatsDefensiveDto
    {
        [JsonPropertyName("playerTableStats")]
        public List<PlayerTableStat> PlayerTableStats { get; set; }

        [JsonPropertyName("statColumns")]
        public List<string> StatColumns { get; set; }
    }

    //public class Type
    //{
    //    [JsonPropertyName("value")]
    //    public int Value { get; set; }

    //    [JsonPropertyName("displayName")]
    //    public string DisplayName { get; set; }
    //}


}
