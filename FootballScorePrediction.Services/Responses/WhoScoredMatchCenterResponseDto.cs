// Root myDeserializedClass = JsonSerializer.Deserialize<Root>(myJsonResponse);
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;



public class Away
{
    [JsonPropertyName("teamId")]
    public int TeamId { get; set; }

    [JsonPropertyName("formations")]
    public List<Formation> Formations { get; set; }

    [JsonPropertyName("stats")]
    public Stats Stats { get; set; }

    [JsonPropertyName("incidentEvents")]
    public List<IncidentEvent> IncidentEvents { get; set; }

    [JsonPropertyName("shotZones")]
    public ShotZones ShotZones { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; }

    [JsonPropertyName("countryName")]
    public string CountryName { get; set; }

    [JsonPropertyName("players")]
    public List<Player> Players { get; set; }

    [JsonPropertyName("managerName")]
    public string ManagerName { get; set; }

    [JsonPropertyName("scores")]
    public Scores Scores { get; set; }

    [JsonPropertyName("field")]
    public string Field { get; set; }

    [JsonPropertyName("averageAge")]
    public double AverageAge { get; set; }
}

public class CardType
{
    [JsonPropertyName("value")]
    public int Value { get; set; }

    [JsonPropertyName("displayName")]
    public string DisplayName { get; set; }
}


public class Errors
{
    [JsonPropertyName("64")]
    public double _64 { get; set; }
}

public class Event
{
    [JsonPropertyName("id")]
    public double Id { get; set; }

    [JsonPropertyName("eventId")]
    public int EventId { get; set; }

    [JsonPropertyName("minute")]
    public int Minute { get; set; }

    [JsonPropertyName("second")]
    public int Second { get; set; }

    [JsonPropertyName("teamId")]
    public int TeamId { get; set; }

    [JsonPropertyName("x")]
    public double X { get; set; }

    [JsonPropertyName("y")]
    public double Y { get; set; }

    [JsonPropertyName("expandedMinute")]
    public int ExpandedMinute { get; set; }

    [JsonPropertyName("period")]
    public Period Period { get; set; }

    [JsonPropertyName("type")]
    public Type Type { get; set; }

    [JsonPropertyName("outcomeType")]
    public OutcomeType OutcomeType { get; set; }

    [JsonPropertyName("qualifiers")]
    public List<Qualifier> Qualifiers { get; set; }

    [JsonPropertyName("satisfiedEventsTypes")]
    public List<int> SatisfiedEventsTypes { get; set; }

    [JsonPropertyName("isTouch")]
    public bool IsTouch { get; set; }

    [JsonPropertyName("playerId")]
    public int? PlayerId { get; set; }

    [JsonPropertyName("endX")]
    public double? EndX { get; set; }

    [JsonPropertyName("endY")]
    public double? EndY { get; set; }
}

public class ExpandedMinutes
{
    [JsonPropertyName("1")]
    public Dictionary<int, double> _1 { get; set; }

    [JsonPropertyName("2")]
    public Dictionary<int, double> _2 { get; set; }
}

public class Formation
{
    [JsonPropertyName("formationId")]
    public int FormationId { get; set; }

    [JsonPropertyName("formationName")]
    public string FormationName { get; set; }

    [JsonPropertyName("captainPlayerId")]
    public int CaptainPlayerId { get; set; }

    [JsonPropertyName("period")]
    public int Period { get; set; }

    [JsonPropertyName("startMinuteExpanded")]
    public int StartMinuteExpanded { get; set; }

    [JsonPropertyName("endMinuteExpanded")]
    public int EndMinuteExpanded { get; set; }

    [JsonPropertyName("jerseyNumbers")]
    public List<int> JerseyNumbers { get; set; }

    [JsonPropertyName("formationSlots")]
    public List<int> FormationSlots { get; set; }

    [JsonPropertyName("playerIds")]
    public List<int> PlayerIds { get; set; }

    [JsonPropertyName("formationPositions")]
    public List<FormationPosition> FormationPositions { get; set; }

    [JsonPropertyName("subOnPlayerId")]
    public int? SubOnPlayerId { get; set; }

    [JsonPropertyName("subOffPlayerId")]
    public int? SubOffPlayerId { get; set; }
}

public class FormationIdNameMappings
{
    [JsonPropertyName("2")]
    public string _2 { get; set; }

    [JsonPropertyName("3")]
    public string _3 { get; set; }

    [JsonPropertyName("4")]
    public string _4 { get; set; }

    [JsonPropertyName("5")]
    public string _5 { get; set; }

    [JsonPropertyName("6")]
    public string _6 { get; set; }

    [JsonPropertyName("7")]
    public string _7 { get; set; }

    [JsonPropertyName("8")]
    public string _8 { get; set; }

    [JsonPropertyName("9")]
    public string _9 { get; set; }

    [JsonPropertyName("10")]
    public string _10 { get; set; }

    [JsonPropertyName("11")]
    public string _11 { get; set; }

    [JsonPropertyName("12")]
    public string _12 { get; set; }

    [JsonPropertyName("13")]
    public string _13 { get; set; }

    [JsonPropertyName("14")]
    public string _14 { get; set; }

    [JsonPropertyName("15")]
    public string _15 { get; set; }

    [JsonPropertyName("16")]
    public string _16 { get; set; }

    [JsonPropertyName("17")]
    public string _17 { get; set; }

    [JsonPropertyName("18")]
    public string _18 { get; set; }

    [JsonPropertyName("19")]
    public string _19 { get; set; }

    [JsonPropertyName("20")]
    public string _20 { get; set; }

    [JsonPropertyName("21")]
    public string _21 { get; set; }

    [JsonPropertyName("22")]
    public string _22 { get; set; }

    [JsonPropertyName("23")]
    public string _23 { get; set; }

    [JsonPropertyName("24")]
    public string _24 { get; set; }

    [JsonPropertyName("25")]
    public string _25 { get; set; }
}

public class FormationPosition
{
    [JsonPropertyName("vertical")]
    public double Vertical { get; set; }

    [JsonPropertyName("horizontal")]
    public double Horizontal { get; set; }
}



public class Home
{
    [JsonPropertyName("teamId")]
    public int TeamId { get; set; }

    [JsonPropertyName("formations")]
    public List<Formation> Formations { get; set; }

    [JsonPropertyName("stats")]
    public Stats Stats { get; set; }

    [JsonPropertyName("incidentEvents")]
    public List<IncidentEvent> IncidentEvents { get; set; }

    [JsonPropertyName("shotZones")]
    public ShotZones ShotZones { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; }

    [JsonPropertyName("countryName")]
    public string CountryName { get; set; }

    [JsonPropertyName("players")]
    public List<Player> Players { get; set; }

    [JsonPropertyName("managerName")]
    public string ManagerName { get; set; }

    [JsonPropertyName("scores")]
    public Scores Scores { get; set; }

    [JsonPropertyName("field")]
    public string Field { get; set; }

    [JsonPropertyName("averageAge")]
    public double AverageAge { get; set; }
}

public class IncidentEvent
{
    [JsonPropertyName("id")]
    public double Id { get; set; }

    [JsonPropertyName("eventId")]
    public int EventId { get; set; }

    [JsonPropertyName("minute")]
    public int Minute { get; set; }

    [JsonPropertyName("second")]
    public int Second { get; set; }

    [JsonPropertyName("teamId")]
    public int TeamId { get; set; }

    [JsonPropertyName("playerId")]
    public int PlayerId { get; set; }

    [JsonPropertyName("x")]
    public double X { get; set; }

    [JsonPropertyName("y")]
    public double Y { get; set; }

    [JsonPropertyName("expandedMinute")]
    public int ExpandedMinute { get; set; }

    [JsonPropertyName("period")]
    public Period Period { get; set; }

    [JsonPropertyName("type")]
    public Type Type { get; set; }

    [JsonPropertyName("outcomeType")]
    public OutcomeType OutcomeType { get; set; }

    [JsonPropertyName("qualifiers")]
    public List<Qualifier> Qualifiers { get; set; }

    [JsonPropertyName("satisfiedEventsTypes")]
    public List<int> SatisfiedEventsTypes { get; set; }

    [JsonPropertyName("isTouch")]
    public bool IsTouch { get; set; }

    [JsonPropertyName("cardType")]
    public CardType CardType { get; set; }

    [JsonPropertyName("relatedEventId")]
    public int? RelatedEventId { get; set; }

    [JsonPropertyName("relatedPlayerId")]
    public int? RelatedPlayerId { get; set; }

    [JsonPropertyName("endX")]
    public double EndX { get; set; }

    [JsonPropertyName("endY")]
    public double EndY { get; set; }

    [JsonPropertyName("goalMouthZ")]
    public double? GoalMouthZ { get; set; }

    [JsonPropertyName("goalMouthY")]
    public double? GoalMouthY { get; set; }

    [JsonPropertyName("isGoal")]
    public bool? IsGoal { get; set; }

    [JsonPropertyName("isShot")]
    public bool? IsShot { get; set; }
}



public class MatchCentreData
{
    [JsonPropertyName("playerIdNameDictionary")]
    public Dictionary<int, string> PlayerIdNameDictionary { get; set; }

    [JsonPropertyName("periodMinuteLimits")]
    public PeriodMinuteLimits PeriodMinuteLimits { get; set; }

    [JsonPropertyName("timeStamp")]
    public string TimeStamp { get; set; }

    [JsonPropertyName("attendance")]
    public int Attendance { get; set; }

    [JsonPropertyName("venueName")]
    public string VenueName { get; set; }

    [JsonPropertyName("referee")]
    public Referee Referee { get; set; }

    [JsonPropertyName("weatherCode")]
    public string WeatherCode { get; set; }

    [JsonPropertyName("elapsed")]
    public string Elapsed { get; set; }

    [JsonPropertyName("startTime")]
    public DateTime StartTime { get; set; }

    [JsonPropertyName("startDate")]
    public DateTime StartDate { get; set; }

    [JsonPropertyName("score")]
    public string Score { get; set; }

    [JsonPropertyName("htScore")]
    public string HtScore { get; set; }

    [JsonPropertyName("ftScore")]
    public string FtScore { get; set; }

    [JsonPropertyName("etScore")]
    public string EtScore { get; set; }

    [JsonPropertyName("pkScore")]
    public string PkScore { get; set; }

    [JsonPropertyName("statusCode")]
    public int StatusCode { get; set; }

    [JsonPropertyName("periodCode")]
    public int PeriodCode { get; set; }

    [JsonPropertyName("home")]
    public Home Home { get; set; }

    [JsonPropertyName("away")]
    public Away Away { get; set; }

    [JsonPropertyName("maxMinute")]
    public int MaxMinute { get; set; }

    [JsonPropertyName("minuteExpanded")]
    public int MinuteExpanded { get; set; }

    [JsonPropertyName("maxPeriod")]
    public int MaxPeriod { get; set; }

    [JsonPropertyName("expandedMinutes")]
    public ExpandedMinutes ExpandedMinutes { get; set; }

    [JsonPropertyName("expandedMaxMinute")]
    public int ExpandedMaxMinute { get; set; }

    [JsonPropertyName("periodEndMinutes")]
    public PeriodEndMinutes PeriodEndMinutes { get; set; }

    [JsonPropertyName("commonEvents")]
    public List<object> CommonEvents { get; set; }

    [JsonPropertyName("events")]
    public List<Event> Events { get; set; }

    [JsonPropertyName("timeoutInSeconds")]
    public int TimeoutInSeconds { get; set; }
}

public class MatchCentreEventTypeJson
{
    [JsonPropertyName("shotSixYardBox")]
    public int ShotSixYardBox { get; set; }

    [JsonPropertyName("shotPenaltyArea")]
    public int ShotPenaltyArea { get; set; }

    [JsonPropertyName("shotOboxTotal")]
    public int ShotOboxTotal { get; set; }

    [JsonPropertyName("shotOpenPlay")]
    public int ShotOpenPlay { get; set; }

    [JsonPropertyName("shotCounter")]
    public int ShotCounter { get; set; }

    [JsonPropertyName("shotSetPiece")]
    public int ShotSetPiece { get; set; }

    [JsonPropertyName("shotDirectCorner")]
    public int ShotDirectCorner { get; set; }

    [JsonPropertyName("shotOffTarget")]
    public int ShotOffTarget { get; set; }

    [JsonPropertyName("shotOnPost")]
    public int ShotOnPost { get; set; }

    [JsonPropertyName("shotOnTarget")]
    public int ShotOnTarget { get; set; }

    [JsonPropertyName("shotsTotal")]
    public int ShotsTotal { get; set; }

    [JsonPropertyName("shotBlocked")]
    public int ShotBlocked { get; set; }

    [JsonPropertyName("shotRightFoot")]
    public int ShotRightFoot { get; set; }

    [JsonPropertyName("shotLeftFoot")]
    public int ShotLeftFoot { get; set; }

    [JsonPropertyName("shotHead")]
    public int ShotHead { get; set; }

    [JsonPropertyName("shotObp")]
    public int ShotObp { get; set; }

    [JsonPropertyName("goalSixYardBox")]
    public int GoalSixYardBox { get; set; }

    [JsonPropertyName("goalPenaltyArea")]
    public int GoalPenaltyArea { get; set; }

    [JsonPropertyName("goalObox")]
    public int GoalObox { get; set; }

    [JsonPropertyName("goalOpenPlay")]
    public int GoalOpenPlay { get; set; }

    [JsonPropertyName("goalCounter")]
    public int GoalCounter { get; set; }

    [JsonPropertyName("goalSetPiece")]
    public int GoalSetPiece { get; set; }

    [JsonPropertyName("penaltyScored")]
    public int PenaltyScored { get; set; }

    [JsonPropertyName("goalOwn")]
    public int GoalOwn { get; set; }

    [JsonPropertyName("goalNormal")]
    public int GoalNormal { get; set; }

    [JsonPropertyName("goalRightFoot")]
    public int GoalRightFoot { get; set; }

    [JsonPropertyName("goalLeftFoot")]
    public int GoalLeftFoot { get; set; }

    [JsonPropertyName("goalHead")]
    public int GoalHead { get; set; }

    [JsonPropertyName("goalObp")]
    public int GoalObp { get; set; }

    [JsonPropertyName("shortPassInaccurate")]
    public int ShortPassInaccurate { get; set; }

    [JsonPropertyName("shortPassAccurate")]
    public int ShortPassAccurate { get; set; }

    [JsonPropertyName("passCorner")]
    public int PassCorner { get; set; }

    [JsonPropertyName("passCornerAccurate")]
    public int PassCornerAccurate { get; set; }

    [JsonPropertyName("passCornerInaccurate")]
    public int PassCornerInaccurate { get; set; }

    [JsonPropertyName("passFreekick")]
    public int PassFreekick { get; set; }

    [JsonPropertyName("passBack")]
    public int PassBack { get; set; }

    [JsonPropertyName("passForward")]
    public int PassForward { get; set; }

    [JsonPropertyName("passLeft")]
    public int PassLeft { get; set; }

    [JsonPropertyName("passRight")]
    public int PassRight { get; set; }

    [JsonPropertyName("keyPassLong")]
    public int KeyPassLong { get; set; }

    [JsonPropertyName("keyPassShort")]
    public int KeyPassShort { get; set; }

    [JsonPropertyName("keyPassCross")]
    public int KeyPassCross { get; set; }

    [JsonPropertyName("keyPassCorner")]
    public int KeyPassCorner { get; set; }

    [JsonPropertyName("keyPassThroughball")]
    public int KeyPassThroughball { get; set; }

    [JsonPropertyName("keyPassFreekick")]
    public int KeyPassFreekick { get; set; }

    [JsonPropertyName("keyPassThrowin")]
    public int KeyPassThrowin { get; set; }

    [JsonPropertyName("keyPassOther")]
    public int KeyPassOther { get; set; }

    [JsonPropertyName("assistCross")]
    public int AssistCross { get; set; }

    [JsonPropertyName("assistCorner")]
    public int AssistCorner { get; set; }

    [JsonPropertyName("assistThroughball")]
    public int AssistThroughball { get; set; }

    [JsonPropertyName("assistFreekick")]
    public int AssistFreekick { get; set; }

    [JsonPropertyName("assistThrowin")]
    public int AssistThrowin { get; set; }

    [JsonPropertyName("assistOther")]
    public int AssistOther { get; set; }

    [JsonPropertyName("dribbleLost")]
    public int DribbleLost { get; set; }

    [JsonPropertyName("dribbleWon")]
    public int DribbleWon { get; set; }

    [JsonPropertyName("challengeLost")]
    public int ChallengeLost { get; set; }

    [JsonPropertyName("interceptionWon")]
    public int InterceptionWon { get; set; }

    [JsonPropertyName("clearanceHead")]
    public int ClearanceHead { get; set; }

    [JsonPropertyName("outfielderBlock")]
    public int OutfielderBlock { get; set; }

    [JsonPropertyName("passCrossBlockedDefensive")]
    public int PassCrossBlockedDefensive { get; set; }

    [JsonPropertyName("outfielderBlockedPass")]
    public int OutfielderBlockedPass { get; set; }

    [JsonPropertyName("offsideGiven")]
    public int OffsideGiven { get; set; }

    [JsonPropertyName("offsideProvoked")]
    public int OffsideProvoked { get; set; }

    [JsonPropertyName("foulGiven")]
    public int FoulGiven { get; set; }

    [JsonPropertyName("foulCommitted")]
    public int FoulCommitted { get; set; }

    [JsonPropertyName("yellowCard")]
    public int YellowCard { get; set; }

    [JsonPropertyName("voidYellowCard")]
    public int VoidYellowCard { get; set; }

    [JsonPropertyName("secondYellow")]
    public int SecondYellow { get; set; }

    [JsonPropertyName("redCard")]
    public int RedCard { get; set; }

    [JsonPropertyName("turnover")]
    public int Turnover { get; set; }

    [JsonPropertyName("dispossessed")]
    public int Dispossessed { get; set; }

    [JsonPropertyName("saveLowLeft")]
    public int SaveLowLeft { get; set; }

    [JsonPropertyName("saveHighLeft")]
    public int SaveHighLeft { get; set; }

    [JsonPropertyName("saveLowCentre")]
    public int SaveLowCentre { get; set; }

    [JsonPropertyName("saveHighCentre")]
    public int SaveHighCentre { get; set; }

    [JsonPropertyName("saveLowRight")]
    public int SaveLowRight { get; set; }

    [JsonPropertyName("saveHighRight")]
    public int SaveHighRight { get; set; }

    [JsonPropertyName("saveHands")]
    public int SaveHands { get; set; }

    [JsonPropertyName("saveFeet")]
    public int SaveFeet { get; set; }

    [JsonPropertyName("saveObp")]
    public int SaveObp { get; set; }

    [JsonPropertyName("saveSixYardBox")]
    public int SaveSixYardBox { get; set; }

    [JsonPropertyName("savePenaltyArea")]
    public int SavePenaltyArea { get; set; }

    [JsonPropertyName("saveObox")]
    public int SaveObox { get; set; }

    [JsonPropertyName("keeperDivingSave")]
    public int KeeperDivingSave { get; set; }

    [JsonPropertyName("standingSave")]
    public int StandingSave { get; set; }

    [JsonPropertyName("closeMissHigh")]
    public int CloseMissHigh { get; set; }

    [JsonPropertyName("closeMissHighLeft")]
    public int CloseMissHighLeft { get; set; }

    [JsonPropertyName("closeMissHighRight")]
    public int CloseMissHighRight { get; set; }

    [JsonPropertyName("closeMissLeft")]
    public int CloseMissLeft { get; set; }

    [JsonPropertyName("closeMissRight")]
    public int CloseMissRight { get; set; }

    [JsonPropertyName("shotOffTargetInsideBox")]
    public int ShotOffTargetInsideBox { get; set; }

    [JsonPropertyName("touches")]
    public int Touches { get; set; }

    [JsonPropertyName("assist")]
    public int Assist { get; set; }

    [JsonPropertyName("ballRecovery")]
    public int BallRecovery { get; set; }

    [JsonPropertyName("clearanceEffective")]
    public int ClearanceEffective { get; set; }

    [JsonPropertyName("clearanceTotal")]
    public int ClearanceTotal { get; set; }

    [JsonPropertyName("clearanceOffTheLine")]
    public int ClearanceOffTheLine { get; set; }

    [JsonPropertyName("dribbleLastman")]
    public int DribbleLastman { get; set; }

    [JsonPropertyName("errorLeadsToGoal")]
    public int ErrorLeadsToGoal { get; set; }

    [JsonPropertyName("errorLeadsToShot")]
    public int ErrorLeadsToShot { get; set; }

    [JsonPropertyName("intentionalAssist")]
    public int IntentionalAssist { get; set; }

    [JsonPropertyName("interceptionAll")]
    public int InterceptionAll { get; set; }

    [JsonPropertyName("interceptionIntheBox")]
    public int InterceptionIntheBox { get; set; }

    [JsonPropertyName("keeperClaimHighLost")]
    public int KeeperClaimHighLost { get; set; }

    [JsonPropertyName("keeperClaimHighWon")]
    public int KeeperClaimHighWon { get; set; }

    [JsonPropertyName("keeperClaimLost")]
    public int KeeperClaimLost { get; set; }

    [JsonPropertyName("keeperClaimWon")]
    public int KeeperClaimWon { get; set; }

    [JsonPropertyName("keeperOneToOneWon")]
    public int KeeperOneToOneWon { get; set; }

    [JsonPropertyName("parriedDanger")]
    public int ParriedDanger { get; set; }

    [JsonPropertyName("parriedSafe")]
    public int ParriedSafe { get; set; }

    [JsonPropertyName("collected")]
    public int Collected { get; set; }

    [JsonPropertyName("keeperPenaltySaved")]
    public int KeeperPenaltySaved { get; set; }

    [JsonPropertyName("keeperSaveInTheBox")]
    public int KeeperSaveInTheBox { get; set; }

    [JsonPropertyName("keeperSaveTotal")]
    public int KeeperSaveTotal { get; set; }

    [JsonPropertyName("keeperSmother")]
    public int KeeperSmother { get; set; }

    [JsonPropertyName("keeperSweeperLost")]
    public int KeeperSweeperLost { get; set; }

    [JsonPropertyName("keeperMissed")]
    public int KeeperMissed { get; set; }

    [JsonPropertyName("passAccurate")]
    public int PassAccurate { get; set; }

    [JsonPropertyName("passBackZoneInaccurate")]
    public int PassBackZoneInaccurate { get; set; }

    [JsonPropertyName("passForwardZoneAccurate")]
    public int PassForwardZoneAccurate { get; set; }

    [JsonPropertyName("passInaccurate")]
    public int PassInaccurate { get; set; }

    [JsonPropertyName("passAccuracy")]
    public int PassAccuracy { get; set; }

    [JsonPropertyName("cornerAwarded")]
    public int CornerAwarded { get; set; }

    [JsonPropertyName("passKey")]
    public int PassKey { get; set; }

    [JsonPropertyName("passChipped")]
    public int PassChipped { get; set; }

    [JsonPropertyName("passCrossAccurate")]
    public int PassCrossAccurate { get; set; }

    [JsonPropertyName("passCrossInaccurate")]
    public int PassCrossInaccurate { get; set; }

    [JsonPropertyName("passLongBallAccurate")]
    public int PassLongBallAccurate { get; set; }

    [JsonPropertyName("passLongBallInaccurate")]
    public int PassLongBallInaccurate { get; set; }

    [JsonPropertyName("passThroughBallAccurate")]
    public int PassThroughBallAccurate { get; set; }

    [JsonPropertyName("passThroughBallInaccurate")]
    public int PassThroughBallInaccurate { get; set; }

    [JsonPropertyName("passThroughBallInacurate")]
    public int PassThroughBallInacurate { get; set; }

    [JsonPropertyName("passFreekickAccurate")]
    public int PassFreekickAccurate { get; set; }

    [JsonPropertyName("passFreekickInaccurate")]
    public int PassFreekickInaccurate { get; set; }

    [JsonPropertyName("penaltyConceded")]
    public int PenaltyConceded { get; set; }

    [JsonPropertyName("penaltyMissed")]
    public int PenaltyMissed { get; set; }

    [JsonPropertyName("penaltyWon")]
    public int PenaltyWon { get; set; }

    [JsonPropertyName("passRightFoot")]
    public int PassRightFoot { get; set; }

    [JsonPropertyName("passLeftFoot")]
    public int PassLeftFoot { get; set; }

    [JsonPropertyName("passHead")]
    public int PassHead { get; set; }

    [JsonPropertyName("sixYardBlock")]
    public int SixYardBlock { get; set; }

    [JsonPropertyName("tackleLastMan")]
    public int TackleLastMan { get; set; }

    [JsonPropertyName("tackleLost")]
    public int TackleLost { get; set; }

    [JsonPropertyName("tackleWon")]
    public int TackleWon { get; set; }

    [JsonPropertyName("cleanSheetGK")]
    public int CleanSheetGK { get; set; }

    [JsonPropertyName("cleanSheetDL")]
    public int CleanSheetDL { get; set; }

    [JsonPropertyName("cleanSheetDC")]
    public int CleanSheetDC { get; set; }

    [JsonPropertyName("cleanSheetDR")]
    public int CleanSheetDR { get; set; }

    [JsonPropertyName("cleanSheetDML")]
    public int CleanSheetDML { get; set; }

    [JsonPropertyName("cleanSheetDMC")]
    public int CleanSheetDMC { get; set; }

    [JsonPropertyName("cleanSheetDMR")]
    public int CleanSheetDMR { get; set; }

    [JsonPropertyName("cleanSheetML")]
    public int CleanSheetML { get; set; }

    [JsonPropertyName("cleanSheetMC")]
    public int CleanSheetMC { get; set; }

    [JsonPropertyName("cleanSheetMR")]
    public int CleanSheetMR { get; set; }

    [JsonPropertyName("cleanSheetAML")]
    public int CleanSheetAML { get; set; }

    [JsonPropertyName("cleanSheetAMC")]
    public int CleanSheetAMC { get; set; }

    [JsonPropertyName("cleanSheetAMR")]
    public int CleanSheetAMR { get; set; }

    [JsonPropertyName("cleanSheetFWL")]
    public int CleanSheetFWL { get; set; }

    [JsonPropertyName("cleanSheetFW")]
    public int CleanSheetFW { get; set; }

    [JsonPropertyName("cleanSheetFWR")]
    public int CleanSheetFWR { get; set; }

    [JsonPropertyName("cleanSheetSub")]
    public int CleanSheetSub { get; set; }

    [JsonPropertyName("goalConcededByTeamGK")]
    public int GoalConcededByTeamGK { get; set; }

    [JsonPropertyName("goalConcededByTeamDL")]
    public int GoalConcededByTeamDL { get; set; }

    [JsonPropertyName("goalConcededByTeamDC")]
    public int GoalConcededByTeamDC { get; set; }

    [JsonPropertyName("goalConcededByTeamDR")]
    public int GoalConcededByTeamDR { get; set; }

    [JsonPropertyName("goalConcededByTeamDML")]
    public int GoalConcededByTeamDML { get; set; }

    [JsonPropertyName("goalConcededByTeamDMC")]
    public int GoalConcededByTeamDMC { get; set; }

    [JsonPropertyName("goalConcededByTeamDMR")]
    public int GoalConcededByTeamDMR { get; set; }

    [JsonPropertyName("goalConcededByTeamML")]
    public int GoalConcededByTeamML { get; set; }

    [JsonPropertyName("goalConcededByTeamMC")]
    public int GoalConcededByTeamMC { get; set; }

    [JsonPropertyName("goalConcededByTeamMR")]
    public int GoalConcededByTeamMR { get; set; }

    [JsonPropertyName("goalConcededByTeamAML")]
    public int GoalConcededByTeamAML { get; set; }

    [JsonPropertyName("goalConcededByTeamAMC")]
    public int GoalConcededByTeamAMC { get; set; }

    [JsonPropertyName("goalConcededByTeamAMR")]
    public int GoalConcededByTeamAMR { get; set; }

    [JsonPropertyName("goalConcededByTeamFWL")]
    public int GoalConcededByTeamFWL { get; set; }

    [JsonPropertyName("goalConcededByTeamFW")]
    public int GoalConcededByTeamFW { get; set; }

    [JsonPropertyName("goalConcededByTeamFWR")]
    public int GoalConcededByTeamFWR { get; set; }

    [JsonPropertyName("goalConcededByTeamSub")]
    public int GoalConcededByTeamSub { get; set; }

    [JsonPropertyName("goalConcededOutsideBoxGoalkeeper")]
    public int GoalConcededOutsideBoxGoalkeeper { get; set; }

    [JsonPropertyName("goalScoredByTeamGK")]
    public int GoalScoredByTeamGK { get; set; }

    [JsonPropertyName("goalScoredByTeamDL")]
    public int GoalScoredByTeamDL { get; set; }

    [JsonPropertyName("goalScoredByTeamDC")]
    public int GoalScoredByTeamDC { get; set; }

    [JsonPropertyName("goalScoredByTeamDR")]
    public int GoalScoredByTeamDR { get; set; }

    [JsonPropertyName("goalScoredByTeamDML")]
    public int GoalScoredByTeamDML { get; set; }

    [JsonPropertyName("goalScoredByTeamDMC")]
    public int GoalScoredByTeamDMC { get; set; }

    [JsonPropertyName("goalScoredByTeamDMR")]
    public int GoalScoredByTeamDMR { get; set; }

    [JsonPropertyName("goalScoredByTeamML")]
    public int GoalScoredByTeamML { get; set; }

    [JsonPropertyName("goalScoredByTeamMC")]
    public int GoalScoredByTeamMC { get; set; }

    [JsonPropertyName("goalScoredByTeamMR")]
    public int GoalScoredByTeamMR { get; set; }

    [JsonPropertyName("goalScoredByTeamAML")]
    public int GoalScoredByTeamAML { get; set; }

    [JsonPropertyName("goalScoredByTeamAMC")]
    public int GoalScoredByTeamAMC { get; set; }

    [JsonPropertyName("goalScoredByTeamAMR")]
    public int GoalScoredByTeamAMR { get; set; }

    [JsonPropertyName("goalScoredByTeamFWL")]
    public int GoalScoredByTeamFWL { get; set; }

    [JsonPropertyName("goalScoredByTeamFW")]
    public int GoalScoredByTeamFW { get; set; }

    [JsonPropertyName("goalScoredByTeamFWR")]
    public int GoalScoredByTeamFWR { get; set; }

    [JsonPropertyName("goalScoredByTeamSub")]
    public int GoalScoredByTeamSub { get; set; }

    [JsonPropertyName("aerialSuccess")]
    public int AerialSuccess { get; set; }

    [JsonPropertyName("duelAerialWon")]
    public int DuelAerialWon { get; set; }

    [JsonPropertyName("duelAerialLost")]
    public int DuelAerialLost { get; set; }

    [JsonPropertyName("offensiveDuel")]
    public int OffensiveDuel { get; set; }

    [JsonPropertyName("defensiveDuel")]
    public int DefensiveDuel { get; set; }

    [JsonPropertyName("bigChanceMissed")]
    public int BigChanceMissed { get; set; }

    [JsonPropertyName("bigChanceScored")]
    public int BigChanceScored { get; set; }

    [JsonPropertyName("bigChanceCreated")]
    public int BigChanceCreated { get; set; }

    [JsonPropertyName("overrun")]
    public int Overrun { get; set; }

    [JsonPropertyName("successfulFinalThirdPasses")]
    public int SuccessfulFinalThirdPasses { get; set; }

    [JsonPropertyName("punches")]
    public int Punches { get; set; }

    [JsonPropertyName("penaltyShootoutScored")]
    public int PenaltyShootoutScored { get; set; }

    [JsonPropertyName("penaltyShootoutMissedOffTarget")]
    public int PenaltyShootoutMissedOffTarget { get; set; }

    [JsonPropertyName("penaltyShootoutSaved")]
    public int PenaltyShootoutSaved { get; set; }

    [JsonPropertyName("penaltyShootoutSavedGK")]
    public int PenaltyShootoutSavedGK { get; set; }

    [JsonPropertyName("penaltyShootoutConcededGK")]
    public int PenaltyShootoutConcededGK { get; set; }

    [JsonPropertyName("throwIn")]
    public int ThrowIn { get; set; }

    [JsonPropertyName("subOn")]
    public int SubOn { get; set; }

    [JsonPropertyName("subOff")]
    public int SubOff { get; set; }

    [JsonPropertyName("defensiveThird")]
    public int DefensiveThird { get; set; }

    [JsonPropertyName("midThird")]
    public int MidThird { get; set; }

    [JsonPropertyName("finalThird")]
    public int FinalThird { get; set; }

    [JsonPropertyName("pos")]
    public int Pos { get; set; }
}

public class MissHighCentre
{
    [JsonPropertyName("stats")]
    public Stats Stats { get; set; }
}

public class MissHighLeft
{
    [JsonPropertyName("stats")]
    public Stats Stats { get; set; }
}

public class MissHighRight
{
    [JsonPropertyName("stats")]
    public Stats Stats { get; set; }
}

public class MissLeft
{
    [JsonPropertyName("stats")]
    public Stats Stats { get; set; }
}

public class MissRight
{
    [JsonPropertyName("stats")]
    public Stats Stats { get; set; }
}



public class OnTargetHighCentre
{
    [JsonPropertyName("stats")]
    public Stats Stats { get; set; }
}

public class OnTargetHighLeft
{
    [JsonPropertyName("stats")]
    public Stats Stats { get; set; }
}

public class OnTargetHighRight
{
    [JsonPropertyName("stats")]
    public Stats Stats { get; set; }
}

public class OnTargetLowCentre
{
    [JsonPropertyName("stats")]
    public Stats Stats { get; set; }
}

public class OnTargetLowLeft
{
    [JsonPropertyName("stats")]
    public Stats Stats { get; set; }
}

public class OnTargetLowRight
{
    [JsonPropertyName("stats")]
    public Stats Stats { get; set; }
}

public class OutcomeType
{
    [JsonPropertyName("value")]
    public int Value { get; set; }

    [JsonPropertyName("displayName")]
    public string DisplayName { get; set; }
}






public class Period
{
    [JsonPropertyName("value")]
    public int Value { get; set; }

    [JsonPropertyName("displayName")]
    public string DisplayName { get; set; }
}

public class PeriodEndMinutes
{
    [JsonPropertyName("1")]
    public int _1 { get; set; }

    [JsonPropertyName("2")]
    public int _2 { get; set; }
}

public class PeriodMinuteLimits
{
    [JsonPropertyName("1")]
    public int _1 { get; set; }

    [JsonPropertyName("2")]
    public int _2 { get; set; }

    [JsonPropertyName("3")]
    public int _3 { get; set; }

    [JsonPropertyName("4")]
    public int _4 { get; set; }
}

public class Player
{
    [JsonPropertyName("playerId")]
    public int PlayerId { get; set; }

    [JsonPropertyName("shirtNo")]
    public int ShirtNo { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; }

    [JsonPropertyName("position")]
    public string Position { get; set; }

    [JsonPropertyName("height")]
    public int Height { get; set; }

    [JsonPropertyName("weight")]
    public int Weight { get; set; }

    [JsonPropertyName("age")]
    public int Age { get; set; }

    [JsonPropertyName("isFirstEleven")]
    public bool IsFirstEleven { get; set; }

    [JsonPropertyName("isManOfTheMatch")]
    public bool IsManOfTheMatch { get; set; }

    [JsonPropertyName("field")]
    public string Field { get; set; }

    [JsonPropertyName("stats")]
    public Stats Stats { get; set; }

    [JsonPropertyName("subbedInPlayerId")]
    public int? SubbedInPlayerId { get; set; }

    [JsonPropertyName("subbedOutPeriod")]
    public SubbedOutPeriod SubbedOutPeriod { get; set; }

    [JsonPropertyName("subbedOutExpandedMinute")]
    public int? SubbedOutExpandedMinute { get; set; }

    [JsonPropertyName("subbedInPeriod")]
    public SubbedInPeriod SubbedInPeriod { get; set; }

    [JsonPropertyName("subbedInExpandedMinute")]
    public int? SubbedInExpandedMinute { get; set; }

    [JsonPropertyName("subbedOutPlayerId")]
    public int? SubbedOutPlayerId { get; set; }
}

//public class PlayerIdNameDictionary
//{
//    [JsonPropertyName("300447")]
//    public string _300447 { get; set; }

//    [JsonPropertyName("380580")]
//    public string _380580 { get; set; }

//    [JsonPropertyName("276205")]
//    public string _276205 { get; set; }

//    [JsonPropertyName("355609")]
//    public string _355609 { get; set; }

//    [JsonPropertyName("335718")]
//    public string _335718 { get; set; }

//    [JsonPropertyName("409110")]
//    public string _409110 { get; set; }

//    [JsonPropertyName("69638")]
//    public string _69638 { get; set; }

//    [JsonPropertyName("83459")]
//    public string _83459 { get; set; }

//    [JsonPropertyName("123232")]
//    public string _123232 { get; set; }

//    [JsonPropertyName("351252")]
//    public string _351252 { get; set; }

//    [JsonPropertyName("361787")]
//    public string _361787 { get; set; }

//    [JsonPropertyName("362192")]
//    public string _362192 { get; set; }

//    [JsonPropertyName("396114")]
//    public string _396114 { get; set; }

//    [JsonPropertyName("317896")]
//    public string _317896 { get; set; }

//    [JsonPropertyName("409078")]
//    public string _409078 { get; set; }

//    [JsonPropertyName("270446")]
//    public string _270446 { get; set; }

//    [JsonPropertyName("44148")]
//    public string _44148 { get; set; }

//    [JsonPropertyName("302313")]
//    public string _302313 { get; set; }

//    [JsonPropertyName("400646")]
//    public string _400646 { get; set; }

//    [JsonPropertyName("429922")]
//    public string _429922 { get; set; }

//    [JsonPropertyName("78498")]
//    public string _78498 { get; set; }

//    [JsonPropertyName("28550")]
//    public string _28550 { get; set; }

//    [JsonPropertyName("93894")]
//    public string _93894 { get; set; }

//    [JsonPropertyName("130331")]
//    public string _130331 { get; set; }

//    [JsonPropertyName("322747")]
//    public string _322747 { get; set; }

//    [JsonPropertyName("326413")]
//    public string _326413 { get; set; }

//    [JsonPropertyName("130903")]
//    public string _130903 { get; set; }

//    [JsonPropertyName("104010")]
//    public string _104010 { get; set; }

//    [JsonPropertyName("106968")]
//    public string _106968 { get; set; }

//    [JsonPropertyName("115868")]
//    public string _115868 { get; set; }

//    [JsonPropertyName("321390")]
//    public string _321390 { get; set; }

//    [JsonPropertyName("25931")]
//    public string _25931 { get; set; }

//    [JsonPropertyName("113880")]
//    public string _113880 { get; set; }

//    [JsonPropertyName("84008")]
//    public string _84008 { get; set; }

//    [JsonPropertyName("302692")]
//    public string _302692 { get; set; }

//    [JsonPropertyName("92547")]
//    public string _92547 { get; set; }

//    [JsonPropertyName("255777")]
//    public string _255777 { get; set; }

//    [JsonPropertyName("343346")]
//    public string _343346 { get; set; }

//    [JsonPropertyName("353292")]
//    public string _353292 { get; set; }

//    [JsonPropertyName("361330")]
//    public string _361330 { get; set; }
//}



public class PostCentre
{
    [JsonPropertyName("stats")]
    public Stats Stats { get; set; }
}

public class PostLeft
{
    [JsonPropertyName("stats")]
    public Stats Stats { get; set; }
}

public class PostRight
{
    [JsonPropertyName("stats")]
    public Stats Stats { get; set; }
}

public class Qualifier
{
    [JsonPropertyName("type")]
    public Type Type { get; set; }

    [JsonPropertyName("value")]
    public string Value { get; set; }
}



public class Referee
{
    [JsonPropertyName("officialId")]
    public int OfficialId { get; set; }

    [JsonPropertyName("firstName")]
    public string FirstName { get; set; }

    [JsonPropertyName("lastName")]
    public string LastName { get; set; }

    [JsonPropertyName("hasParticipatedMatches")]
    public bool HasParticipatedMatches { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; }
}

public class WhoScoredMatchCenterResponseDto
{
    [JsonPropertyName("matchId")]
    public int MatchId { get; set; }

    [JsonPropertyName("matchCentreData")]
    public MatchCentreData MatchCentreData { get; set; }

    [JsonPropertyName("matchCentreEventTypeJson")]
    public MatchCentreEventTypeJson MatchCentreEventTypeJson { get; set; }

    [JsonPropertyName("formationIdNameMappings")]
    public FormationIdNameMappings FormationIdNameMappings { get; set; }
}

 

public class Scores
{
    [JsonPropertyName("halftime")]
    public int Halftime { get; set; }

    [JsonPropertyName("fulltime")]
    public int Fulltime { get; set; }

    [JsonPropertyName("running")]
    public int Running { get; set; }
}






 

public class ShotZones
{
    [JsonPropertyName("missHighLeft")]
    public MissHighLeft MissHighLeft { get; set; }

    [JsonPropertyName("missHighCentre")]
    public MissHighCentre MissHighCentre { get; set; }

    [JsonPropertyName("missHighRight")]
    public MissHighRight MissHighRight { get; set; }

    [JsonPropertyName("missLeft")]
    public MissLeft MissLeft { get; set; }

    [JsonPropertyName("missRight")]
    public MissRight MissRight { get; set; }

    [JsonPropertyName("postLeft")]
    public PostLeft PostLeft { get; set; }

    [JsonPropertyName("postCentre")]
    public PostCentre PostCentre { get; set; }

    [JsonPropertyName("postRight")]
    public PostRight PostRight { get; set; }

    [JsonPropertyName("onTargetHighLeft")]
    public OnTargetHighLeft OnTargetHighLeft { get; set; }

    [JsonPropertyName("onTargetHighCentre")]
    public OnTargetHighCentre OnTargetHighCentre { get; set; }

    [JsonPropertyName("onTargetHighRight")]
    public OnTargetHighRight OnTargetHighRight { get; set; }

    [JsonPropertyName("onTargetLowLeft")]
    public OnTargetLowLeft OnTargetLowLeft { get; set; }

    [JsonPropertyName("onTargetLowCentre")]
    public OnTargetLowCentre OnTargetLowCentre { get; set; }

    [JsonPropertyName("onTargetLowRight")]
    public OnTargetLowRight OnTargetLowRight { get; set; }
}

public class Stats
{
    [JsonPropertyName("minutesWithStats")]
    public List<int> MinutesWithStats { get; set; }

    [JsonPropertyName("ratings")]
    public Dictionary<int, double> Ratings { get; set; }

    [JsonPropertyName("shotsTotal")]
    public Dictionary<int, double> ShotsTotal { get; set; }

    [JsonPropertyName("shotsOffTarget")]
    public Dictionary<int, double> ShotsOffTarget { get; set; }

    [JsonPropertyName("shotsBlocked")]
    public Dictionary<int, double> ShotsBlocked { get; set; }

    [JsonPropertyName("clearances")]
    public Dictionary<int, double> Clearances { get; set; }

    [JsonPropertyName("interceptions")]
    public Dictionary<int, double> Interceptions { get; set; }

    [JsonPropertyName("possession")]
    public Dictionary<int, double> Possession { get; set; }

    [JsonPropertyName("touches")]
    public Dictionary<int, double> Touches { get; set; }

    [JsonPropertyName("passesTotal")]
    public Dictionary<int, double> PassesTotal { get; set; }

    [JsonPropertyName("passesAccurate")]
    public Dictionary<int, double> PassesAccurate { get; set; }

    [JsonPropertyName("passesKey")]
    public Dictionary<int, double> PassesKey { get; set; }

    [JsonPropertyName("passSuccess")]
    public Dictionary<int, double> PassSuccess { get; set; }

    [JsonPropertyName("aerialsTotal")]
    public Dictionary<int, double> AerialsTotal { get; set; }

    [JsonPropertyName("aerialsWon")]
    public Dictionary<int, double> AerialsWon { get; set; }

    [JsonPropertyName("aerialSuccess")]
    public Dictionary<int, double> AerialSuccess { get; set; }

    [JsonPropertyName("offensiveAerials")]
    public Dictionary<int, double> OffensiveAerials { get; set; }

    [JsonPropertyName("defensiveAerials")]
    public Dictionary<int, double> DefensiveAerials { get; set; }

    [JsonPropertyName("cornersTotal")]
    public Dictionary<int, double> CornersTotal { get; set; }

    [JsonPropertyName("cornersAccurate")]
    public Dictionary<int, double> CornersAccurate { get; set; }

    [JsonPropertyName("throwInsTotal")]
    public Dictionary<int, double> ThrowInsTotal { get; set; }

    [JsonPropertyName("throwInsAccurate")]
    public Dictionary<int, double> ThrowInsAccurate { get; set; }

    [JsonPropertyName("throwInAccuracy")]
    public Dictionary<int, double> ThrowInAccuracy { get; set; }

    [JsonPropertyName("foulsCommited")]
    public Dictionary<int, double> FoulsCommited { get; set; }

    [JsonPropertyName("tacklesTotal")]
    public Dictionary<int, double> TacklesTotal { get; set; }

    [JsonPropertyName("tackleSuccessful")]
    public Dictionary<int, double> TackleSuccessful { get; set; }

    [JsonPropertyName("tackleUnsuccesful")]
    public Dictionary<int, double> TackleUnsuccesful { get; set; }

    [JsonPropertyName("tackleSuccess")]
    public Dictionary<int, double> TackleSuccess { get; set; }

    [JsonPropertyName("dribbledPast")]
    public Dictionary<int, double> DribbledPast { get; set; }

    [JsonPropertyName("dribblesWon")]
    public Dictionary<int, double> DribblesWon { get; set; }

    [JsonPropertyName("dribblesAttempted")]
    public Dictionary<int, double> DribblesAttempted { get; set; }

    [JsonPropertyName("dribblesLost")]
    public Dictionary<int, double> DribblesLost { get; set; }

    [JsonPropertyName("dribbleSuccess")]
    public Dictionary<int, double> DribbleSuccess { get; set; }

    [JsonPropertyName("dispossessed")]
    public Dictionary<int, double> Dispossessed { get; set; }

    [JsonPropertyName("errors")]
    public Dictionary<int, double> Errors { get; set; }

    [JsonPropertyName("shotsOnTarget")]
    public Dictionary<int, double> ShotsOnTarget { get; set; }

    [JsonPropertyName("offsidesCaught")]
    public Dictionary<int, double> OffsidesCaught { get; set; }

}

public class SubbedInPeriod
{
    [JsonPropertyName("value")]
    public int Value { get; set; }

    [JsonPropertyName("displayName")]
    public string DisplayName { get; set; }
}

public class SubbedOutPeriod
{
    [JsonPropertyName("value")]
    public int Value { get; set; }

    [JsonPropertyName("displayName")]
    public string DisplayName { get; set; }
}


public class Type
{
    [JsonPropertyName("value")]
    public int Value { get; set; }

    [JsonPropertyName("displayName")]
    public string DisplayName { get; set; }
}


