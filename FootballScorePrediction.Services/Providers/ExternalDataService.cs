using AutoMapper;
using FootballScorePrediction.Services.Dtos;
using FootballScorePrediction.Services.Interfaces;
using FootballScorePrediction.Services.Responses;
using HtmlAgilityPack;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PuppeteerSharp;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace FootballScorePrediction.Services.Providers
{
    public class ExternalDataService : IExternalDataService
    {
        private string ModelLastModeHeader = string.Empty;
        private readonly IMapper _mapper;

        public ExternalDataService(IMapper mapper)
        {
            _mapper = mapper;
        }


        public async Task GrabWhoScoredTeamStats(string leagueId)//done
        {
            string[] args = new string[]
                             { "--no-sandbox",
                             "--disable-setuid-sandbox",
                             "--disable-infobars",
                             //"--single-process",
                             "--window-position=0,0",
                             "--ignore-certifcate-errors",
                             "--ignore-certifcate-errors-spki-list",
                             @"--user-agent=""Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/96.0.4664.55 Safari/537.36"""}; //poss randomize this between accounts to avoid detection 

            var browser = await Puppeteer.LaunchAsync(new LaunchOptions
            {
                Headless = false,
                Args = args,
                ExecutablePath = "local-chrome\\chrome.exe",

                // UserDataDir = "whoscored\\user-data",
            });


            var headToHeadTeamStatsUrl = "https://www.whoscored.com/Matches/1549887/TeamStatistics/England-Premier-League-2021-2022-Everton-Chelsea";

            var page = await browser.NewPageAsync();
            await page.SetRequestInterceptionAsync(true);

            page.Response += OnPageResponse;
            page.Request += OnPageRequest;

            await page.GoToAsync(headToHeadTeamStatsUrl, new NavigationOptions { WaitUntil = new WaitUntilNavigation[] { WaitUntilNavigation.Networkidle2 } });

            var content = await page.GetContentAsync();
            HtmlDocument html = new HtmlDocument();
            html.LoadHtml(content);
            var scriptText = html.DocumentNode.SelectSingleNode("//*[@id='layout-wrapper']/div[3]/script[2]/text()");
            var jsonString = scriptText.InnerText.Split("=")[1];
            var cleanedTxt = Regex.Unescape(jsonString.Trim('"').Split(';')[0]);
            WhoScoredMatchCenterResponseDto matchStats = JsonConvert.DeserializeObject<WhoScoredMatchCenterResponseDto>(cleanedTxt);
            //var cleanedTxt = " {\n            homeTeamId:31,\n            awayTeamId:15,\n            homeTeamName: 'Everton',\n            awayTeamName: 'Chelsea',\n            stageId:19793,\n            homeF9StageStats: [{\"RegionId\":252,\"RegionCode\":\"gb-eng\",\"TournamentName\":\"Premier League\",\"TournamentId\":2,\"StageId\":19793,\"Field\":{\"Value\":2,\"DisplayName\":\"Overall\"},\"TeamName\":\"Everton\",\"TeamId\":31,\"GamesPlayed\":38,\"Goals\":43,\"Yellow\":78,\"Red\":6,\"TotalPasses\":12944,\"Possession\":1486.34,\"AccuratePasses\":9493,\"AerialWon\":640,\"AerialLost\":729,\"Rating\":6.59,\"DefensiveRating\":0,\"OffensiveRating\":0,\"ShotsConcededIBox\":522,\"ShotsConcededOBox\":0,\"TotalTackle\":705,\"Interceptions\":365,\"Fouls\":368,\"WasFouled\":388,\"TotalShots\":437,\"ShotsBlocked\":140,\"ShotsOnTarget\":138,\"Dribbles\":337,\"Offsides\":53,\"Corners\":161,\"Throws\":0,\"Dispossesed\":325,\"TotalClearance\":775,\"Turnover\":640,\"Ranking\":1}],\n            awayF9StageStats: [{\"RegionId\":252,\"RegionCode\":\"gb-eng\",\"TournamentName\":\"Premier League\",\"TournamentId\":2,\"StageId\":19793,\"Field\":{\"Value\":2,\"DisplayName\":\"Overall\"},\"TeamName\":\"Chelsea\",\"TeamId\":15,\"GamesPlayed\":38,\"Goals\":76,\"Yellow\":63,\"Red\":1,\"TotalPasses\":23179,\"Possession\":2364.11,\"AccuratePasses\":20200,\"AerialWon\":542,\"AerialLost\":490,\"Rating\":6.92,\"DefensiveRating\":0,\"OffensiveRating\":0,\"ShotsConcededIBox\":341,\"ShotsConcededOBox\":0,\"TotalTackle\":621,\"Interceptions\":347,\"Fouls\":409,\"WasFouled\":392,\"TotalShots\":592,\"ShotsBlocked\":96,\"ShotsOnTarget\":211,\"Dribbles\":364,\"Offsides\":69,\"Corners\":241,\"Throws\":0,\"Dispossesed\":383,\"TotalClearance\":616,\"Turnover\":591,\"Ranking\":1}],\n            homeGoalTypeStat: [[['goal','corner','header',[3]],['goal','corner','leftfoot',[1]],['goal','corner','rightfoot',[2]],['goal','crossedfreekick','header',[1]],['goal','crossedfreekick','leftfoot',[1]],['goal','crossedfreekick','otherbodypart',[1]],['goal','crossedfreekick','rightfoot',[1]],['goal','fastbreak','rightfoot',[3]],['goal','openplay','header',[4]],['goal','openplay','leftfoot',[9]],['goal','openplay','rightfoot',[10]],['goal','owngoal','otherbodypart',[1]],['goal','penalty','leftfoot',[1]],['goal','penalty','rightfoot',[5]],['miss','corner','header',[25]],['miss','corner','leftfoot',[9]],['miss','corner','rightfoot',[16]],['miss','crossedfreekick','header',[14]],['miss','crossedfreekick','leftfoot',[2]],['miss','crossedfreekick','rightfoot',[9]],['miss','directfreekick','leftfoot',[7]],['miss','directfreekick','rightfoot',[11]],['miss','fastbreak','leftfoot',[5]],['miss','fastbreak','rightfoot',[9]],['miss','openplay','header',[32]],['miss','openplay','leftfoot',[71]],['miss','openplay','otherbodypart',[1]],['miss','openplay','rightfoot',[181]],['miss','penalty','rightfoot',[1]],['miss','throwin','rightfoot',[2]]]],\n            awayGoalTypeStat: [[['goal','corner','header',[7]],['goal','corner','rightfoot',[1]],['goal','crossedfreekick','header',[1]],['goal','crossedfreekick','rightfoot',[1]],['goal','directfreekick','leftfoot',[1]],['goal','openplay','header',[4]],['goal','openplay','leftfoot',[24]],['goal','openplay','rightfoot',[28]],['goal','owngoal','otherbodypart',[1]],['goal','penalty','leftfoot',[1]],['goal','penalty','rightfoot',[7]],['miss','corner','header',[42]],['miss','corner','leftfoot',[16]],['miss','corner','otherbodypart',[3]],['miss','corner','rightfoot',[24]],['miss','crossedfreekick','header',[3]],['miss','crossedfreekick','leftfoot',[5]],['miss','crossedfreekick','rightfoot',[13]],['miss','directfreekick','leftfoot',[12]],['miss','directfreekick','rightfoot',[13]],['miss','fastbreak','leftfoot',[12]],['miss','fastbreak','rightfoot',[7]],['miss','openplay','header',[29]],['miss','openplay','leftfoot',[132]],['miss','openplay','otherbodypart',[2]],['miss','openplay','rightfoot',[203]],['miss','penalty','rightfoot',[1]]]],\n            homeTouchChannelsStat:[4638,2864,4363],\n            awayTouchChannelsStat:[5915,4681,7009],\n            homePlayed: [19,19,38],\n            awayPlayed:[19,19,38]\n\n        }\n\n    ";
            WhoScoredHeadToHeadTeamStatsResponseDto headToHeadTeamStatsResponse = JsonConvert.DeserializeObject<WhoScoredHeadToHeadTeamStatsResponseDto>(cleanedTxt);
            var headToHeadTeamStats = _mapper.Map<WhoScoredHeadToHeadTeamStatsDto>(headToHeadTeamStatsResponse);
            headToHeadTeamStats = SetWhoScoredGoalMissTypeStats(headToHeadTeamStatsResponse, headToHeadTeamStats);

        }


            public async Task GrabHistoricWhoScoredStats(string leagueId)
        {
            string[] args = new string[]
                             { "--no-sandbox",
                             "--disable-setuid-sandbox",
                             "--disable-infobars",
                             //"--single-process",
                             "--window-position=0,0",
                             "--ignore-certifcate-errors",
                             "--ignore-certifcate-errors-spki-list",
                             @"--user-agent=""Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/96.0.4664.55 Safari/537.36"""}; //poss randomize this between accounts to avoid detection 

            var browser = await Puppeteer.LaunchAsync(new LaunchOptions
            {
                Headless = false,
                Args = args,
                ExecutablePath = "local-chrome\\chrome.exe",

                // UserDataDir = "whoscored\\user-data",
            });


            var headToHeadPlayerStatsUrl = "https://www.whoscored.com/Matches/1549887/PlayerStatistics/England-Premier-League-2021-2022-Everton-Chelsea";

            var page = await browser.NewPageAsync();
            await page.SetRequestInterceptionAsync(true);

            page.Response += OnPageResponse;
            page.Request += OnPageRequest;

            await page.GoToAsync(headToHeadPlayerStatsUrl, new NavigationOptions { WaitUntil = new WaitUntilNavigation[] { WaitUntilNavigation.Networkidle2 } });

            // var content = await page.GetContentAsync();
            // HtmlDocument html = new HtmlDocument();
            // html.LoadHtml(content);
            // var scriptText = html.DocumentNode.SelectSingleNode("//*[@id='layout-wrapper']/div[3]/script[2]/text()");
            //  var jsonString = scriptText.InnerText.Split("=")[1];
            // var cleanedTxt = Regex.Unescape(jsonString.Trim('"').Split(';')[0]);
            // WhoScoredMatchCenterResponseDto matchStats = JsonConvert.DeserializeObject<WhoScoredMatchCenterResponseDto>(cleanedTxt);
            //var cleanedTxt = " {\n            homeTeamId:31,\n            awayTeamId:15,\n            homeTeamName: 'Everton',\n            awayTeamName: 'Chelsea',\n            stageId:19793,\n            homeF9StageStats: [{\"RegionId\":252,\"RegionCode\":\"gb-eng\",\"TournamentName\":\"Premier League\",\"TournamentId\":2,\"StageId\":19793,\"Field\":{\"Value\":2,\"DisplayName\":\"Overall\"},\"TeamName\":\"Everton\",\"TeamId\":31,\"GamesPlayed\":38,\"Goals\":43,\"Yellow\":78,\"Red\":6,\"TotalPasses\":12944,\"Possession\":1486.34,\"AccuratePasses\":9493,\"AerialWon\":640,\"AerialLost\":729,\"Rating\":6.59,\"DefensiveRating\":0,\"OffensiveRating\":0,\"ShotsConcededIBox\":522,\"ShotsConcededOBox\":0,\"TotalTackle\":705,\"Interceptions\":365,\"Fouls\":368,\"WasFouled\":388,\"TotalShots\":437,\"ShotsBlocked\":140,\"ShotsOnTarget\":138,\"Dribbles\":337,\"Offsides\":53,\"Corners\":161,\"Throws\":0,\"Dispossesed\":325,\"TotalClearance\":775,\"Turnover\":640,\"Ranking\":1}],\n            awayF9StageStats: [{\"RegionId\":252,\"RegionCode\":\"gb-eng\",\"TournamentName\":\"Premier League\",\"TournamentId\":2,\"StageId\":19793,\"Field\":{\"Value\":2,\"DisplayName\":\"Overall\"},\"TeamName\":\"Chelsea\",\"TeamId\":15,\"GamesPlayed\":38,\"Goals\":76,\"Yellow\":63,\"Red\":1,\"TotalPasses\":23179,\"Possession\":2364.11,\"AccuratePasses\":20200,\"AerialWon\":542,\"AerialLost\":490,\"Rating\":6.92,\"DefensiveRating\":0,\"OffensiveRating\":0,\"ShotsConcededIBox\":341,\"ShotsConcededOBox\":0,\"TotalTackle\":621,\"Interceptions\":347,\"Fouls\":409,\"WasFouled\":392,\"TotalShots\":592,\"ShotsBlocked\":96,\"ShotsOnTarget\":211,\"Dribbles\":364,\"Offsides\":69,\"Corners\":241,\"Throws\":0,\"Dispossesed\":383,\"TotalClearance\":616,\"Turnover\":591,\"Ranking\":1}],\n            homeGoalTypeStat: [[['goal','corner','header',[3]],['goal','corner','leftfoot',[1]],['goal','corner','rightfoot',[2]],['goal','crossedfreekick','header',[1]],['goal','crossedfreekick','leftfoot',[1]],['goal','crossedfreekick','otherbodypart',[1]],['goal','crossedfreekick','rightfoot',[1]],['goal','fastbreak','rightfoot',[3]],['goal','openplay','header',[4]],['goal','openplay','leftfoot',[9]],['goal','openplay','rightfoot',[10]],['goal','owngoal','otherbodypart',[1]],['goal','penalty','leftfoot',[1]],['goal','penalty','rightfoot',[5]],['miss','corner','header',[25]],['miss','corner','leftfoot',[9]],['miss','corner','rightfoot',[16]],['miss','crossedfreekick','header',[14]],['miss','crossedfreekick','leftfoot',[2]],['miss','crossedfreekick','rightfoot',[9]],['miss','directfreekick','leftfoot',[7]],['miss','directfreekick','rightfoot',[11]],['miss','fastbreak','leftfoot',[5]],['miss','fastbreak','rightfoot',[9]],['miss','openplay','header',[32]],['miss','openplay','leftfoot',[71]],['miss','openplay','otherbodypart',[1]],['miss','openplay','rightfoot',[181]],['miss','penalty','rightfoot',[1]],['miss','throwin','rightfoot',[2]]]],\n            awayGoalTypeStat: [[['goal','corner','header',[7]],['goal','corner','rightfoot',[1]],['goal','crossedfreekick','header',[1]],['goal','crossedfreekick','rightfoot',[1]],['goal','directfreekick','leftfoot',[1]],['goal','openplay','header',[4]],['goal','openplay','leftfoot',[24]],['goal','openplay','rightfoot',[28]],['goal','owngoal','otherbodypart',[1]],['goal','penalty','leftfoot',[1]],['goal','penalty','rightfoot',[7]],['miss','corner','header',[42]],['miss','corner','leftfoot',[16]],['miss','corner','otherbodypart',[3]],['miss','corner','rightfoot',[24]],['miss','crossedfreekick','header',[3]],['miss','crossedfreekick','leftfoot',[5]],['miss','crossedfreekick','rightfoot',[13]],['miss','directfreekick','leftfoot',[12]],['miss','directfreekick','rightfoot',[13]],['miss','fastbreak','leftfoot',[12]],['miss','fastbreak','rightfoot',[7]],['miss','openplay','header',[29]],['miss','openplay','leftfoot',[132]],['miss','openplay','otherbodypart',[2]],['miss','openplay','rightfoot',[203]],['miss','penalty','rightfoot',[1]]]],\n            homeTouchChannelsStat:[4638,2864,4363],\n            awayTouchChannelsStat:[5915,4681,7009],\n            homePlayed: [19,19,38],\n            awayPlayed:[19,19,38]\n\n        }\n\n    ";
            //WhoScoredHeadToHeadTeamStatsResponseDto headToHeadTeamStatsResponse = JsonConvert.DeserializeObject<WhoScoredHeadToHeadTeamStatsResponseDto>(cleanedTxt);
            //var headToHeadTeamStats = _mapper.Map<WhoScoredHeadToHeadTeamStatsDto>(headToHeadTeamStatsResponse);
            //headToHeadTeamStats = SetWhoScoredGoalMissTypeStats(headToHeadTeamStatsResponse, headToHeadTeamStats);






            //var defensivePlayerStatseUrl = @$"https://www.whoscored.com/StatisticsFeed/1/GetMatchCentrePlayerStatistics?category=defensive&subcategory=all&statsAccumulationType=0&isCurrent=true&playerId=&teamIds=31&matchId={matchStats.MatchId}&stageId=&tournamentOptions=&sortBy=&sortAscending=&age=&ageComparisonType=&appearances=&appearancesComparisonType=&field=&nationality=&positionOptions=&timeOfTheGameEnd=&timeOfTheGameStart=&isMinApp=&page=&includeZeroValues=&numberOfPlayersToPick=";




            //var headers = new Dictionary<string, string>()
            //{
            //    ["Accept"] = "application/json, text/javascript, */*; q=0.01",
            //    ["Accept-Encoding"] = "gzip, deflate, br",
            //    ["Accept-Language"] = "en-US,en;q=0.9",
            //    ["User-Agent"] = "Mozilla/5.0(Windows NT 10.0; Win64; x64) AppleWebKit/537.36(KHTML, like Gecko) Chrome/81.0.4044.122 Safari/537.36",
            //    ["X-Requested-With"] = "XMLHttpRequest",
            //    ["Referer"] = "https://www.whoscored.com/Matches/1549887/LiveStatistics/England-Premier-League-2021-2022-Everton-Chelsea",

            //    ["Model-last-Mode"] = ModelLastModeHeader,
            //    ["Sec-Fetch-Dest"] = "empty",
            //    ["Sec-Fetch-Mode"] = "cors",
            //    ["Sec-Fetch-Site"] = "same-origin",
            //    ["Connection"] = "keep-alive",
            //    ["Host"] = "www.whoscored.com",

            //    //["Accept-Encoding"] = "gzip, deflate, br",
            //    //["Accept-Language"] = "en-US,en;q=0.9",
            //    //["Content-Type"] = "application/x-www-form-urlencoded",
            //    //["Referer"] = $"{leaguePage}",
            //    //["authorization"] = $"Bearer {bearerToken}",
            //    //["Origin"] = "https://www.xscores.com",

            //};

            //// await page.SetRequestInterceptionAsync(true);
            //page.Request += async (sender, e) => await e.Request.ContinueAsync(new Payload
            //{
            //    Method = HttpMethod.Get,
            //    Headers = headers,
            //});

            //await page.SetCookieAsync(cookies);


            //await page.GoToAsync(defensivePlayerStatseUrl);
            //var playerContent = await page.GetContentAsync();
            //playerContent = Regex.Replace(playerContent, "<.*?>", String.Empty);
            //var jsonResponse = JsonConvert.DeserializeObject<dynamic>(content);
            //WhoScoredPlayerStatsDefensiveDto playerStats = JsonConvert.DeserializeObject<WhoScoredPlayerStatsDefensiveDto>(jsonResponse);



            //var offensivePlayerStatseUrl = $"https://www.whoscored.com/StatisticsFeed/1/GetMatchCentrePlayerStatistics?category=offensive&subcategory=all&statsAccumulationType=0&isCurrent=true&playerId=&teamIds=31&matchId={matchStats.MatchId}&stageId=&tournamentOptions=&sortBy=&sortAscending=&age=&ageComparisonType=&appearances=&appearancesComparisonType=&field=&nationality=&positionOptions=&timeOfTheGameEnd=&timeOfTheGameStart=&isMinApp=&page=&includeZeroValues=&numberOfPlayersToPick=";
            //var passingPlayerStatseUrl = $"https://www.whoscored.com/StatisticsFeed/1/GetMatchCentrePlayerStatistics?category=passing&subcategory=all&statsAccumulationType=0&isCurrent=true&playerId=&teamIds=31&matchId={matchStats.MatchId}&stageId=&tournamentOptions=&sortBy=&sortAscending=&age=&ageComparisonType=&appearances=&appearancesComparisonType=&field=&nationality=&positionOptions=&timeOfTheGameEnd=&timeOfTheGameStart=&isMinApp=&page=&includeZeroValues=&numberOfPlayersToPick=";


            //  var result = await page.GetCookiesAsync();

            Thread.Sleep(3432);

            //var bearerToken = await page.EvaluateExpressionAsync<string>("access_token");
            //var leagueCode = await page.EvaluateExpressionAsync<string>("options.loadedLeagueCode");




            //*[@id="h2h-player-stats-options"]/li[1]


            await page.SetRequestInterceptionAsync(true);




            var link = await page.XPathAsync($"//*[@id='h2h-player-stats-options']/li[1]");
            await link[0].ClickAsync();

            page.Response += async (object sender, ResponseCreatedEventArgs e) =>
            {
                var defensiveStats = e.Response.Url.Contains("subcategory=defensive");
                if (defensiveStats)
                {
                    var txt = await e.Response.TextAsync();
                    var textderp = txt;
                    var responseString = " {  \"playerTableStats\" :  [{\"height\":182,\"weight\":77,\"age\":26,\"isManOfTheMatch\":false,\"isActive\":false,\"playedPositions\":\"-DL-ML-MR-\",\"playedPositionsShort\":\"D(L),M(LR)\",\"teamRegionName\":\"England\",\"regionCode\":\"br\",\"tournamentShortName\":\"EPL\",\"apps\":1,\"subOn\":0,\"tacklePerGame\":5.0,\"interceptionPerGame\":0.0,\"foulsPerGame\":0.0,\"offsideWonPerGame\":0.0,\"clearancePerGame\":0.0,\"wasDribbledPerGame\":1.0,\"outfielderBlockPerGame\":0.0,\"name\":\"Kenedy\",\"firstName\":\"Robert Kenedy\",\"lastName\":\"Nunes do Nascimento\",\"playerId\":132838,\"positionText\":\"Midfielder\",\"teamId\":15,\"teamName\":\"Chelsea\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":7.46,\"minsPlayed\":59,\"goalOwn\":0.0,\"ranking\":1},{\"height\":173,\"weight\":73,\"age\":31,\"isManOfTheMatch\":false,\"isActive\":false,\"playedPositions\":\"-DMC-\",\"playedPositionsShort\":\"DMC\",\"teamRegionName\":\"England\",\"regionCode\":\"br\",\"tournamentShortName\":\"EPL\",\"apps\":28,\"subOn\":3,\"tacklePerGame\":2.6428571428571428,\"interceptionPerGame\":0.8214285714285714,\"foulsPerGame\":1.0714285714285714,\"offsideWonPerGame\":0.0,\"clearancePerGame\":1.2857142857142858,\"wasDribbledPerGame\":2.5357142857142856,\"outfielderBlockPerGame\":0.32142857142857145,\"name\":\"Allan\",\"firstName\":\"Allan\",\"lastName\":\"Marques Loureiro\",\"playerId\":82438,\"positionText\":\"Midfielder\",\"teamId\":31,\"teamName\":\"Everton\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":6.4971428571428564,\"minsPlayed\":2188,\"goalOwn\":0.0,\"ranking\":2},{\"height\":178,\"weight\":74,\"age\":29,\"isManOfTheMatch\":false,\"isActive\":false,\"playedPositions\":\"-DC-DL-ML-\",\"playedPositionsShort\":\"D(CL),M(L)\",\"teamRegionName\":\"England\",\"regionCode\":\"fr\",\"tournamentShortName\":\"EPL\",\"apps\":13,\"subOn\":0,\"tacklePerGame\":2.5384615384615383,\"interceptionPerGame\":1.0769230769230769,\"foulsPerGame\":1.1538461538461537,\"offsideWonPerGame\":0.076923076923076927,\"clearancePerGame\":1.9230769230769231,\"wasDribbledPerGame\":0.53846153846153844,\"outfielderBlockPerGame\":0.38461538461538464,\"name\":\"Lucas Digne\",\"firstName\":\"Lucas\",\"lastName\":\"Digne\",\"playerId\":89925,\"positionText\":\"Defender\",\"teamId\":31,\"teamName\":\"Everton\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":6.796153846153846,\"minsPlayed\":1170,\"goalOwn\":1.0,\"ranking\":3},{\"height\":184,\"weight\":75,\"age\":29,\"isManOfTheMatch\":false,\"isActive\":true,\"playedPositions\":\"-MC-\",\"playedPositionsShort\":\"M(C)\",\"teamRegionName\":\"England\",\"regionCode\":\"ml\",\"tournamentShortName\":\"EPL\",\"apps\":30,\"subOn\":1,\"tacklePerGame\":2.5,\"interceptionPerGame\":0.93333333333333335,\"foulsPerGame\":1.3,\"offsideWonPerGame\":0.0,\"clearancePerGame\":1.0,\"wasDribbledPerGame\":1.3,\"outfielderBlockPerGame\":0.26666666666666666,\"name\":\"Abdoulaye Doucouré\",\"firstName\":\"Abdoulaye\",\"lastName\":\"Doucouré\",\"playerId\":116317,\"positionText\":\"Midfielder\",\"teamId\":31,\"teamName\":\"Everton\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":6.7236666666666682,\"minsPlayed\":2538,\"goalOwn\":0.0,\"ranking\":4},{\"height\":168,\"weight\":68,\"age\":31,\"isManOfTheMatch\":false,\"isActive\":true,\"playedPositions\":\"-DMC-\",\"playedPositionsShort\":\"DMC\",\"teamRegionName\":\"England\",\"regionCode\":\"fr\",\"tournamentShortName\":\"EPL\",\"apps\":26,\"subOn\":5,\"tacklePerGame\":2.2692307692307692,\"interceptionPerGame\":1.1923076923076923,\"foulsPerGame\":0.84615384615384615,\"offsideWonPerGame\":0.038461538461538464,\"clearancePerGame\":0.30769230769230771,\"wasDribbledPerGame\":0.57692307692307687,\"outfielderBlockPerGame\":0.076923076923076927,\"name\":\"N'Golo Kanté\",\"firstName\":\"N'Golo\",\"lastName\":\"Kanté\",\"playerId\":114075,\"positionText\":\"Midfielder\",\"teamId\":15,\"teamName\":\"Chelsea\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":7.0061538461538468,\"minsPlayed\":1778,\"goalOwn\":0.0,\"ranking\":5},{\"height\":180,\"weight\":65,\"age\":30,\"isManOfTheMatch\":false,\"isActive\":true,\"playedPositions\":\"-DMC-\",\"playedPositionsShort\":\"DMC\",\"teamRegionName\":\"England\",\"regionCode\":\"it\",\"tournamentShortName\":\"EPL\",\"apps\":29,\"subOn\":3,\"tacklePerGame\":2.2068965517241379,\"interceptionPerGame\":1.2413793103448276,\"foulsPerGame\":1.0344827586206897,\"offsideWonPerGame\":0.034482758620689655,\"clearancePerGame\":0.68965517241379315,\"wasDribbledPerGame\":1.8620689655172413,\"outfielderBlockPerGame\":0.13793103448275862,\"name\":\"Jorginho\",\"firstName\":\"Jorge Luiz\",\"lastName\":\"Frello Filho\",\"playerId\":106968,\"positionText\":\"Midfielder\",\"teamId\":15,\"teamName\":\"Chelsea\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":6.9655172413793114,\"minsPlayed\":2279,\"goalOwn\":0.0,\"ranking\":6},{\"height\":184,\"weight\":76,\"age\":25,\"isManOfTheMatch\":false,\"isActive\":false,\"playedPositions\":\"-MC-\",\"playedPositionsShort\":\"M(C)\",\"teamRegionName\":\"England\",\"regionCode\":\"nl\",\"tournamentShortName\":\"EPL\",\"apps\":7,\"subOn\":2,\"tacklePerGame\":2.1428571428571428,\"interceptionPerGame\":0.8571428571428571,\"foulsPerGame\":1.0,\"offsideWonPerGame\":0.0,\"clearancePerGame\":0.5714285714285714,\"wasDribbledPerGame\":1.0,\"outfielderBlockPerGame\":0.2857142857142857,\"name\":\"Donny van de Beek\",\"firstName\":\"Donny\",\"lastName\":\"van de Beek\",\"playerId\":275035,\"positionText\":\"Midfielder\",\"teamId\":31,\"teamName\":\"Everton\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":6.4657142857142853,\"minsPlayed\":484,\"goalOwn\":0.0,\"ranking\":7},{\"height\":183,\"weight\":74,\"age\":24,\"isManOfTheMatch\":false,\"isActive\":true,\"playedPositions\":\"-DC-DL-DR-\",\"playedPositionsShort\":\"D(CLR)\",\"teamRegionName\":\"England\",\"regionCode\":\"gb-eng\",\"tournamentShortName\":\"EPL\",\"apps\":23,\"subOn\":0,\"tacklePerGame\":2.0434782608695654,\"interceptionPerGame\":0.65217391304347827,\"foulsPerGame\":0.73913043478260865,\"offsideWonPerGame\":0.30434782608695654,\"clearancePerGame\":3.9565217391304346,\"wasDribbledPerGame\":0.65217391304347827,\"outfielderBlockPerGame\":0.82608695652173914,\"name\":\"Ben Godfrey\",\"firstName\":\"Ben\",\"lastName\":\"Godfrey\",\"playerId\":287504,\"positionText\":\"Defender\",\"teamId\":31,\"teamName\":\"Everton\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":6.5095652173913034,\"minsPlayed\":2031,\"goalOwn\":0.0,\"ranking\":8},{\"height\":178,\"weight\":78,\"age\":28,\"isManOfTheMatch\":false,\"isActive\":true,\"playedPositions\":\"-MC-ML-\",\"playedPositionsShort\":\"M(CL)\",\"teamRegionName\":\"England\",\"regionCode\":\"hr\",\"tournamentShortName\":\"EPL\",\"apps\":25,\"subOn\":9,\"tacklePerGame\":2.04,\"interceptionPerGame\":0.28,\"foulsPerGame\":0.96,\"offsideWonPerGame\":0.0,\"clearancePerGame\":0.36,\"wasDribbledPerGame\":0.72,\"outfielderBlockPerGame\":0.16,\"name\":\"Mateo Kovacic\",\"firstName\":\"Mateo\",\"lastName\":\"Kovacic\",\"playerId\":93894,\"positionText\":\"Midfielder\",\"teamId\":15,\"teamName\":\"Chelsea\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":7.0496000000000008,\"minsPlayed\":1557,\"goalOwn\":0.0,\"ranking\":9},{\"height\":177,\"weight\":67,\"age\":34,\"isManOfTheMatch\":false,\"isActive\":true,\"playedPositions\":\"-DC-DR-MR-\",\"playedPositionsShort\":\"D(CR),M(R)\",\"teamRegionName\":\"England\",\"regionCode\":\"ie\",\"tournamentShortName\":\"EPL\",\"apps\":30,\"subOn\":0,\"tacklePerGame\":2.0333333333333332,\"interceptionPerGame\":1.0666666666666667,\"foulsPerGame\":0.46666666666666667,\"offsideWonPerGame\":0.2,\"clearancePerGame\":2.4666666666666668,\"wasDribbledPerGame\":0.6,\"outfielderBlockPerGame\":0.36666666666666664,\"name\":\"Séamus Coleman\",\"firstName\":\"Séamus\",\"lastName\":\"Coleman\",\"playerId\":31826,\"positionText\":\"Defender\",\"teamId\":31,\"teamName\":\"Everton\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":6.6106666666666651,\"minsPlayed\":2658,\"goalOwn\":1.0,\"ranking\":10},{\"height\":184,\"weight\":76,\"age\":27,\"isManOfTheMatch\":false,\"isActive\":false,\"playedPositions\":\"-DC-DL-MC-ML-MR-\",\"playedPositionsShort\":\"D(CL),M(CLR)\",\"teamRegionName\":\"England\",\"regionCode\":\"es\",\"tournamentShortName\":\"EPL\",\"apps\":10,\"subOn\":5,\"tacklePerGame\":2.0,\"interceptionPerGame\":0.7,\"foulsPerGame\":0.9,\"offsideWonPerGame\":0.0,\"clearancePerGame\":0.9,\"wasDribbledPerGame\":0.7,\"outfielderBlockPerGame\":0.3,\"name\":\"Saúl Ñíguez\",\"firstName\":\"Saúl\",\"lastName\":\"Ñíguez\",\"playerId\":112161,\"positionText\":\"Midfielder\",\"teamId\":15,\"teamName\":\"Chelsea\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":6.4899999999999993,\"minsPlayed\":480,\"goalOwn\":0.0,\"ranking\":11},{\"height\":190,\"weight\":75,\"age\":23,\"isManOfTheMatch\":false,\"isActive\":true,\"playedPositions\":\"-DC-DMC-DR-\",\"playedPositionsShort\":\"D(CR),DMC\",\"teamRegionName\":\"England\",\"regionCode\":\"gb-eng\",\"tournamentShortName\":\"EPL\",\"apps\":20,\"subOn\":3,\"tacklePerGame\":2.0,\"interceptionPerGame\":0.95,\"foulsPerGame\":0.95,\"offsideWonPerGame\":0.3,\"clearancePerGame\":2.1,\"wasDribbledPerGame\":0.35,\"outfielderBlockPerGame\":0.3,\"name\":\"Trevoh Chalobah\",\"firstName\":\"Trevoh\",\"lastName\":\"Chalobah\",\"playerId\":353292,\"positionText\":\"Defender\",\"teamId\":15,\"teamName\":\"Chelsea\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":7.0324999999999989,\"minsPlayed\":1451,\"goalOwn\":0.0,\"ranking\":12},{\"height\":180,\"weight\":71,\"age\":23,\"isManOfTheMatch\":false,\"isActive\":true,\"playedPositions\":\"-DC-DL-ML-\",\"playedPositionsShort\":\"D(CL),M(L)\",\"teamRegionName\":\"England\",\"regionCode\":\"ua\",\"tournamentShortName\":\"EPL\",\"apps\":13,\"subOn\":1,\"tacklePerGame\":1.9230769230769231,\"interceptionPerGame\":1.2307692307692308,\"foulsPerGame\":1.0,\"offsideWonPerGame\":0.23076923076923078,\"clearancePerGame\":2.0769230769230771,\"wasDribbledPerGame\":0.69230769230769229,\"outfielderBlockPerGame\":0.15384615384615385,\"name\":\"Vitaliy Mykolenko\",\"firstName\":\"Vitaliy\",\"lastName\":\"Mykolenko\",\"playerId\":345516,\"positionText\":\"Defender\",\"teamId\":31,\"teamName\":\"Everton\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":6.6938461538461524,\"minsPlayed\":1056,\"goalOwn\":0.0,\"ranking\":13},{\"height\":178,\"weight\":76,\"age\":33,\"isManOfTheMatch\":false,\"isActive\":true,\"playedPositions\":\"-DC-DL-DR-MR-\",\"playedPositionsShort\":\"D(CLR),M(R)\",\"teamRegionName\":\"England\",\"regionCode\":\"es\",\"tournamentShortName\":\"EPL\",\"apps\":27,\"subOn\":3,\"tacklePerGame\":1.8888888888888888,\"interceptionPerGame\":0.85185185185185186,\"foulsPerGame\":0.92592592592592593,\"offsideWonPerGame\":0.07407407407407407,\"clearancePerGame\":2.2592592592592591,\"wasDribbledPerGame\":0.70370370370370372,\"outfielderBlockPerGame\":0.33333333333333331,\"name\":\"César Azpilicueta\",\"firstName\":\"César\",\"lastName\":\"Azpilicueta\",\"playerId\":25931,\"positionText\":\"Defender\",\"teamId\":15,\"teamName\":\"Chelsea\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":6.8203703703703713,\"minsPlayed\":2075,\"goalOwn\":0.0,\"ranking\":14},{\"height\":182,\"weight\":73,\"age\":23,\"isManOfTheMatch\":false,\"isActive\":false,\"playedPositions\":\"-DC-DL-\",\"playedPositionsShort\":\"D(CL)\",\"teamRegionName\":\"England\",\"regionCode\":\"fr\",\"tournamentShortName\":\"EPL\",\"apps\":8,\"subOn\":2,\"tacklePerGame\":1.75,\"interceptionPerGame\":1.375,\"foulsPerGame\":1.0,\"offsideWonPerGame\":0.75,\"clearancePerGame\":2.375,\"wasDribbledPerGame\":0.625,\"outfielderBlockPerGame\":0.375,\"name\":\"Malang Sarr\",\"firstName\":\"Malang\",\"lastName\":\"Sarr\",\"playerId\":322747,\"positionText\":\"Defender\",\"teamId\":15,\"teamName\":\"Chelsea\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":6.7675,\"minsPlayed\":546,\"goalOwn\":0.0,\"ranking\":15},{\"height\":174,\"weight\":60,\"age\":32,\"isManOfTheMatch\":false,\"isActive\":true,\"playedPositions\":\"-DL-MC-ML-\",\"playedPositionsShort\":\"D(L),M(CL)\",\"teamRegionName\":\"England\",\"regionCode\":\"gb-eng\",\"tournamentShortName\":\"EPL\",\"apps\":11,\"subOn\":3,\"tacklePerGame\":1.6363636363636365,\"interceptionPerGame\":1.2727272727272727,\"foulsPerGame\":0.72727272727272729,\"offsideWonPerGame\":0.0,\"clearancePerGame\":0.90909090909090906,\"wasDribbledPerGame\":1.1818181818181819,\"outfielderBlockPerGame\":0.45454545454545453,\"name\":\"Fabian Delph\",\"firstName\":\"Fabian\",\"lastName\":\"Delph\",\"playerId\":27213,\"positionText\":\"Midfielder\",\"teamId\":31,\"teamName\":\"Everton\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":6.6118181818181823,\"minsPlayed\":666,\"goalOwn\":0.0,\"ranking\":16},{\"height\":0,\"weight\":0,\"age\":21,\"isManOfTheMatch\":false,\"isActive\":true,\"playedPositions\":\"-AML-AMR-\",\"playedPositionsShort\":\"AM(LR)\",\"teamRegionName\":\"England\",\"regionCode\":\"gb-eng\",\"tournamentShortName\":\"EPL\",\"apps\":35,\"subOn\":10,\"tacklePerGame\":1.5428571428571429,\"interceptionPerGame\":0.62857142857142856,\"foulsPerGame\":0.7142857142857143,\"offsideWonPerGame\":0.0,\"clearancePerGame\":0.22857142857142856,\"wasDribbledPerGame\":1.0857142857142856,\"outfielderBlockPerGame\":0.085714285714285715,\"name\":\"Anthony Gordon\",\"firstName\":\"Anthony\",\"lastName\":\"Gordon\",\"playerId\":349669,\"positionText\":\"Forward\",\"teamId\":31,\"teamName\":\"Everton\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":6.6968571428571417,\"minsPlayed\":2285,\"goalOwn\":0.0,\"ranking\":17},{\"height\":181,\"weight\":77,\"age\":31,\"isManOfTheMatch\":false,\"isActive\":true,\"playedPositions\":\"-AML-AMR-FW-\",\"playedPositionsShort\":\"AM(LR),FW\",\"teamRegionName\":\"England\",\"regionCode\":\"gb-eng\",\"tournamentShortName\":\"EPL\",\"apps\":21,\"subOn\":4,\"tacklePerGame\":1.4761904761904763,\"interceptionPerGame\":0.66666666666666663,\"foulsPerGame\":0.47619047619047616,\"offsideWonPerGame\":0.0,\"clearancePerGame\":0.19047619047619047,\"wasDribbledPerGame\":1.1904761904761905,\"outfielderBlockPerGame\":0.095238095238095233,\"name\":\"Andros Townsend\",\"firstName\":\"Andros\",\"lastName\":\"Townsend\",\"playerId\":71522,\"positionText\":\"Midfielder\",\"teamId\":31,\"teamName\":\"Everton\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":6.7104761904761911,\"minsPlayed\":1459,\"goalOwn\":0.0,\"ranking\":18},{\"height\":188,\"weight\":84,\"age\":31,\"isManOfTheMatch\":false,\"isActive\":false,\"playedPositions\":\"-DC-DL-ML-\",\"playedPositionsShort\":\"D(CL),M(L)\",\"teamRegionName\":\"England\",\"regionCode\":\"es\",\"tournamentShortName\":\"EPL\",\"apps\":28,\"subOn\":3,\"tacklePerGame\":1.4642857142857142,\"interceptionPerGame\":1.5357142857142858,\"foulsPerGame\":0.8928571428571429,\"offsideWonPerGame\":0.071428571428571425,\"clearancePerGame\":1.7857142857142858,\"wasDribbledPerGame\":0.6785714285714286,\"outfielderBlockPerGame\":0.17857142857142858,\"name\":\"Marcos Alonso\",\"firstName\":\"Marcos\",\"lastName\":\"Alonso\",\"playerId\":84008,\"positionText\":\"Defender\",\"teamId\":15,\"teamName\":\"Chelsea\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":7.095,\"minsPlayed\":2173,\"goalOwn\":0.0,\"ranking\":19},{\"height\":191,\"weight\":82,\"age\":29,\"isManOfTheMatch\":false,\"isActive\":true,\"playedPositions\":\"-DC-DR-\",\"playedPositionsShort\":\"D(CR)\",\"teamRegionName\":\"England\",\"regionCode\":\"gb-eng\",\"tournamentShortName\":\"EPL\",\"apps\":32,\"subOn\":1,\"tacklePerGame\":1.4375,\"interceptionPerGame\":1.9375,\"foulsPerGame\":0.5,\"offsideWonPerGame\":0.3125,\"clearancePerGame\":4.0,\"wasDribbledPerGame\":0.53125,\"outfielderBlockPerGame\":0.875,\"name\":\"Michael Keane\",\"firstName\":\"Michael\",\"lastName\":\"Keane\",\"playerId\":107941,\"positionText\":\"Defender\",\"teamId\":31,\"teamName\":\"Everton\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":6.7178125000000017,\"minsPlayed\":2793,\"goalOwn\":2.0,\"ranking\":20},{\"height\":180,\"weight\":75,\"age\":26,\"isManOfTheMatch\":false,\"isActive\":true,\"playedPositions\":\"-MC-ML-MR-\",\"playedPositionsShort\":\"M(CLR)\",\"teamRegionName\":\"England\",\"regionCode\":\"ng\",\"tournamentShortName\":\"EPL\",\"apps\":28,\"subOn\":6,\"tacklePerGame\":1.4285714285714286,\"interceptionPerGame\":0.7142857142857143,\"foulsPerGame\":0.5714285714285714,\"offsideWonPerGame\":0.035714285714285712,\"clearancePerGame\":0.8928571428571429,\"wasDribbledPerGame\":1.1071428571428572,\"outfielderBlockPerGame\":0.10714285714285714,\"name\":\"Alex Iwobi\",\"firstName\":\"Alex\",\"lastName\":\"Iwobi\",\"playerId\":136824,\"positionText\":\"Forward\",\"teamId\":31,\"teamName\":\"Everton\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":6.5789285714285706,\"minsPlayed\":2037,\"goalOwn\":0.0,\"ranking\":21},{\"height\":190,\"weight\":85,\"age\":29,\"isManOfTheMatch\":false,\"isActive\":false,\"playedPositions\":\"-DC-DR-\",\"playedPositionsShort\":\"D(CR)\",\"teamRegionName\":\"England\",\"regionCode\":\"de\",\"tournamentShortName\":\"EPL\",\"apps\":34,\"subOn\":0,\"tacklePerGame\":1.411764705882353,\"interceptionPerGame\":0.82352941176470584,\"foulsPerGame\":1.0294117647058822,\"offsideWonPerGame\":0.41176470588235292,\"clearancePerGame\":2.5588235294117645,\"wasDribbledPerGame\":0.35294117647058826,\"outfielderBlockPerGame\":0.3235294117647059,\"name\":\"Antonio Rüdiger\",\"firstName\":\"Antonio\",\"lastName\":\"Rüdiger\",\"playerId\":104010,\"positionText\":\"Defender\",\"teamId\":15,\"teamName\":\"Chelsea\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":6.8670588235294119,\"minsPlayed\":3035,\"goalOwn\":0.0,\"ranking\":22},{\"height\":184,\"weight\":63,\"age\":26,\"isManOfTheMatch\":false,\"isActive\":true,\"playedPositions\":\"-DC-DMC-DR-MR-\",\"playedPositionsShort\":\"D(CR),DMC,M(R)\",\"teamRegionName\":\"England\",\"regionCode\":\"gb-eng\",\"tournamentShortName\":\"EPL\",\"apps\":25,\"subOn\":2,\"tacklePerGame\":1.4,\"interceptionPerGame\":1.04,\"foulsPerGame\":1.04,\"offsideWonPerGame\":0.2,\"clearancePerGame\":3.72,\"wasDribbledPerGame\":0.6,\"outfielderBlockPerGame\":0.68,\"name\":\"Mason Holgate\",\"firstName\":\"Mason\",\"lastName\":\"Holgate\",\"playerId\":297544,\"positionText\":\"Defender\",\"teamId\":31,\"teamName\":\"Everton\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":6.5312,\"minsPlayed\":2134,\"goalOwn\":1.0,\"ranking\":23},{\"height\":184,\"weight\":83,\"age\":25,\"isManOfTheMatch\":false,\"isActive\":false,\"playedPositions\":\"-AMC-AML-AMR-FW-\",\"playedPositionsShort\":\"AM(CLR),FW\",\"teamRegionName\":\"England\",\"regionCode\":\"br\",\"tournamentShortName\":\"EPL\",\"apps\":30,\"subOn\":2,\"tacklePerGame\":1.3333333333333333,\"interceptionPerGame\":0.4,\"foulsPerGame\":1.2,\"offsideWonPerGame\":0.0,\"clearancePerGame\":1.1,\"wasDribbledPerGame\":0.53333333333333333,\"outfielderBlockPerGame\":0.13333333333333333,\"name\":\"Richarlison\",\"firstName\":\"Richarlison\",\"lastName\":\"de Andrade\",\"playerId\":317804,\"positionText\":\"Forward\",\"teamId\":31,\"teamName\":\"Everton\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":6.9613333333333323,\"minsPlayed\":2528,\"goalOwn\":0.0,\"ranking\":24},{\"height\":178,\"weight\":70,\"age\":23,\"isManOfTheMatch\":false,\"isActive\":true,\"playedPositions\":\"-MC-ML-MR-\",\"playedPositionsShort\":\"M(CLR)\",\"teamRegionName\":\"England\",\"regionCode\":\"gb-eng\",\"tournamentShortName\":\"EPL\",\"apps\":32,\"subOn\":5,\"tacklePerGame\":1.28125,\"interceptionPerGame\":0.40625,\"foulsPerGame\":0.9375,\"offsideWonPerGame\":0.0,\"clearancePerGame\":0.34375,\"wasDribbledPerGame\":0.75,\"outfielderBlockPerGame\":0.03125,\"name\":\"Mason Mount\",\"firstName\":\"Mason\",\"lastName\":\"Mount\",\"playerId\":343346,\"positionText\":\"Midfielder\",\"teamId\":15,\"teamName\":\"Chelsea\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":7.191562499999999,\"minsPlayed\":2365,\"goalOwn\":0.0,\"ranking\":25},{\"height\":182,\"weight\":82,\"age\":22,\"isManOfTheMatch\":false,\"isActive\":true,\"playedPositions\":\"-DC-DMC-DR-MR-\",\"playedPositionsShort\":\"D(CR),DMC,M(R)\",\"teamRegionName\":\"England\",\"regionCode\":\"gb-eng\",\"tournamentShortName\":\"EPL\",\"apps\":26,\"subOn\":4,\"tacklePerGame\":1.2692307692307692,\"interceptionPerGame\":0.65384615384615385,\"foulsPerGame\":0.76923076923076927,\"offsideWonPerGame\":0.076923076923076927,\"clearancePerGame\":0.69230769230769229,\"wasDribbledPerGame\":0.5,\"outfielderBlockPerGame\":0.076923076923076927,\"name\":\"Reece James\",\"firstName\":\"Reece\",\"lastName\":\"James\",\"playerId\":361330,\"positionText\":\"Defender\",\"teamId\":15,\"teamName\":\"Chelsea\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":7.2369230769230768,\"minsPlayed\":1868,\"goalOwn\":1.0,\"ranking\":26},{\"height\":191,\"weight\":88,\"age\":26,\"isManOfTheMatch\":false,\"isActive\":true,\"playedPositions\":\"-MC-ML-MR-\",\"playedPositionsShort\":\"M(CLR)\",\"teamRegionName\":\"England\",\"regionCode\":\"gb-eng\",\"tournamentShortName\":\"EPL\",\"apps\":24,\"subOn\":11,\"tacklePerGame\":1.2083333333333333,\"interceptionPerGame\":0.45833333333333331,\"foulsPerGame\":0.75,\"offsideWonPerGame\":0.0,\"clearancePerGame\":0.70833333333333337,\"wasDribbledPerGame\":0.375,\"outfielderBlockPerGame\":0.25,\"name\":\"Ruben Loftus-Cheek\",\"firstName\":\"Ruben\",\"lastName\":\"Loftus-Cheek\",\"playerId\":255777,\"positionText\":\"Midfielder\",\"teamId\":15,\"teamName\":\"Chelsea\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":6.8699999999999983,\"minsPlayed\":1388,\"goalOwn\":0.0,\"ranking\":27},{\"height\":188,\"weight\":84,\"age\":29,\"isManOfTheMatch\":false,\"isActive\":false,\"playedPositions\":\"-MC-ML-MR-\",\"playedPositionsShort\":\"M(CLR)\",\"teamRegionName\":\"England\",\"regionCode\":\"pt\",\"tournamentShortName\":\"EPL\",\"apps\":14,\"subOn\":7,\"tacklePerGame\":1.1428571428571428,\"interceptionPerGame\":0.071428571428571425,\"foulsPerGame\":1.7142857142857142,\"offsideWonPerGame\":0.0,\"clearancePerGame\":0.5,\"wasDribbledPerGame\":1.7142857142857142,\"outfielderBlockPerGame\":0.14285714285714285,\"name\":\"André Gomes\",\"firstName\":\"André Filipe\",\"lastName\":\"Tavares Gomes\",\"playerId\":118123,\"positionText\":\"Midfielder\",\"teamId\":31,\"teamName\":\"Everton\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":6.1714285714285717,\"minsPlayed\":619,\"goalOwn\":0.0,\"ranking\":28},{\"height\":178,\"weight\":77,\"age\":25,\"isManOfTheMatch\":false,\"isActive\":true,\"playedPositions\":\"-DL-ML-\",\"playedPositionsShort\":\"D(L),M(L)\",\"teamRegionName\":\"England\",\"regionCode\":\"gb-eng\",\"tournamentShortName\":\"EPL\",\"apps\":7,\"subOn\":1,\"tacklePerGame\":1.1428571428571428,\"interceptionPerGame\":0.5714285714285714,\"foulsPerGame\":1.4285714285714286,\"offsideWonPerGame\":0.14285714285714285,\"clearancePerGame\":2.0,\"wasDribbledPerGame\":0.42857142857142855,\"outfielderBlockPerGame\":0.0,\"name\":\"Ben Chilwell\",\"firstName\":\"Ben\",\"lastName\":\"Chilwell\",\"playerId\":299272,\"positionText\":\"Defender\",\"teamId\":15,\"teamName\":\"Chelsea\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":7.4242857142857144,\"minsPlayed\":541,\"goalOwn\":0.0,\"ranking\":29},{\"height\":175,\"weight\":72,\"age\":25,\"isManOfTheMatch\":false,\"isActive\":false,\"playedPositions\":\"-DL-DR-MR-\",\"playedPositionsShort\":\"D(LR),M(R)\",\"teamRegionName\":\"England\",\"regionCode\":\"gb-eng\",\"tournamentShortName\":\"EPL\",\"apps\":15,\"subOn\":4,\"tacklePerGame\":1.1333333333333333,\"interceptionPerGame\":1.3333333333333333,\"foulsPerGame\":0.6,\"offsideWonPerGame\":0.13333333333333333,\"clearancePerGame\":1.7333333333333334,\"wasDribbledPerGame\":0.53333333333333333,\"outfielderBlockPerGame\":0.066666666666666666,\"name\":\"Jonjoe Kenny\",\"firstName\":\"Jonjoe\",\"lastName\":\"Kenny\",\"playerId\":255961,\"positionText\":\"Defender\",\"teamId\":31,\"teamName\":\"Everton\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":6.2746666666666666,\"minsPlayed\":1017,\"goalOwn\":0.0,\"ranking\":30},{\"height\":183,\"weight\":79,\"age\":38,\"isManOfTheMatch\":false,\"isActive\":true,\"playedPositions\":\"-DC-\",\"playedPositionsShort\":\"D(C)\",\"teamRegionName\":\"England\",\"regionCode\":\"br\",\"tournamentShortName\":\"EPL\",\"apps\":32,\"subOn\":4,\"tacklePerGame\":1.0,\"interceptionPerGame\":1.375,\"foulsPerGame\":0.375,\"offsideWonPerGame\":0.5625,\"clearancePerGame\":2.96875,\"wasDribbledPerGame\":0.34375,\"outfielderBlockPerGame\":0.96875,\"name\":\"Thiago Silva\",\"firstName\":\"Thiago Emiliano\",\"lastName\":\"da Silva\",\"playerId\":28550,\"positionText\":\"Defender\",\"teamId\":15,\"teamName\":\"Chelsea\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":7.075312499999999,\"minsPlayed\":2651,\"goalOwn\":0.0,\"ranking\":31},{\"height\":182,\"weight\":76,\"age\":21,\"isManOfTheMatch\":false,\"isActive\":false,\"playedPositions\":\"-MC-ML-MR-\",\"playedPositionsShort\":\"M(CLR)\",\"teamRegionName\":\"England\",\"regionCode\":\"gb-eng\",\"tournamentShortName\":\"EPL\",\"apps\":15,\"subOn\":4,\"tacklePerGame\":0.93333333333333335,\"interceptionPerGame\":0.13333333333333333,\"foulsPerGame\":0.66666666666666663,\"offsideWonPerGame\":0.0,\"clearancePerGame\":0.33333333333333331,\"wasDribbledPerGame\":1.0,\"outfielderBlockPerGame\":0.0,\"name\":\"Callum Hudson-Odoi\",\"firstName\":\"Callum\",\"lastName\":\"Hudson-Odoi\",\"playerId\":350088,\"positionText\":\"Forward\",\"teamId\":15,\"teamName\":\"Chelsea\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":6.772,\"minsPlayed\":966,\"goalOwn\":0.0,\"ranking\":32},{\"height\":195,\"weight\":94,\"age\":28,\"isManOfTheMatch\":false,\"isActive\":true,\"playedPositions\":\"-DC-\",\"playedPositionsShort\":\"D(C)\",\"teamRegionName\":\"England\",\"regionCode\":\"co\",\"tournamentShortName\":\"EPL\",\"apps\":13,\"subOn\":2,\"tacklePerGame\":0.92307692307692313,\"interceptionPerGame\":0.84615384615384615,\"foulsPerGame\":0.38461538461538464,\"offsideWonPerGame\":0.23076923076923078,\"clearancePerGame\":2.8461538461538463,\"wasDribbledPerGame\":0.23076923076923078,\"outfielderBlockPerGame\":0.69230769230769229,\"name\":\"Yerry Mina\",\"firstName\":\"Yerry\",\"lastName\":\"Mina\",\"playerId\":318432,\"positionText\":\"Defender\",\"teamId\":31,\"teamName\":\"Everton\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":6.6130769230769229,\"minsPlayed\":847,\"goalOwn\":0.0,\"ranking\":33},{\"height\":180,\"weight\":74,\"age\":26,\"isManOfTheMatch\":false,\"isActive\":true,\"playedPositions\":\"-AMC-AML-AMR-FW-\",\"playedPositionsShort\":\"AM(CLR),FW\",\"teamRegionName\":\"England\",\"regionCode\":\"gb-eng\",\"tournamentShortName\":\"EPL\",\"apps\":34,\"subOn\":6,\"tacklePerGame\":0.88235294117647056,\"interceptionPerGame\":0.44117647058823528,\"foulsPerGame\":0.35294117647058826,\"offsideWonPerGame\":0.0,\"clearancePerGame\":0.38235294117647056,\"wasDribbledPerGame\":0.35294117647058826,\"outfielderBlockPerGame\":0.058823529411764705,\"name\":\"Demarai Gray\",\"firstName\":\"Demarai\",\"lastName\":\"Gray\",\"playerId\":136945,\"positionText\":\"Forward\",\"teamId\":31,\"teamName\":\"Everton\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":6.7797058823529408,\"minsPlayed\":2352,\"goalOwn\":0.0,\"ranking\":34},{\"height\":180,\"weight\":65,\"age\":29,\"isManOfTheMatch\":false,\"isActive\":true,\"playedPositions\":\"-MC-ML-MR-\",\"playedPositionsShort\":\"M(CLR)\",\"teamRegionName\":\"England\",\"regionCode\":\"ma\",\"tournamentShortName\":\"EPL\",\"apps\":23,\"subOn\":9,\"tacklePerGame\":0.82608695652173914,\"interceptionPerGame\":0.43478260869565216,\"foulsPerGame\":1.0434782608695652,\"offsideWonPerGame\":0.0,\"clearancePerGame\":0.34782608695652173,\"wasDribbledPerGame\":1.1304347826086956,\"outfielderBlockPerGame\":0.043478260869565216,\"name\":\"Hakim Ziyech\",\"firstName\":\"Hakim\",\"lastName\":\"Ziyech\",\"playerId\":115868,\"positionText\":\"Midfielder\",\"teamId\":15,\"teamName\":\"Chelsea\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":6.923043478260869,\"minsPlayed\":1317,\"goalOwn\":0.0,\"ranking\":35},{\"height\":187,\"weight\":82,\"age\":26,\"isManOfTheMatch\":false,\"isActive\":false,\"playedPositions\":\"-DC-DMC-\",\"playedPositionsShort\":\"D(C),DMC\",\"teamRegionName\":\"England\",\"regionCode\":\"dk\",\"tournamentShortName\":\"EPL\",\"apps\":19,\"subOn\":2,\"tacklePerGame\":0.73684210526315785,\"interceptionPerGame\":1.5263157894736843,\"foulsPerGame\":0.57894736842105265,\"offsideWonPerGame\":0.68421052631578949,\"clearancePerGame\":2.6842105263157894,\"wasDribbledPerGame\":0.15789473684210525,\"outfielderBlockPerGame\":0.31578947368421051,\"name\":\"Andreas Christensen\",\"firstName\":\"Andreas\",\"lastName\":\"Christensen\",\"playerId\":130331,\"positionText\":\"Defender\",\"teamId\":15,\"teamName\":\"Chelsea\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":6.9042105263157882,\"minsPlayed\":1496,\"goalOwn\":0.0,\"ranking\":36},{\"height\":195,\"weight\":67,\"age\":20,\"isManOfTheMatch\":false,\"isActive\":false,\"playedPositions\":\"-DC-\",\"playedPositionsShort\":\"D(C)\",\"teamRegionName\":\"England\",\"regionCode\":\"gb-eng\",\"tournamentShortName\":\"EPL\",\"apps\":6,\"subOn\":2,\"tacklePerGame\":0.66666666666666663,\"interceptionPerGame\":0.16666666666666666,\"foulsPerGame\":0.5,\"offsideWonPerGame\":0.5,\"clearancePerGame\":3.3333333333333335,\"wasDribbledPerGame\":0.83333333333333337,\"outfielderBlockPerGame\":0.33333333333333331,\"name\":\"Jarrad Branthwaite\",\"firstName\":\"Jarrad\",\"lastName\":\"Branthwaite\",\"playerId\":381045,\"positionText\":\"Defender\",\"teamId\":31,\"teamName\":\"Everton\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":6.1516666666666673,\"minsPlayed\":388,\"goalOwn\":0.0,\"ranking\":37},{\"height\":0,\"weight\":0,\"age\":19,\"isManOfTheMatch\":false,\"isActive\":false,\"playedPositions\":null,\"playedPositionsShort\":\"Forward\",\"teamRegionName\":\"England\",\"regionCode\":\"gb-eng\",\"tournamentShortName\":\"EPL\",\"apps\":3,\"subOn\":3,\"tacklePerGame\":0.66666666666666663,\"interceptionPerGame\":0.0,\"foulsPerGame\":0.33333333333333331,\"offsideWonPerGame\":0.0,\"clearancePerGame\":0.0,\"wasDribbledPerGame\":0.33333333333333331,\"outfielderBlockPerGame\":0.0,\"name\":\"Lewis Dobbin\",\"firstName\":\"Lewis\",\"lastName\":\"Dobbin\",\"playerId\":425711,\"positionText\":\"Forward\",\"teamId\":31,\"teamName\":\"Everton\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":5.9899999999999993,\"minsPlayed\":30,\"goalOwn\":0.0,\"ranking\":38},{\"height\":187,\"weight\":71,\"age\":25,\"isManOfTheMatch\":false,\"isActive\":true,\"playedPositions\":\"-AML-FW-\",\"playedPositionsShort\":\"AM(L),FW\",\"teamRegionName\":\"England\",\"regionCode\":\"gb-eng\",\"tournamentShortName\":\"EPL\",\"apps\":17,\"subOn\":2,\"tacklePerGame\":0.6470588235294118,\"interceptionPerGame\":0.17647058823529413,\"foulsPerGame\":1.0,\"offsideWonPerGame\":0.11764705882352941,\"clearancePerGame\":0.70588235294117652,\"wasDribbledPerGame\":0.29411764705882354,\"outfielderBlockPerGame\":0.11764705882352941,\"name\":\"Dominic Calvert-Lewin\",\"firstName\":\"Dominic\",\"lastName\":\"Calvert-Lewin\",\"playerId\":141469,\"positionText\":\"Forward\",\"teamId\":31,\"teamName\":\"Everton\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":6.91764705882353,\"minsPlayed\":1286,\"goalOwn\":0.0,\"ranking\":39},{\"height\":188,\"weight\":76,\"age\":26,\"isManOfTheMatch\":false,\"isActive\":false,\"playedPositions\":\"-FW-MC-ML-\",\"playedPositionsShort\":\"M(CL),FW\",\"teamRegionName\":\"England\",\"regionCode\":\"gb-eng\",\"tournamentShortName\":\"EPL\",\"apps\":11,\"subOn\":10,\"tacklePerGame\":0.63636363636363635,\"interceptionPerGame\":0.54545454545454541,\"foulsPerGame\":0.81818181818181823,\"offsideWonPerGame\":0.0,\"clearancePerGame\":0.81818181818181823,\"wasDribbledPerGame\":0.36363636363636365,\"outfielderBlockPerGame\":0.18181818181818182,\"name\":\"Dele Alli\",\"firstName\":\"Dele\",\"lastName\":\"Alli\",\"playerId\":131519,\"positionText\":\"Midfielder\",\"teamId\":31,\"teamName\":\"Everton\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":6.2581818181818187,\"minsPlayed\":332,\"goalOwn\":0.0,\"ranking\":40},{\"height\":188,\"weight\":83,\"age\":23,\"isManOfTheMatch\":false,\"isActive\":true,\"playedPositions\":\"-FW-MC-MR-\",\"playedPositionsShort\":\"M(CR),FW\",\"teamRegionName\":\"England\",\"regionCode\":\"de\",\"tournamentShortName\":\"EPL\",\"apps\":29,\"subOn\":7,\"tacklePerGame\":0.58620689655172409,\"interceptionPerGame\":0.13793103448275862,\"foulsPerGame\":1.3793103448275863,\"offsideWonPerGame\":0.034482758620689655,\"clearancePerGame\":1.0344827586206897,\"wasDribbledPerGame\":0.34482758620689657,\"outfielderBlockPerGame\":0.034482758620689655,\"name\":\"Kai Havertz\",\"firstName\":\"Kai\",\"lastName\":\"Havertz\",\"playerId\":326413,\"positionText\":\"Midfielder\",\"teamId\":15,\"teamName\":\"Chelsea\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":6.8486206896551716,\"minsPlayed\":1816,\"goalOwn\":0.0,\"ranking\":41},{\"height\":188,\"weight\":90,\"age\":27,\"isManOfTheMatch\":false,\"isActive\":false,\"playedPositions\":\"-AML-AMR-FW-\",\"playedPositionsShort\":\"AM(LR),FW\",\"teamRegionName\":\"England\",\"regionCode\":\"nl\",\"tournamentShortName\":\"EPL\",\"apps\":2,\"subOn\":2,\"tacklePerGame\":0.5,\"interceptionPerGame\":0.0,\"foulsPerGame\":0.0,\"offsideWonPerGame\":0.0,\"clearancePerGame\":0.0,\"wasDribbledPerGame\":0.0,\"outfielderBlockPerGame\":0.0,\"name\":\"Anwar El Ghazi\",\"firstName\":\"Anwar\",\"lastName\":\"El Ghazi\",\"playerId\":232261,\"positionText\":\"Midfielder\",\"teamId\":31,\"teamName\":\"Everton\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":6.045,\"minsPlayed\":11,\"goalOwn\":0.0,\"ranking\":42},{\"height\":180,\"weight\":70,\"age\":24,\"isManOfTheMatch\":false,\"isActive\":true,\"playedPositions\":\"-MC-\",\"playedPositionsShort\":\"M(C)\",\"teamRegionName\":\"England\",\"regionCode\":\"gb-eng\",\"tournamentShortName\":\"EPL\",\"apps\":6,\"subOn\":4,\"tacklePerGame\":0.5,\"interceptionPerGame\":0.33333333333333331,\"foulsPerGame\":0.66666666666666663,\"offsideWonPerGame\":0.0,\"clearancePerGame\":1.3333333333333333,\"wasDribbledPerGame\":0.5,\"outfielderBlockPerGame\":0.16666666666666666,\"name\":\"Tom Davies\",\"firstName\":\"Tom\",\"lastName\":\"Davies\",\"playerId\":316077,\"positionText\":\"Midfielder\",\"teamId\":31,\"teamName\":\"Everton\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":6.2183333333333337,\"minsPlayed\":233,\"goalOwn\":0.0,\"ranking\":43},{\"height\":172,\"weight\":69,\"age\":24,\"isManOfTheMatch\":false,\"isActive\":true,\"playedPositions\":\"-FW-MC-ML-MR-\",\"playedPositionsShort\":\"M(CLR),FW\",\"teamRegionName\":\"England\",\"regionCode\":\"us\",\"tournamentShortName\":\"EPL\",\"apps\":22,\"subOn\":9,\"tacklePerGame\":0.45454545454545453,\"interceptionPerGame\":0.22727272727272727,\"foulsPerGame\":0.68181818181818177,\"offsideWonPerGame\":0.0,\"clearancePerGame\":0.36363636363636365,\"wasDribbledPerGame\":0.63636363636363635,\"outfielderBlockPerGame\":0.0,\"name\":\"Christian Pulisic\",\"firstName\":\"Christian\",\"lastName\":\"Pulisic\",\"playerId\":302692,\"positionText\":\"Midfielder\",\"teamId\":15,\"teamName\":\"Chelsea\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":6.6713636363636368,\"minsPlayed\":1286,\"goalOwn\":0.0,\"ranking\":44},{\"height\":180,\"weight\":75,\"age\":26,\"isManOfTheMatch\":false,\"isActive\":false,\"playedPositions\":\"-AMC-AML-AMR-FW-\",\"playedPositionsShort\":\"AM(CLR),FW\",\"teamRegionName\":\"England\",\"regionCode\":\"de\",\"tournamentShortName\":\"EPL\",\"apps\":21,\"subOn\":6,\"tacklePerGame\":0.38095238095238093,\"interceptionPerGame\":0.095238095238095233,\"foulsPerGame\":0.52380952380952384,\"offsideWonPerGame\":0.0,\"clearancePerGame\":0.19047619047619047,\"wasDribbledPerGame\":0.8571428571428571,\"outfielderBlockPerGame\":0.0,\"name\":\"Timo Werner\",\"firstName\":\"Timo\",\"lastName\":\"Werner\",\"playerId\":130903,\"positionText\":\"Forward\",\"teamId\":15,\"teamName\":\"Chelsea\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":6.5214285714285722,\"minsPlayed\":1286,\"goalOwn\":0.0,\"ranking\":45},{\"height\":186,\"weight\":83,\"age\":27,\"isManOfTheMatch\":false,\"isActive\":false,\"playedPositions\":\"-DC-DMC-DR-\",\"playedPositionsShort\":\"D(CR),DMC\",\"teamRegionName\":\"England\",\"regionCode\":\"ci\",\"tournamentShortName\":\"EPL\",\"apps\":3,\"subOn\":2,\"tacklePerGame\":0.33333333333333331,\"interceptionPerGame\":0.33333333333333331,\"foulsPerGame\":0.0,\"offsideWonPerGame\":0.0,\"clearancePerGame\":0.33333333333333331,\"wasDribbledPerGame\":0.66666666666666663,\"outfielderBlockPerGame\":0.0,\"name\":\"Jean-Philippe Gbamin\",\"firstName\":\"Jean-Philippe\",\"lastName\":\"Gbamin\",\"playerId\":129758,\"positionText\":\"Midfielder\",\"teamId\":31,\"teamName\":\"Everton\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":6.0733333333333333,\"minsPlayed\":67,\"goalOwn\":0.0,\"ranking\":46},{\"height\":186,\"weight\":98,\"age\":33,\"isManOfTheMatch\":false,\"isActive\":true,\"playedPositions\":\"-FW-\",\"playedPositionsShort\":\"FW\",\"teamRegionName\":\"England\",\"regionCode\":\"ve\",\"tournamentShortName\":\"EPL\",\"apps\":20,\"subOn\":12,\"tacklePerGame\":0.3,\"interceptionPerGame\":0.0,\"foulsPerGame\":0.6,\"offsideWonPerGame\":0.0,\"clearancePerGame\":0.5,\"wasDribbledPerGame\":0.5,\"outfielderBlockPerGame\":0.0,\"name\":\"Salomón Rondón\",\"firstName\":\"Salomón\",\"lastName\":\"Rondón\",\"playerId\":25964,\"positionText\":\"Forward\",\"teamId\":31,\"teamName\":\"Everton\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":6.1859999999999991,\"minsPlayed\":783,\"goalOwn\":0.0,\"ranking\":47},{\"height\":190,\"weight\":93,\"age\":29,\"isManOfTheMatch\":false,\"isActive\":false,\"playedPositions\":\"-AMR-FW-\",\"playedPositionsShort\":\"AM(R),FW\",\"teamRegionName\":\"England\",\"regionCode\":\"be\",\"tournamentShortName\":\"EPL\",\"apps\":26,\"subOn\":10,\"tacklePerGame\":0.076923076923076927,\"interceptionPerGame\":0.0,\"foulsPerGame\":0.30769230769230771,\"offsideWonPerGame\":0.0,\"clearancePerGame\":0.76923076923076927,\"wasDribbledPerGame\":0.15384615384615385,\"outfielderBlockPerGame\":0.038461538461538464,\"name\":\"Romelu Lukaku\",\"firstName\":\"Romelu\",\"lastName\":\"Lukaku\",\"playerId\":78498,\"positionText\":\"Forward\",\"teamId\":15,\"teamName\":\"Chelsea\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":6.8157692307692326,\"minsPlayed\":1586,\"goalOwn\":0.0,\"ranking\":48},{\"height\":197,\"weight\":86,\"age\":30,\"isManOfTheMatch\":false,\"isActive\":true,\"playedPositions\":\"-GK-\",\"playedPositionsShort\":\"GK\",\"teamRegionName\":\"England\",\"regionCode\":\"sn\",\"tournamentShortName\":\"EPL\",\"apps\":34,\"subOn\":0,\"tacklePerGame\":0.029411764705882353,\"interceptionPerGame\":0.0,\"foulsPerGame\":0.029411764705882353,\"offsideWonPerGame\":0.0,\"clearancePerGame\":0.70588235294117652,\"wasDribbledPerGame\":0.058823529411764705,\"outfielderBlockPerGame\":0.0,\"name\":\"Édouard Mendy\",\"firstName\":\"Édouard\",\"lastName\":\"Mendy\",\"playerId\":321390,\"positionText\":\"Goalkeeper\",\"teamId\":15,\"teamName\":\"Chelsea\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":6.6788235294117655,\"minsPlayed\":3060,\"goalOwn\":0.0,\"ranking\":49},{\"height\":185,\"weight\":77,\"age\":28,\"isManOfTheMatch\":false,\"isActive\":true,\"playedPositions\":\"-GK-\",\"playedPositionsShort\":\"GK\",\"teamRegionName\":\"England\",\"regionCode\":\"gb-eng\",\"tournamentShortName\":\"EPL\",\"apps\":35,\"subOn\":0,\"tacklePerGame\":0.028571428571428571,\"interceptionPerGame\":0.028571428571428571,\"foulsPerGame\":0.0,\"offsideWonPerGame\":0.0,\"clearancePerGame\":1.0285714285714285,\"wasDribbledPerGame\":0.028571428571428571,\"outfielderBlockPerGame\":0.0,\"name\":\"Jordan Pickford\",\"firstName\":\"Jordan\",\"lastName\":\"Pickford\",\"playerId\":110189,\"positionText\":\"Goalkeeper\",\"teamId\":31,\"teamName\":\"Everton\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":6.6048571428571421,\"minsPlayed\":3150,\"goalOwn\":0.0,\"ranking\":50},{\"height\":199,\"weight\":101,\"age\":35,\"isManOfTheMatch\":false,\"isActive\":true,\"playedPositions\":\"-GK-\",\"playedPositionsShort\":\"GK\",\"teamRegionName\":\"England\",\"regionCode\":\"ba\",\"tournamentShortName\":\"EPL\",\"apps\":3,\"subOn\":0,\"tacklePerGame\":0.0,\"interceptionPerGame\":0.0,\"foulsPerGame\":0.0,\"offsideWonPerGame\":0.0,\"clearancePerGame\":2.0,\"wasDribbledPerGame\":0.0,\"outfielderBlockPerGame\":0.0,\"name\":\"Asmir Begovic\",\"firstName\":\"Asmir\",\"lastName\":\"Begovic\",\"playerId\":23122,\"positionText\":\"Goalkeeper\",\"teamId\":31,\"teamName\":\"Everton\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":6.7399999999999993,\"minsPlayed\":270,\"goalOwn\":0.0,\"ranking\":51},{\"height\":183,\"weight\":78,\"age\":31,\"isManOfTheMatch\":false,\"isActive\":false,\"playedPositions\":\"-FW-\",\"playedPositionsShort\":\"FW\",\"teamRegionName\":\"England\",\"regionCode\":\"tr\",\"tournamentShortName\":\"EPL\",\"apps\":1,\"subOn\":1,\"tacklePerGame\":0.0,\"interceptionPerGame\":0.0,\"foulsPerGame\":0.0,\"offsideWonPerGame\":0.0,\"clearancePerGame\":0.0,\"wasDribbledPerGame\":0.0,\"outfielderBlockPerGame\":0.0,\"name\":\"Cenk Tosun\",\"firstName\":\"Cenk\",\"lastName\":\"Tosun\",\"playerId\":77438,\"positionText\":\"Forward\",\"teamId\":31,\"teamName\":\"Everton\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":5.96,\"minsPlayed\":6,\"goalOwn\":0.0,\"ranking\":52},{\"height\":191,\"weight\":73,\"age\":21,\"isManOfTheMatch\":false,\"isActive\":false,\"playedPositions\":\"-FW-\",\"playedPositionsShort\":\"FW\",\"teamRegionName\":\"England\",\"regionCode\":\"gb-eng\",\"tournamentShortName\":\"EPL\",\"apps\":1,\"subOn\":0,\"tacklePerGame\":0.0,\"interceptionPerGame\":0.0,\"foulsPerGame\":0.0,\"offsideWonPerGame\":0.0,\"clearancePerGame\":1.0,\"wasDribbledPerGame\":0.0,\"outfielderBlockPerGame\":1.0,\"name\":\"Ellis Simms\",\"firstName\":\"Ellis\",\"lastName\":\"Simms\",\"playerId\":396483,\"positionText\":\"Forward\",\"teamId\":31,\"teamName\":\"Everton\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":6.21,\"minsPlayed\":62,\"goalOwn\":0.0,\"ranking\":53},{\"height\":176,\"weight\":63,\"age\":28,\"isManOfTheMatch\":false,\"isActive\":false,\"playedPositions\":\"-DL-ML-\",\"playedPositionsShort\":\"D(L),M(L)\",\"teamRegionName\":\"England\",\"regionCode\":\"it\",\"tournamentShortName\":\"EPL\",\"apps\":1,\"subOn\":1,\"tacklePerGame\":0.0,\"interceptionPerGame\":0.0,\"foulsPerGame\":0.0,\"offsideWonPerGame\":0.0,\"clearancePerGame\":0.0,\"wasDribbledPerGame\":0.0,\"outfielderBlockPerGame\":0.0,\"name\":\"Emerson\",\"firstName\":\"Emerson\",\"lastName\":\"Palmieri dos Santos\",\"playerId\":101955,\"positionText\":\"Defender\",\"teamId\":15,\"teamName\":\"Chelsea\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":6.03,\"minsPlayed\":4,\"goalOwn\":0.0,\"ranking\":54},{\"height\":0,\"weight\":0,\"age\":19,\"isManOfTheMatch\":false,\"isActive\":true,\"playedPositions\":null,\"playedPositionsShort\":\"Midfielder\",\"teamRegionName\":\"England\",\"regionCode\":\"gb-eng\",\"tournamentShortName\":\"EPL\",\"apps\":1,\"subOn\":1,\"tacklePerGame\":0.0,\"interceptionPerGame\":0.0,\"foulsPerGame\":0.0,\"offsideWonPerGame\":0.0,\"clearancePerGame\":0.0,\"wasDribbledPerGame\":0.0,\"outfielderBlockPerGame\":0.0,\"name\":\"Isaac Price\",\"firstName\":\"Isaac\",\"lastName\":\"Price\",\"playerId\":413424,\"positionText\":\"Midfielder\",\"teamId\":31,\"teamName\":\"Everton\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":5.7,\"minsPlayed\":12,\"goalOwn\":0.0,\"ranking\":55},{\"height\":189,\"weight\":84,\"age\":28,\"isManOfTheMatch\":false,\"isActive\":true,\"playedPositions\":\"-GK-\",\"playedPositionsShort\":\"GK\",\"teamRegionName\":\"England\",\"regionCode\":\"es\",\"tournamentShortName\":\"EPL\",\"apps\":4,\"subOn\":0,\"tacklePerGame\":0.0,\"interceptionPerGame\":0.0,\"foulsPerGame\":0.0,\"offsideWonPerGame\":0.0,\"clearancePerGame\":1.5,\"wasDribbledPerGame\":0.0,\"outfielderBlockPerGame\":0.0,\"name\":\"Kepa Arrizabalaga\",\"firstName\":\"Kepa\",\"lastName\":\"Arrizabalaga\",\"playerId\":113880,\"positionText\":\"Goalkeeper\",\"teamId\":15,\"teamName\":\"Chelsea\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":7.0175,\"minsPlayed\":360,\"goalOwn\":0.0,\"ranking\":56},{\"height\":183,\"weight\":67,\"age\":22,\"isManOfTheMatch\":false,\"isActive\":false,\"playedPositions\":\"-AML-AMR-FW-\",\"playedPositionsShort\":\"AM(LR),FW\",\"teamRegionName\":\"England\",\"regionCode\":\"it\",\"tournamentShortName\":\"EPL\",\"apps\":1,\"subOn\":1,\"tacklePerGame\":0.0,\"interceptionPerGame\":0.0,\"foulsPerGame\":0.0,\"offsideWonPerGame\":0.0,\"clearancePerGame\":0.0,\"wasDribbledPerGame\":0.0,\"outfielderBlockPerGame\":0.0,\"name\":\"Moise Kean\",\"firstName\":\"Moise\",\"lastName\":\"Kean\",\"playerId\":328990,\"positionText\":\"Forward\",\"teamId\":31,\"teamName\":\"Everton\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":6.0,\"minsPlayed\":1,\"goalOwn\":0.0,\"ranking\":57},{\"height\":189,\"weight\":76,\"age\":28,\"isManOfTheMatch\":false,\"isActive\":false,\"playedPositions\":\"-MC-ML-MR-\",\"playedPositionsShort\":\"M(CLR)\",\"teamRegionName\":\"England\",\"regionCode\":\"gb-eng\",\"tournamentShortName\":\"EPL\",\"apps\":6,\"subOn\":5,\"tacklePerGame\":0.0,\"interceptionPerGame\":0.16666666666666666,\"foulsPerGame\":0.33333333333333331,\"offsideWonPerGame\":0.0,\"clearancePerGame\":0.0,\"wasDribbledPerGame\":0.16666666666666666,\"outfielderBlockPerGame\":0.0,\"name\":\"Ross Barkley\",\"firstName\":\"Ross\",\"lastName\":\"Barkley\",\"playerId\":92547,\"positionText\":\"Midfielder\",\"teamId\":15,\"teamName\":\"Chelsea\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":6.815,\"minsPlayed\":176,\"goalOwn\":0.0,\"ranking\":58},{\"height\":190,\"weight\":0,\"age\":19,\"isManOfTheMatch\":false,\"isActive\":false,\"playedPositions\":null,\"playedPositionsShort\":\"Midfielder\",\"teamRegionName\":\"England\",\"regionCode\":\"gb-eng\",\"tournamentShortName\":\"EPL\",\"apps\":3,\"subOn\":3,\"tacklePerGame\":0.0,\"interceptionPerGame\":0.0,\"foulsPerGame\":0.0,\"offsideWonPerGame\":0.0,\"clearancePerGame\":0.33333333333333331,\"wasDribbledPerGame\":0.0,\"outfielderBlockPerGame\":0.0,\"name\":\"Tyler Onyango\",\"firstName\":\"Tyler\",\"lastName\":\"Onyango\",\"playerId\":409497,\"positionText\":\"Midfielder\",\"teamId\":31,\"teamName\":\"Everton\",\"seasonId\":8618,\"seasonName\":\"2021/2022\",\"isOpta\":true,\"tournamentId\":2,\"tournamentRegionId\":252,\"tournamentRegionCode\":\"gb-eng\",\"tournamentRegionName\":\"England\",\"tournamentName\":\"Premier League\",\"rating\":6.0233333333333334,\"minsPlayed\":27,\"goalOwn\":0.0,\"ranking\":59}],  \"paging\" : {   \"currentPage\" :  1, \"totalPages\" :  0, \"resultsPerPage\" :  0, \"totalResults\" :  0, \"firstRecordIndex\" :  0, \"lastRecordIndex\" :  0},  \"statColumns\" :  [\"apps\",\"subOn\",\"minsPlayed\",\"tacklePerGame\",\"interceptionPerGame\",\"foulsPerGame\",\"offsideWonPerGame\",\"clearancePerGame\",\"wasDribbledPerGame\",\"outfielderBlockPerGame\",\"goalOwn\"] } ";
                    WhoScoredPlayerStatsDefensiveDto playerStats = JsonConvert.DeserializeObject<WhoScoredPlayerStatsDefensiveDto>(txt);
                    var test = playerStats;
                }

                var attackStats = e.Response.Url.Contains("subcategory=offensive");
                if (attackStats)
                {
                    var txt = await e.Response.TextAsync();
                    var textderp = txt;
                    WhoScoredPlayerStatsOffensiveDto playerStats = JsonConvert.DeserializeObject<WhoScoredPlayerStatsOffensiveDto>(txt);
                    var test = playerStats;
                }

                var summaryStats = e.Response.Url.Contains("subcategory==summary");
                if (summaryStats)
                {
                    var txt = await e.Response.TextAsync();
                    var textderp = txt;
                    WhoScoredPlayerStatsSummaryDto playerStats = JsonConvert.DeserializeObject<WhoScoredPlayerStatsSummaryDto>(txt);
                    var test = playerStats;
                }

                var passingStats = e.Response.Url.Contains("subcategory=passing");
                if (passingStats)
                {
                    var txt = await e.Response.TextAsync();
                    var textderp = txt;
                    WhoScoredPlayerStatsPassingDto playerStats = JsonConvert.DeserializeObject<WhoScoredPlayerStatsPassingDto>(txt);
                    var test = playerStats;
                }


                if (e.Response.Url.Contains(".json"))
                {
                    var txt = await e.Response.TextAsync();
                    var textderp = txt;
                }
            };



            // var dirtyJsonString = WhoScoredJson();
            //var perp = Uri.UnescapeDataString(dirtyJsonString);




            // dynamic result = JsonConvert.DeserializeObject(perp);













            //var headers = new Dictionary<string, string>()
            //{
            //    ["Accept"] = "*/*",
            //    ["Accept-Encoding"] = "gzip, deflate, br",
            //    ["Accept-Language"] = "en-US,en;q=0.9",
            //    ["Content-Type"] = "application/x-www-form-urlencoded",
            //    ["Referer"] = $"{leaguePage}",
            //    ["authorization"] = $"Bearer {bearerToken}",
            //    ["Origin"] = "https://www.xscores.com",
            //    ["Sec-Fetch-Dest"] = "empty",
            //    ["Sec-Fetch-Mode"] = "cors",
            //    ["Sec-Fetch-Site"] = "same-site",
            //};


            //await page.SetRequestInterceptionAsync(true);

            //page.Request += async (sender, e) => await e.Request.ContinueAsync(new Payload
            //{
            //    Method = HttpMethod.Get,
            //    //Headers = e.Request.Headers,
            //    Headers = headers
            //});


        }

        //public async Task GrabMatchCentreWhoScoredStats(string leagueId)
        //{
        //    string[] args = new string[]
        //                     { "--no-sandbox",
        //                     "--disable-setuid-sandbox",
        //                     "--disable-infobars",
        //                     //"--single-process",
        //                     "--window-position=0,0",
        //                     "--ignore-certifcate-errors",
        //                     "--ignore-certifcate-errors-spki-list",
        //                     @"--user-agent=""Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/96.0.4664.55 Safari/537.36"""}; //poss randomize this between accounts to avoid detection 

        //    var browser = await Puppeteer.LaunchAsync(new LaunchOptions
        //    {
        //        Headless = false,
        //        Args = args,
        //        ExecutablePath = "local-chrome\\chrome.exe",

        //        // UserDataDir = "whoscored\\user-data",
        //    });

        //    //var matchUrl = "https://www.whoscored.com/Matches/1549887/Live/England-Premier-League-2021-2022-Everton-Chelsea";

        //    var headToHeadTeamStatsUrl = "https://www.whoscored.com/Matches/1549887/TeamStatistics/England-Premier-League-2021-2022-Everton-Chelsea";

        //    var page = await browser.NewPageAsync();
        //    await page.SetRequestInterceptionAsync(true);

        //    page.Response += OnPageResponse;
        //    page.Request += OnPageRequest;

        //    await page.GoToAsync(headToHeadTeamStatsUrl, new NavigationOptions { WaitUntil = new WaitUntilNavigation[] { WaitUntilNavigation.Networkidle2 } });

        //    var content = await page.GetContentAsync();
        //    HtmlDocument html = new HtmlDocument();
        //    html.LoadHtml(content);
        //    //*[@id="layout-wrapper"]/div[3]/script[2]/text()
        //    var scriptText = html.DocumentNode.SelectSingleNode("//*[@id='layout-wrapper']/div[3]/script[2]/text()");
        //    var jsonString = scriptText.InnerText.Split("=")[1];
        //    var cleanedTxt = Regex.Unescape(jsonString.Trim('"').Split(';')[0]);
        //    // WhoScoredMatchCenterResponseDto matchStats = JsonConvert.DeserializeObject<WhoScoredMatchCenterResponseDto>(cleanedTxt);

        //    WhoScoredHeadToHeadTeamStatsResponseDto headToHeadTeamStats = JsonConvert.DeserializeObject<WhoScoredHeadToHeadTeamStatsResponseDto>(cleanedTxt);

        //    var derp = headToHeadTeamStats;

        //    //var cookies = await page.GetCookiesAsync();
        //    ////CookieParam[] cookies = JsonConvert.DeserializeObject<CookieParam[]>(File.ReadAllText(cookiePath));







        //    //var defensivePlayerStatseUrl = @$"https://www.whoscored.com/StatisticsFeed/1/GetMatchCentrePlayerStatistics?category=defensive&subcategory=all&statsAccumulationType=0&isCurrent=true&playerId=&teamIds=31&matchId={matchStats.MatchId}&stageId=&tournamentOptions=&sortBy=&sortAscending=&age=&ageComparisonType=&appearances=&appearancesComparisonType=&field=&nationality=&positionOptions=&timeOfTheGameEnd=&timeOfTheGameStart=&isMinApp=&page=&includeZeroValues=&numberOfPlayersToPick=";




        //    // var headers = new Dictionary<string, string>()
        //    // {
        //    //     ["Accept"] = "application/json, text/javascript, */*; q=0.01",
        //    //     ["Accept-Encoding"] = "gzip, deflate, br",
        //    //     ["Accept-Language"] = "en-US,en;q=0.9",
        //    //     ["User-Agent"] = "Mozilla/5.0(Windows NT 10.0; Win64; x64) AppleWebKit/537.36(KHTML, like Gecko) Chrome/81.0.4044.122 Safari/537.36",
        //    //     ["X-Requested-With"] = "XMLHttpRequest",
        //    //     ["Referer"] = "https://www.whoscored.com/Matches/1549887/LiveStatistics/England-Premier-League-2021-2022-Everton-Chelsea",

        //    //     ["Model-last-Mode"] = ModelLastModeHeader,
        //    //     ["Sec-Fetch-Dest"] = "empty",
        //    //     ["Sec-Fetch-Mode"] = "cors",
        //    //     ["Sec-Fetch-Site"] = "same-origin",
        //    //     ["Connection"] = "keep-alive",
        //    //     ["Host"] = "www.whoscored.com",

        //    //     //["Accept-Encoding"] = "gzip, deflate, br",
        //    //     //["Accept-Language"] = "en-US,en;q=0.9",
        //    //     //["Content-Type"] = "application/x-www-form-urlencoded",
        //    //     //["Referer"] = $"{leaguePage}",
        //    //     //["authorization"] = $"Bearer {bearerToken}",
        //    //     //["Origin"] = "https://www.xscores.com",

        //    // };

        //    //// await page.SetRequestInterceptionAsync(true);
        //    // page.Request += async (sender, e) => await e.Request.ContinueAsync(new Payload
        //    // {
        //    //     Method = HttpMethod.Get,
        //    //     Headers = headers,
        //    // });

        //    //await page.SetCookieAsync(cookies);


        //    //await page.GoToAsync(defensivePlayerStatseUrl);
        //    //var playerContent = await page.GetContentAsync();
        //    //playerContent = Regex.Replace(playerContent, "<.*?>", String.Empty);
        //    //var jsonResponse = JsonConvert.DeserializeObject<dynamic>(content);
        //    //WhoScoredPlayerStatsDefensiveDto playerStats = JsonConvert.DeserializeObject<WhoScoredPlayerStatsDefensiveDto>(jsonResponse);



        //    //var offensivePlayerStatseUrl = $"https://www.whoscored.com/StatisticsFeed/1/GetMatchCentrePlayerStatistics?category=offensive&subcategory=all&statsAccumulationType=0&isCurrent=true&playerId=&teamIds=31&matchId={matchStats.MatchId}&stageId=&tournamentOptions=&sortBy=&sortAscending=&age=&ageComparisonType=&appearances=&appearancesComparisonType=&field=&nationality=&positionOptions=&timeOfTheGameEnd=&timeOfTheGameStart=&isMinApp=&page=&includeZeroValues=&numberOfPlayersToPick=";
        //    //var passingPlayerStatseUrl = $"https://www.whoscored.com/StatisticsFeed/1/GetMatchCentrePlayerStatistics?category=passing&subcategory=all&statsAccumulationType=0&isCurrent=true&playerId=&teamIds=31&matchId={matchStats.MatchId}&stageId=&tournamentOptions=&sortBy=&sortAscending=&age=&ageComparisonType=&appearances=&appearancesComparisonType=&field=&nationality=&positionOptions=&timeOfTheGameEnd=&timeOfTheGameStart=&isMinApp=&page=&includeZeroValues=&numberOfPlayersToPick=";


        //    //  var result = await page.GetCookiesAsync();

        //    Thread.Sleep(3432);

        //    //var bearerToken = await page.EvaluateExpressionAsync<string>("access_token");
        //    //var leagueCode = await page.EvaluateExpressionAsync<string>("options.loadedLeagueCode");



        //    //page.Request += async (sender, e) => await e.Request.ContinueAsync(new Payload
        //    //{
        //    //    Method = HttpMethod.Get,
        //    //    Headers = headers,
        //    //    PostData = requestDataJson
        //    //});

        //    //await page.GoToAsync("https://groceries.asda.com/api/v3/slot/view");
        //    //var content = await page.GetContentAsync();
        //    //content = Regex.Replace(content, "<.*?>", String.Empty);
        //    //var jsonResponse = JsonConvert.DeserializeObject<dynamic>(content);




        //    //await page.SetRequestInterceptionAsync(true);




        //    //var link = await page.XPathAsync($"//*[@id='sub-sub-navigation']/ul/li[2]/a");
        //    //await link[0].ClickAsync();

        //    page.Response += async (object sender, ResponseCreatedEventArgs e) =>
        //    {
        //        var defensiveStats = e.Response.Url.Contains("GetMatchCentrePlayerStatistics?category=defensive");
        //        if (defensiveStats)
        //        {
        //            var txt = await e.Response.TextAsync();
        //            var textderp = txt;
        //            WhoScoredPlayerStatsDefensiveDto playerStats = JsonConvert.DeserializeObject<WhoScoredPlayerStatsDefensiveDto>(txt);
        //            var test = playerStats;
        //        }

        //        var attackStats = e.Response.Url.Contains("GetMatchCentrePlayerStatistics?category=offensive");
        //        if (attackStats)
        //        {
        //            var txt = await e.Response.TextAsync();
        //            var textderp = txt;
        //            WhoScoredPlayerStatsOffensiveDto playerStats = JsonConvert.DeserializeObject<WhoScoredPlayerStatsOffensiveDto>(txt);
        //            var test = playerStats;
        //        }

        //        var summaryStats = e.Response.Url.Contains("GetMatchCentrePlayerStatistics?category=summary");
        //        if (summaryStats)
        //        {
        //            var txt = await e.Response.TextAsync();
        //            var textderp = txt;
        //            WhoScoredPlayerStatsSummaryDto playerStats = JsonConvert.DeserializeObject<WhoScoredPlayerStatsSummaryDto>(txt);
        //            var test = playerStats;
        //        }

        //        var passingStats = e.Response.Url.Contains("GetMatchCentrePlayerStatistics?category=passing");
        //        if (passingStats)
        //        {
        //            var txt = await e.Response.TextAsync();
        //            var textderp = txt;
        //            WhoScoredPlayerStatsPassingDto playerStats = JsonConvert.DeserializeObject<WhoScoredPlayerStatsPassingDto>(txt);
        //            var test = playerStats;
        //        }


        //        //    if (e.Response.Url.Contains(".json"))
        //        //{
        //        //    var txt = await e.Response.TextAsync();
        //        //    var textderp = txt;
        //        //}
        //    };



        //    // var dirtyJsonString = WhoScoredJson();
        //    //var perp = Uri.UnescapeDataString(dirtyJsonString);




        //    // dynamic result = JsonConvert.DeserializeObject(perp);













        //    //var headers = new Dictionary<string, string>()
        //    //{
        //    //    ["Accept"] = "*/*",
        //    //    ["Accept-Encoding"] = "gzip, deflate, br",
        //    //    ["Accept-Language"] = "en-US,en;q=0.9",
        //    //    ["Content-Type"] = "application/x-www-form-urlencoded",
        //    //    ["Referer"] = $"{leaguePage}",
        //    //    ["authorization"] = $"Bearer {bearerToken}",
        //    //    ["Origin"] = "https://www.xscores.com",
        //    //    ["Sec-Fetch-Dest"] = "empty",
        //    //    ["Sec-Fetch-Mode"] = "cors",
        //    //    ["Sec-Fetch-Site"] = "same-site",
        //    //};


        //    //await page.SetRequestInterceptionAsync(true);

        //    //page.Request += async (sender, e) => await e.Request.ContinueAsync(new Payload
        //    //{
        //    //    Method = HttpMethod.Get,
        //    //    //Headers = e.Request.Headers,
        //    //    Headers = headers
        //    //});


        //}

        public void OnPageResponse(object sender, ResponseCreatedEventArgs ResponseEvent)
        {
            //var headerExists = ResponseEvent.Response.Headers.Any(x => x.Key == "Model-last-Mode");
            var defensiveStats = ResponseEvent.Response.Url.Contains("GetMatchCentrePlayerStatistics?category=defensive");
            if (defensiveStats)
            {
                var derp = ResponseEvent.Response;
                

                var derpp = derp.TextAsync();
                var perp = derp;
                //var jsonResponse = JsonConvert.DeserializeObject<dynamic>(content);
                //WhoScoredPlayerStatsDefensiveDto playerStats = JsonConvert.DeserializeObject<WhoScoredPlayerStatsDefensiveDto>(jsonResponse);

                //ModelLastModeHeader = ResponseEvent.Response.Headers.Where(x => x.Key == "Model-last-Mode").Select(x => x.Value).FirstOrDefault();
            }



        System.Diagnostics.Debug.WriteLine($"{ResponseEvent.Response.Url}");
        }

        public  async void OnPageRequest(object sender, RequestEventArgs RequestEvent)
        {
            if (RequestEvent.Request.ResourceType == ResourceType.Xhr)
            {
                //Do something
                Console.WriteLine(RequestEvent.Request.Headers);
                System.Diagnostics.Debug.WriteLine($"{RequestEvent.Request.Headers.ToString()}");

                var headerExists = RequestEvent.Request.Headers.Any(x => x.Key == "Model-last-Mode");
                if (headerExists)
                {
                    ModelLastModeHeader = RequestEvent.Request.Headers.Where(x => x.Key == "Model-last-Mode").Select(x => x.Value).FirstOrDefault();
                }
            }

             await RequestEvent.Request.ContinueAsync();
        }

        //public async Task GrabHistoricWhoScoredStats(string leagueId)
        //{
        //    var json = WhoScoredJson();
        //    WhoScoredMatchResponseDto matchStats = JsonConvert.DeserializeObject<WhoScoredMatchResponseDto>(json);

        //    var derp = matchStats;

        //}


        public WhoScoredHeadToHeadTeamStatsDto SetWhoScoredGoalMissTypeStats(WhoScoredHeadToHeadTeamStatsResponseDto headToHeadTeamStatsResponse, WhoScoredHeadToHeadTeamStatsDto existingStats)
        {

            //Corner
            if (headToHeadTeamStatsResponse.HomeGoalTypeStat[0].Where(x => (string)x[0] == "goal" && (string)x[1] == "corner" && (string)x[2] == "header").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.HomeGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "goal" && (string)x[1] == "corner" && (string)x[2] == "header").ToList().Skip(3).Take(1).First();
                existingStats.Team1NoCornerHeaderGoals = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team1NoCornerHeaderGoals = 0;
            }

            if (headToHeadTeamStatsResponse.HomeGoalTypeStat[0].Where(x => (string)x[0] == "goal" && (string)x[1] == "corner" && (string)x[2] == "rightfoot").Any())
            {
            var value = (JArray)headToHeadTeamStatsResponse.HomeGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "goal" && (string)x[1] == "corner" && (string)x[2] == "rightfoot").ToList().Skip(3).Take(1).First();
            existingStats.Team1NoCornerRightFootGoals = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team1NoCornerRightFootGoals = 0;
            }

            if (headToHeadTeamStatsResponse.HomeGoalTypeStat[0].Where(x => (string)x[0] == "goal" && (string)x[1] == "corner" && (string)x[2] == "leftfoot").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.HomeGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "goal" && (string)x[1] == "corner" && (string)x[2] == "leftfoot").ToList().Skip(3).Take(1).First();
            existingStats.Team1NoCornerLeftFootGoals = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team1NoCornerLeftFootGoals = 0;
            }

            if (headToHeadTeamStatsResponse.HomeGoalTypeStat[0].Where(x => (string)x[0] == "goal" && (string)x[1] == "corner" && (string)x[2] == "otherbodypart").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.HomeGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "goal" && (string)x[1] == "corner" && (string)x[2] == "otherbodypart").ToList().Skip(3).Take(1).First();
                existingStats.Team1NoCornerOtherBodyPartGoals = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team1NoCornerOtherBodyPartGoals = 0;
            }

            existingStats.Team1NoCornerGoals = existingStats.Team1NoCornerHeaderGoals + existingStats.Team1NoCornerRightFootGoals + existingStats.Team1NoCornerLeftFootGoals + existingStats.Team1NoCornerOtherBodyPartGoals;

            //Crossed Free Kick
            if (headToHeadTeamStatsResponse.HomeGoalTypeStat[0].Where(x => (string)x[0] == "goal" && (string)x[1] == "crossedfreekick" && (string)x[2] == "header").Any())
            {
            var value = (JArray)headToHeadTeamStatsResponse.HomeGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "goal" && (string)x[1] == "crossedfreekick" && (string)x[2] == "header").ToList().Skip(3).Take(1).First();
            existingStats.Team1NoCrossedFreeKickHeaderGoals = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team1NoCrossedFreeKickHeaderGoals = 0;
            }

            if (headToHeadTeamStatsResponse.HomeGoalTypeStat[0].Where(x => (string)x[0] == "goal" && (string)x[1] == "crossedfreekick" && (string)x[2] == "rightfoot").Any())
            {
            var value = (JArray)headToHeadTeamStatsResponse.HomeGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "goal" && (string)x[1] == "crossedfreekick" && (string)x[2] == "rightfoot").ToList().Skip(3).Take(1).First();
            existingStats.Team1NoCrossedFreeKickRightFootGoals = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team1NoCrossedFreeKickRightFootGoals = 0;
            }

            if (headToHeadTeamStatsResponse.HomeGoalTypeStat[0].Where(x => (string)x[0] == "goal" && (string)x[1] == "crossedfreekick" && (string)x[2] == "leftfoot").Any())
            {
            var value = (JArray)headToHeadTeamStatsResponse.HomeGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "goal" && (string)x[1] == "crossedfreekick" && (string)x[2] == "leftfoot").ToList().Skip(3).Take(1).First();
            existingStats.Team1NoCrossedFreeKickLeftFootGoals = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team1NoCrossedFreeKickLeftFootGoals = 0;
            }

            if (headToHeadTeamStatsResponse.HomeGoalTypeStat[0].Where(x => (string)x[0] == "goal" && (string)x[1] == "crossedfreekick" && (string)x[2] == "otherbodypart").Any())
            {
            var value = (JArray)headToHeadTeamStatsResponse.HomeGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "goal" && (string)x[1] == "crossedfreekick" && (string)x[2] == "otherbodypart").ToList().Skip(3).Take(1).First();
            existingStats.Team1NoCrossedFreeKickOtherBodyPartGoals = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team1NoCrossedFreeKickOtherBodyPartGoals = 0;
            }

            existingStats.Team1NoCrossedFreeKickGoals = existingStats.Team1NoCrossedFreeKickHeaderGoals + existingStats.Team1NoCrossedFreeKickRightFootGoals + existingStats.Team1NoCrossedFreeKickLeftFootGoals + existingStats.Team1NoCrossedFreeKickOtherBodyPartGoals;

            //Direct Free Kick

            if (headToHeadTeamStatsResponse.HomeGoalTypeStat[0].Where(x => (string)x[0] == "goal" && (string)x[1] == "directfreekick" && (string)x[2] == "header").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.HomeGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "goal" && (string)x[1] == "directfreekick" && (string)x[2] == "header").ToList().Skip(3).Take(1).First();
                existingStats.Team1NoDirectFreeKickHeaderGoals = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team1NoDirectFreeKickHeaderGoals = 0;
            }

            if (headToHeadTeamStatsResponse.HomeGoalTypeStat[0].Where(x => (string)x[0] == "goal" && (string)x[1] == "directfreekick" && (string)x[2] == "rightfoot").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.HomeGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "goal" && (string)x[1] == "directfreekick" && (string)x[2] == "rightfoot").ToList().Skip(3).Take(1).First();
                existingStats.Team1NoDirectFreeKickRightFootGoals = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team1NoDirectFreeKickRightFootGoals = 0;
            }

            if (headToHeadTeamStatsResponse.HomeGoalTypeStat[0].Where(x => (string)x[0] == "goal" && (string)x[1] == "directfreekick" && (string)x[2] == "leftfoot").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.HomeGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "goal" && (string)x[1] == "directfreekick" && (string)x[2] == "leftfoot").ToList().Skip(3).Take(1).First();
                existingStats.Team1NoDirectFreeKickLeftFootGoals = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team1NoDirectFreeKickLeftFootGoals = 0;
            }

            if (headToHeadTeamStatsResponse.HomeGoalTypeStat[0].Where(x => (string)x[0] == "goal" && (string)x[1] == "directfreekick" && (string)x[2] == "otherbodypart").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.HomeGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "goal" && (string)x[1] == "directfreekick" && (string)x[2] == "otherbodypart").ToList().Skip(3).Take(1).First();
                existingStats.Team1NoDirectFreeKickOtherBodyPartGoals = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team1NoDirectFreeKickOtherBodyPartGoals = 0;
            }

            existingStats.Team1NoDirectFreeKickGoals = existingStats.Team1NoDirectFreeKickHeaderGoals + existingStats.Team1NoDirectFreeKickRightFootGoals + existingStats.Team1NoDirectFreeKickLeftFootGoals + existingStats.Team1NoDirectFreeKickOtherBodyPartGoals;

            //Open Play

            if (headToHeadTeamStatsResponse.HomeGoalTypeStat[0].Where(x => (string)x[0] == "goal" && (string)x[1] == "openplay" && (string)x[2] == "header").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.HomeGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "goal" && (string)x[1] == "openplay" && (string)x[2] == "header").ToList().Skip(3).Take(1).First();
                existingStats.Team1NoOpenPlayHeaderGoals = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team1NoOpenPlayHeaderGoals = 0;
            }

            if (headToHeadTeamStatsResponse.HomeGoalTypeStat[0].Where(x => (string)x[0] == "goal" && (string)x[1] == "openplay" && (string)x[2] == "rightfoot").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.HomeGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "goal" && (string)x[1] == "openplay" && (string)x[2] == "rightfoot").ToList().Skip(3).Take(1).First();
                existingStats.Team1NoOpenPlayRightFootGoals = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team1NoOpenPlayRightFootGoals = 0;
            }

            if (headToHeadTeamStatsResponse.HomeGoalTypeStat[0].Where(x => (string)x[0] == "goal" && (string)x[1] == "openplay" && (string)x[2] == "leftfoot").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.HomeGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "goal" && (string)x[1] == "openplay" && (string)x[2] == "leftfoot").ToList().Skip(3).Take(1).First();
                existingStats.Team1NoOpenPlayLeftFootGoals = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team1NoOpenPlayLeftFootGoals = 0;
            }

            if (headToHeadTeamStatsResponse.HomeGoalTypeStat[0].Where(x => (string)x[0] == "goal" && (string)x[1] == "openplay" && (string)x[2] == "otherbodypart").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.HomeGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "goal" && (string)x[1] == "openplay" && (string)x[2] == "otherbodypart").ToList().Skip(3).Take(1).First();
                existingStats.Team1NoOpenPlayOtherBodyPartGoals = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team1NoOpenPlayOtherBodyPartGoals = 0;
            }

            existingStats.Team1NoOpenPlayGoals = existingStats.Team1NoOpenPlayHeaderGoals + existingStats.Team1NoOpenPlayRightFootGoals + existingStats.Team1NoOpenPlayLeftFootGoals + existingStats.Team1NoOpenPlayOtherBodyPartGoals;


            //Penalty

            if (headToHeadTeamStatsResponse.HomeGoalTypeStat[0].Where(x => (string)x[0] == "goal" && (string)x[1] == "penalty" && (string)x[2] == "header").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.HomeGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "goal" && (string)x[1] == "penalty" && (string)x[2] == "header").ToList().Skip(3).Take(1).First();
                existingStats.Team1NoPenaltyHeaderGoals = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team1NoPenaltyHeaderGoals = 0;
            }

            if (headToHeadTeamStatsResponse.HomeGoalTypeStat[0].Where(x => (string)x[0] == "goal" && (string)x[1] == "penalty" && (string)x[2] == "rightfoot").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.HomeGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "goal" && (string)x[1] == "penalty" && (string)x[2] == "rightfoot").ToList().Skip(3).Take(1).First();
                existingStats.Team1NoPenaltyRightFootGoals = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team1NoPenaltyRightFootGoals = 0;
            }

            if (headToHeadTeamStatsResponse.HomeGoalTypeStat[0].Where(x => (string)x[0] == "goal" && (string)x[1] == "penalty" && (string)x[2] == "leftfoot").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.HomeGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "goal" && (string)x[1] == "penalty" && (string)x[2] == "leftfoot").ToList().Skip(3).Take(1).First();
                existingStats.Team1NoPenaltyLeftFootGoals = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team1NoPenaltyLeftFootGoals = 0;
            }

            if (headToHeadTeamStatsResponse.HomeGoalTypeStat[0].Where(x => (string)x[0] == "goal" && (string)x[1] == "penalty" && (string)x[2] == "otherbodypart").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.HomeGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "goal" && (string)x[1] == "penalty" && (string)x[2] == "otherbodypart").ToList().Skip(3).Take(1).First();
                existingStats.Team1NoPenaltyOtherBodyPartGoals = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team1NoPenaltyOtherBodyPartGoals = 0;
            }

            existingStats.Team1NoPenaltyGoals = existingStats.Team1NoPenaltyHeaderGoals + existingStats.Team1NoPenaltyRightFootGoals + existingStats.Team1NoPenaltyLeftFootGoals + existingStats.Team1NoPenaltyOtherBodyPartGoals;


            //Misses

            //Corner
            if (headToHeadTeamStatsResponse.HomeGoalTypeStat[0].Where(x => (string)x[0] == "miss" && (string)x[1] == "corner" && (string)x[2] == "header").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.HomeGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "miss" && (string)x[1] == "corner" && (string)x[2] == "header").ToList().Skip(3).Take(1).First();
                existingStats.Team1NoCornerHeaderMisses = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team1NoCornerHeaderMisses = 0;
            }

            if (headToHeadTeamStatsResponse.HomeGoalTypeStat[0].Where(x => (string)x[0] == "miss" && (string)x[1] == "corner" && (string)x[2] == "rightfoot").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.HomeGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "miss" && (string)x[1] == "corner" && (string)x[2] == "rightfoot").ToList().Skip(3).Take(1).First();
                existingStats.Team1NoCornerRightFootMisses = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team1NoCornerRightFootMisses = 0;
            }

            if (headToHeadTeamStatsResponse.HomeGoalTypeStat[0].Where(x => (string)x[0] == "miss" && (string)x[1] == "corner" && (string)x[2] == "leftfoot").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.HomeGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "miss" && (string)x[1] == "corner" && (string)x[2] == "leftfoot").ToList().Skip(3).Take(1).First();
                existingStats.Team1NoCornerLeftFootMisses = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team1NoCornerLeftFootMisses = 0;
            }

            if (headToHeadTeamStatsResponse.HomeGoalTypeStat[0].Where(x => (string)x[0] == "miss" && (string)x[1] == "corner" && (string)x[2] == "otherbodypart").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.HomeGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "miss" && (string)x[1] == "corner" && (string)x[2] == "otherbodypart").ToList().Skip(3).Take(1).First();
                existingStats.Team1NoCornerOtherBodyPartMisses = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team1NoCornerOtherBodyPartMisses = 0;
            }

            existingStats.Team1NoCornerMisses = existingStats.Team1NoCornerHeaderMisses + existingStats.Team1NoCornerRightFootMisses + existingStats.Team1NoCornerLeftFootMisses + existingStats.Team1NoCornerOtherBodyPartMisses;

            //Crossed Free Kick
            if (headToHeadTeamStatsResponse.HomeGoalTypeStat[0].Where(x => (string)x[0] == "miss" && (string)x[1] == "crossedfreekick" && (string)x[2] == "header").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.HomeGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "miss" && (string)x[1] == "crossedfreekick" && (string)x[2] == "header").ToList().Skip(3).Take(1).First();
                existingStats.Team1NoCrossedFreeKickHeaderMisses = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team1NoCrossedFreeKickHeaderMisses = 0;
            }

            if (headToHeadTeamStatsResponse.HomeGoalTypeStat[0].Where(x => (string)x[0] == "miss" && (string)x[1] == "crossedfreekick" && (string)x[2] == "rightfoot").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.HomeGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "miss" && (string)x[1] == "crossedfreekick" && (string)x[2] == "rightfoot").ToList().Skip(3).Take(1).First();
                existingStats.Team1NoCrossedFreeKickRightFootMisses = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team1NoCrossedFreeKickRightFootMisses = 0;
            }

            if (headToHeadTeamStatsResponse.HomeGoalTypeStat[0].Where(x => (string)x[0] == "miss" && (string)x[1] == "crossedfreekick" && (string)x[2] == "leftfoot").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.HomeGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "miss" && (string)x[1] == "crossedfreekick" && (string)x[2] == "leftfoot").ToList().Skip(3).Take(1).First();
                existingStats.Team1NoCrossedFreeKickLeftFootMisses = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team1NoCrossedFreeKickLeftFootMisses = 0;
            }

            if (headToHeadTeamStatsResponse.HomeGoalTypeStat[0].Where(x => (string)x[0] == "miss" && (string)x[1] == "crossedfreekick" && (string)x[2] == "otherbodypart").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.HomeGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "miss" && (string)x[1] == "crossedfreekick" && (string)x[2] == "otherbodypart").ToList().Skip(3).Take(1).First();
                existingStats.Team1NoCrossedFreeKickOtherBodyPartMisses = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team1NoCrossedFreeKickOtherBodyPartMisses = 0;
            }

            existingStats.Team1NoCrossedFreeKickMisses = existingStats.Team1NoCrossedFreeKickHeaderMisses + existingStats.Team1NoCrossedFreeKickRightFootMisses + existingStats.Team1NoCrossedFreeKickLeftFootMisses + existingStats.Team1NoCrossedFreeKickOtherBodyPartMisses;

            //Direct Free Kick

            if (headToHeadTeamStatsResponse.HomeGoalTypeStat[0].Where(x => (string)x[0] == "miss" && (string)x[1] == "directfreekick" && (string)x[2] == "header").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.HomeGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "miss" && (string)x[1] == "directfreekick" && (string)x[2] == "header").ToList().Skip(3).Take(1).First();
                existingStats.Team1NoDirectFreeKickHeaderMisses = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team1NoDirectFreeKickHeaderMisses = 0;
            }

            if (headToHeadTeamStatsResponse.HomeGoalTypeStat[0].Where(x => (string)x[0] == "miss" && (string)x[1] == "directfreekick" && (string)x[2] == "rightfoot").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.HomeGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "miss" && (string)x[1] == "directfreekick" && (string)x[2] == "rightfoot").ToList().Skip(3).Take(1).First();
                existingStats.Team1NoDirectFreeKickRightFootMisses = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team1NoDirectFreeKickRightFootMisses = 0;
            }

            if (headToHeadTeamStatsResponse.HomeGoalTypeStat[0].Where(x => (string)x[0] == "miss" && (string)x[1] == "directfreekick" && (string)x[2] == "leftfoot").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.HomeGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "miss" && (string)x[1] == "directfreekick" && (string)x[2] == "leftfoot").ToList().Skip(3).Take(1).First();
                existingStats.Team1NoDirectFreeKickLeftFootMisses = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team1NoDirectFreeKickLeftFootMisses = 0;
            }

            if (headToHeadTeamStatsResponse.HomeGoalTypeStat[0].Where(x => (string)x[0] == "miss" && (string)x[1] == "directfreekick" && (string)x[2] == "otherbodypart").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.HomeGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "miss" && (string)x[1] == "directfreekick" && (string)x[2] == "otherbodypart").ToList().Skip(3).Take(1).First();
                existingStats.Team1NoDirectFreeKickOtherBodyPartMisses = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team1NoDirectFreeKickOtherBodyPartMisses = 0;
            }

            existingStats.Team1NoDirectFreeKickMisses = existingStats.Team1NoDirectFreeKickHeaderMisses + existingStats.Team1NoDirectFreeKickRightFootMisses + existingStats.Team1NoDirectFreeKickLeftFootMisses + existingStats.Team1NoDirectFreeKickOtherBodyPartMisses;

            //Open Play

            if (headToHeadTeamStatsResponse.HomeGoalTypeStat[0].Where(x => (string)x[0] == "miss" && (string)x[1] == "openplay" && (string)x[2] == "header").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.HomeGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "miss" && (string)x[1] == "openplay" && (string)x[2] == "header").ToList().Skip(3).Take(1).First();
                existingStats.Team1NoOpenPlayHeaderMisses = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team1NoOpenPlayHeaderMisses = 0;
            }

            if (headToHeadTeamStatsResponse.HomeGoalTypeStat[0].Where(x => (string)x[0] == "miss" && (string)x[1] == "openplay" && (string)x[2] == "rightfoot").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.HomeGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "miss" && (string)x[1] == "openplay" && (string)x[2] == "rightfoot").ToList().Skip(3).Take(1).First();
                existingStats.Team1NoOpenPlayRightFootMisses = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team1NoOpenPlayRightFootMisses = 0;
            }

            if (headToHeadTeamStatsResponse.HomeGoalTypeStat[0].Where(x => (string)x[0] == "miss" && (string)x[1] == "openplay" && (string)x[2] == "leftfoot").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.HomeGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "miss" && (string)x[1] == "openplay" && (string)x[2] == "leftfoot").ToList().Skip(3).Take(1).First();
                existingStats.Team1NoOpenPlayLeftFootMisses = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team1NoOpenPlayLeftFootMisses = 0;
            }

            if (headToHeadTeamStatsResponse.HomeGoalTypeStat[0].Where(x => (string)x[0] == "miss" && (string)x[1] == "openplay" && (string)x[2] == "otherbodypart").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.HomeGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "miss" && (string)x[1] == "openplay" && (string)x[2] == "otherbodypart").ToList().Skip(3).Take(1).First();
                existingStats.Team1NoOpenPlayOtherBodyPartMisses = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team1NoOpenPlayOtherBodyPartMisses = 0;
            }

            existingStats.Team1NoOpenPlayMisses = existingStats.Team1NoOpenPlayHeaderMisses + existingStats.Team1NoOpenPlayRightFootMisses + existingStats.Team1NoOpenPlayLeftFootMisses + existingStats.Team1NoOpenPlayOtherBodyPartMisses;


            //Penalty

            if (headToHeadTeamStatsResponse.HomeGoalTypeStat[0].Where(x => (string)x[0] == "miss" && (string)x[1] == "penalty" && (string)x[2] == "header").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.HomeGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "miss" && (string)x[1] == "penalty" && (string)x[2] == "header").ToList().Skip(3).Take(1).First();
                existingStats.Team1NoPenaltyHeaderMisses = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team1NoPenaltyHeaderMisses = 0;
            }

            if (headToHeadTeamStatsResponse.HomeGoalTypeStat[0].Where(x => (string)x[0] == "miss" && (string)x[1] == "penalty" && (string)x[2] == "rightfoot").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.HomeGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "miss" && (string)x[1] == "penalty" && (string)x[2] == "rightfoot").ToList().Skip(3).Take(1).First();
                existingStats.Team1NoPenaltyRightFootMisses = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team1NoPenaltyRightFootMisses = 0;
            }

            if (headToHeadTeamStatsResponse.HomeGoalTypeStat[0].Where(x => (string)x[0] == "miss" && (string)x[1] == "penalty" && (string)x[2] == "leftfoot").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.HomeGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "miss" && (string)x[1] == "penalty" && (string)x[2] == "leftfoot").ToList().Skip(3).Take(1).First();
                existingStats.Team1NoPenaltyLeftFootMisses = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team1NoPenaltyLeftFootMisses = 0;
            }

            if (headToHeadTeamStatsResponse.HomeGoalTypeStat[0].Where(x => (string)x[0] == "miss" && (string)x[1] == "penalty" && (string)x[2] == "otherbodypart").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.HomeGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "miss" && (string)x[1] == "penalty" && (string)x[2] == "otherbodypart").ToList().Skip(3).Take(1).First();
                existingStats.Team1NoPenaltyOtherBodyPartMisses = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team1NoPenaltyOtherBodyPartMisses = 0;
            }

            existingStats.Team1NoPenaltyMisses = existingStats.Team1NoPenaltyHeaderMisses + existingStats.Team1NoPenaltyRightFootMisses + existingStats.Team1NoPenaltyLeftFootMisses + existingStats.Team1NoPenaltyOtherBodyPartMisses;



            //Team2



            //Corner
            if (headToHeadTeamStatsResponse.AwayGoalTypeStat[0].Where(x => (string)x[0] == "goal" && (string)x[1] == "corner" && (string)x[2] == "header").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.AwayGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "goal" && (string)x[1] == "corner" && (string)x[2] == "header").ToList().Skip(3).Take(1).First();
                existingStats.Team2NoCornerHeaderGoals = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team2NoCornerHeaderGoals = 0;
            }

            if (headToHeadTeamStatsResponse.AwayGoalTypeStat[0].Where(x => (string)x[0] == "goal" && (string)x[1] == "corner" && (string)x[2] == "rightfoot").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.AwayGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "goal" && (string)x[1] == "corner" && (string)x[2] == "rightfoot").ToList().Skip(3).Take(1).First();
                existingStats.Team2NoCornerRightFootGoals = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team2NoCornerRightFootGoals = 0;
            }

            if (headToHeadTeamStatsResponse.AwayGoalTypeStat[0].Where(x => (string)x[0] == "goal" && (string)x[1] == "corner" && (string)x[2] == "leftfoot").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.AwayGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "goal" && (string)x[1] == "corner" && (string)x[2] == "leftfoot").ToList().Skip(3).Take(1).First();
                existingStats.Team2NoCornerLeftFootGoals = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team2NoCornerLeftFootGoals = 0;
            }

            if (headToHeadTeamStatsResponse.AwayGoalTypeStat[0].Where(x => (string)x[0] == "goal" && (string)x[1] == "corner" && (string)x[2] == "otherbodypart").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.AwayGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "goal" && (string)x[1] == "corner" && (string)x[2] == "otherbodypart").ToList().Skip(3).Take(1).First();
                existingStats.Team2NoCornerOtherBodyPartGoals = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team2NoCornerOtherBodyPartGoals = 0;
            }

            existingStats.Team2NoCornerGoals = existingStats.Team2NoCornerHeaderGoals + existingStats.Team2NoCornerRightFootGoals + existingStats.Team2NoCornerLeftFootGoals + existingStats.Team2NoCornerOtherBodyPartGoals;

            //Crossed Free Kick
            if (headToHeadTeamStatsResponse.AwayGoalTypeStat[0].Where(x => (string)x[0] == "goal" && (string)x[1] == "crossedfreekick" && (string)x[2] == "header").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.AwayGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "goal" && (string)x[1] == "crossedfreekick" && (string)x[2] == "header").ToList().Skip(3).Take(1).First();
                existingStats.Team2NoCrossedFreeKickHeaderGoals = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team2NoCrossedFreeKickHeaderGoals = 0;
            }

            if (headToHeadTeamStatsResponse.AwayGoalTypeStat[0].Where(x => (string)x[0] == "goal" && (string)x[1] == "crossedfreekick" && (string)x[2] == "rightfoot").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.AwayGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "goal" && (string)x[1] == "crossedfreekick" && (string)x[2] == "rightfoot").ToList().Skip(3).Take(1).First();
                existingStats.Team2NoCrossedFreeKickRightFootGoals = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team2NoCrossedFreeKickRightFootGoals = 0;
            }

            if (headToHeadTeamStatsResponse.AwayGoalTypeStat[0].Where(x => (string)x[0] == "goal" && (string)x[1] == "crossedfreekick" && (string)x[2] == "leftfoot").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.AwayGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "goal" && (string)x[1] == "crossedfreekick" && (string)x[2] == "leftfoot").ToList().Skip(3).Take(1).First();
                existingStats.Team2NoCrossedFreeKickLeftFootGoals = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team2NoCrossedFreeKickLeftFootGoals = 0;
            }

            if (headToHeadTeamStatsResponse.AwayGoalTypeStat[0].Where(x => (string)x[0] == "goal" && (string)x[1] == "crossedfreekick" && (string)x[2] == "otherbodypart").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.AwayGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "goal" && (string)x[1] == "crossedfreekick" && (string)x[2] == "otherbodypart").ToList().Skip(3).Take(1).First();
                existingStats.Team2NoCrossedFreeKickOtherBodyPartGoals = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team2NoCrossedFreeKickOtherBodyPartGoals = 0;
            }

            existingStats.Team2NoCrossedFreeKickGoals = existingStats.Team2NoCrossedFreeKickHeaderGoals + existingStats.Team2NoCrossedFreeKickRightFootGoals + existingStats.Team2NoCrossedFreeKickLeftFootGoals + existingStats.Team2NoCrossedFreeKickOtherBodyPartGoals;

            //Direct Free Kick

            if (headToHeadTeamStatsResponse.AwayGoalTypeStat[0].Where(x => (string)x[0] == "goal" && (string)x[1] == "directfreekick" && (string)x[2] == "header").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.AwayGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "goal" && (string)x[1] == "directfreekick" && (string)x[2] == "header").ToList().Skip(3).Take(1).First();
                existingStats.Team2NoDirectFreeKickHeaderGoals = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team2NoDirectFreeKickHeaderGoals = 0;
            }

            if (headToHeadTeamStatsResponse.AwayGoalTypeStat[0].Where(x => (string)x[0] == "goal" && (string)x[1] == "directfreekick" && (string)x[2] == "rightfoot").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.AwayGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "goal" && (string)x[1] == "directfreekick" && (string)x[2] == "rightfoot").ToList().Skip(3).Take(1).First();
                existingStats.Team2NoDirectFreeKickRightFootGoals = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team2NoDirectFreeKickRightFootGoals = 0;
            }

            if (headToHeadTeamStatsResponse.AwayGoalTypeStat[0].Where(x => (string)x[0] == "goal" && (string)x[1] == "directfreekick" && (string)x[2] == "leftfoot").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.AwayGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "goal" && (string)x[1] == "directfreekick" && (string)x[2] == "leftfoot").ToList().Skip(3).Take(1).First();
                existingStats.Team2NoDirectFreeKickLeftFootGoals = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team2NoDirectFreeKickLeftFootGoals = 0;
            }

            if (headToHeadTeamStatsResponse.AwayGoalTypeStat[0].Where(x => (string)x[0] == "goal" && (string)x[1] == "directfreekick" && (string)x[2] == "otherbodypart").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.AwayGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "goal" && (string)x[1] == "directfreekick" && (string)x[2] == "otherbodypart").ToList().Skip(3).Take(1).First();
                existingStats.Team2NoDirectFreeKickOtherBodyPartGoals = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team2NoDirectFreeKickOtherBodyPartGoals = 0;
            }

            existingStats.Team2NoDirectFreeKickGoals = existingStats.Team2NoDirectFreeKickHeaderGoals + existingStats.Team2NoDirectFreeKickRightFootGoals + existingStats.Team2NoDirectFreeKickLeftFootGoals + existingStats.Team2NoDirectFreeKickOtherBodyPartGoals;

            //Open Play

            if (headToHeadTeamStatsResponse.AwayGoalTypeStat[0].Where(x => (string)x[0] == "goal" && (string)x[1] == "openplay" && (string)x[2] == "header").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.AwayGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "goal" && (string)x[1] == "openplay" && (string)x[2] == "header").ToList().Skip(3).Take(1).First();
                existingStats.Team2NoOpenPlayHeaderGoals = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team2NoOpenPlayHeaderGoals = 0;
            }

            if (headToHeadTeamStatsResponse.AwayGoalTypeStat[0].Where(x => (string)x[0] == "goal" && (string)x[1] == "openplay" && (string)x[2] == "rightfoot").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.AwayGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "goal" && (string)x[1] == "openplay" && (string)x[2] == "rightfoot").ToList().Skip(3).Take(1).First();
                existingStats.Team2NoOpenPlayRightFootGoals = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team2NoOpenPlayRightFootGoals = 0;
            }

            if (headToHeadTeamStatsResponse.AwayGoalTypeStat[0].Where(x => (string)x[0] == "goal" && (string)x[1] == "openplay" && (string)x[2] == "leftfoot").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.AwayGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "goal" && (string)x[1] == "openplay" && (string)x[2] == "leftfoot").ToList().Skip(3).Take(1).First();
                existingStats.Team2NoOpenPlayLeftFootGoals = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team2NoOpenPlayLeftFootGoals = 0;
            }

            if (headToHeadTeamStatsResponse.AwayGoalTypeStat[0].Where(x => (string)x[0] == "goal" && (string)x[1] == "openplay" && (string)x[2] == "otherbodypart").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.AwayGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "goal" && (string)x[1] == "openplay" && (string)x[2] == "otherbodypart").ToList().Skip(3).Take(1).First();
                existingStats.Team2NoOpenPlayOtherBodyPartGoals = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team2NoOpenPlayOtherBodyPartGoals = 0;
            }

            existingStats.Team2NoOpenPlayGoals = existingStats.Team2NoOpenPlayHeaderGoals + existingStats.Team2NoOpenPlayRightFootGoals + existingStats.Team2NoOpenPlayLeftFootGoals + existingStats.Team2NoOpenPlayOtherBodyPartGoals;


            //Penalty

            if (headToHeadTeamStatsResponse.AwayGoalTypeStat[0].Where(x => (string)x[0] == "goal" && (string)x[1] == "penalty" && (string)x[2] == "header").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.AwayGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "goal" && (string)x[1] == "penalty" && (string)x[2] == "header").ToList().Skip(3).Take(1).First();
                existingStats.Team2NoPenaltyHeaderGoals = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team2NoPenaltyHeaderGoals = 0;
            }

            if (headToHeadTeamStatsResponse.AwayGoalTypeStat[0].Where(x => (string)x[0] == "goal" && (string)x[1] == "penalty" && (string)x[2] == "rightfoot").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.AwayGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "goal" && (string)x[1] == "penalty" && (string)x[2] == "rightfoot").ToList().Skip(3).Take(1).First();
                existingStats.Team2NoPenaltyRightFootGoals = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team2NoPenaltyRightFootGoals = 0;
            }

            if (headToHeadTeamStatsResponse.AwayGoalTypeStat[0].Where(x => (string)x[0] == "goal" && (string)x[1] == "penalty" && (string)x[2] == "leftfoot").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.AwayGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "goal" && (string)x[1] == "penalty" && (string)x[2] == "leftfoot").ToList().Skip(3).Take(1).First();
                existingStats.Team2NoPenaltyLeftFootGoals = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team2NoPenaltyLeftFootGoals = 0;
            }

            if (headToHeadTeamStatsResponse.AwayGoalTypeStat[0].Where(x => (string)x[0] == "goal" && (string)x[1] == "penalty" && (string)x[2] == "otherbodypart").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.AwayGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "goal" && (string)x[1] == "penalty" && (string)x[2] == "otherbodypart").ToList().Skip(3).Take(1).First();
                existingStats.Team2NoPenaltyOtherBodyPartGoals = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team2NoPenaltyOtherBodyPartGoals = 0;
            }

            existingStats.Team2NoPenaltyGoals = existingStats.Team2NoPenaltyHeaderGoals + existingStats.Team2NoPenaltyRightFootGoals + existingStats.Team2NoPenaltyLeftFootGoals + existingStats.Team2NoPenaltyOtherBodyPartGoals;


            //Misses

            //Corner
            if (headToHeadTeamStatsResponse.AwayGoalTypeStat[0].Where(x => (string)x[0] == "miss" && (string)x[1] == "corner" && (string)x[2] == "header").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.AwayGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "miss" && (string)x[1] == "corner" && (string)x[2] == "header").ToList().Skip(3).Take(1).First();
                existingStats.Team2NoCornerHeaderMisses = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team2NoCornerHeaderMisses = 0;
            }

            if (headToHeadTeamStatsResponse.AwayGoalTypeStat[0].Where(x => (string)x[0] == "miss" && (string)x[1] == "corner" && (string)x[2] == "rightfoot").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.AwayGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "miss" && (string)x[1] == "corner" && (string)x[2] == "rightfoot").ToList().Skip(3).Take(1).First();
                existingStats.Team2NoCornerRightFootMisses = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team2NoCornerRightFootMisses = 0;
            }

            if (headToHeadTeamStatsResponse.AwayGoalTypeStat[0].Where(x => (string)x[0] == "miss" && (string)x[1] == "corner" && (string)x[2] == "leftfoot").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.AwayGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "miss" && (string)x[1] == "corner" && (string)x[2] == "leftfoot").ToList().Skip(3).Take(1).First();
                existingStats.Team2NoCornerLeftFootMisses = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team2NoCornerLeftFootMisses = 0;
            }

            if (headToHeadTeamStatsResponse.AwayGoalTypeStat[0].Where(x => (string)x[0] == "miss" && (string)x[1] == "corner" && (string)x[2] == "otherbodypart").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.AwayGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "miss" && (string)x[1] == "corner" && (string)x[2] == "otherbodypart").ToList().Skip(3).Take(1).First();
                existingStats.Team2NoCornerOtherBodyPartMisses = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team2NoCornerOtherBodyPartMisses = 0;
            }

            existingStats.Team2NoCornerMisses = existingStats.Team2NoCornerHeaderMisses + existingStats.Team2NoCornerRightFootMisses + existingStats.Team2NoCornerLeftFootMisses + existingStats.Team2NoCornerOtherBodyPartMisses;

            //Crossed Free Kick
            if (headToHeadTeamStatsResponse.AwayGoalTypeStat[0].Where(x => (string)x[0] == "miss" && (string)x[1] == "crossedfreekick" && (string)x[2] == "header").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.AwayGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "miss" && (string)x[1] == "crossedfreekick" && (string)x[2] == "header").ToList().Skip(3).Take(1).First();
                existingStats.Team2NoCrossedFreeKickHeaderMisses = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team2NoCrossedFreeKickHeaderMisses = 0;
            }

            if (headToHeadTeamStatsResponse.AwayGoalTypeStat[0].Where(x => (string)x[0] == "miss" && (string)x[1] == "crossedfreekick" && (string)x[2] == "rightfoot").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.AwayGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "miss" && (string)x[1] == "crossedfreekick" && (string)x[2] == "rightfoot").ToList().Skip(3).Take(1).First();
                existingStats.Team2NoCrossedFreeKickRightFootMisses = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team2NoCrossedFreeKickRightFootMisses = 0;
            }

            if (headToHeadTeamStatsResponse.AwayGoalTypeStat[0].Where(x => (string)x[0] == "miss" && (string)x[1] == "crossedfreekick" && (string)x[2] == "leftfoot").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.AwayGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "miss" && (string)x[1] == "crossedfreekick" && (string)x[2] == "leftfoot").ToList().Skip(3).Take(1).First();
                existingStats.Team2NoCrossedFreeKickLeftFootMisses = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team2NoCrossedFreeKickLeftFootMisses = 0;
            }

            if (headToHeadTeamStatsResponse.AwayGoalTypeStat[0].Where(x => (string)x[0] == "miss" && (string)x[1] == "crossedfreekick" && (string)x[2] == "otherbodypart").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.AwayGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "miss" && (string)x[1] == "crossedfreekick" && (string)x[2] == "otherbodypart").ToList().Skip(3).Take(1).First();
                existingStats.Team2NoCrossedFreeKickOtherBodyPartMisses = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team2NoCrossedFreeKickOtherBodyPartMisses = 0;
            }

            existingStats.Team2NoCrossedFreeKickMisses = existingStats.Team2NoCrossedFreeKickHeaderMisses + existingStats.Team2NoCrossedFreeKickRightFootMisses + existingStats.Team2NoCrossedFreeKickLeftFootMisses + existingStats.Team2NoCrossedFreeKickOtherBodyPartMisses;

            //Direct Free Kick

            if (headToHeadTeamStatsResponse.AwayGoalTypeStat[0].Where(x => (string)x[0] == "miss" && (string)x[1] == "directfreekick" && (string)x[2] == "header").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.AwayGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "miss" && (string)x[1] == "directfreekick" && (string)x[2] == "header").ToList().Skip(3).Take(1).First();
                existingStats.Team2NoDirectFreeKickHeaderMisses = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team2NoDirectFreeKickHeaderMisses = 0;
            }

            if (headToHeadTeamStatsResponse.AwayGoalTypeStat[0].Where(x => (string)x[0] == "miss" && (string)x[1] == "directfreekick" && (string)x[2] == "rightfoot").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.AwayGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "miss" && (string)x[1] == "directfreekick" && (string)x[2] == "rightfoot").ToList().Skip(3).Take(1).First();
                existingStats.Team2NoDirectFreeKickRightFootMisses = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team2NoDirectFreeKickRightFootMisses = 0;
            }

            if (headToHeadTeamStatsResponse.AwayGoalTypeStat[0].Where(x => (string)x[0] == "miss" && (string)x[1] == "directfreekick" && (string)x[2] == "leftfoot").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.AwayGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "miss" && (string)x[1] == "directfreekick" && (string)x[2] == "leftfoot").ToList().Skip(3).Take(1).First();
                existingStats.Team2NoDirectFreeKickLeftFootMisses = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team2NoDirectFreeKickLeftFootMisses = 0;
            }

            if (headToHeadTeamStatsResponse.AwayGoalTypeStat[0].Where(x => (string)x[0] == "miss" && (string)x[1] == "directfreekick" && (string)x[2] == "otherbodypart").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.AwayGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "miss" && (string)x[1] == "directfreekick" && (string)x[2] == "otherbodypart").ToList().Skip(3).Take(1).First();
                existingStats.Team2NoDirectFreeKickOtherBodyPartMisses = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team2NoDirectFreeKickOtherBodyPartMisses = 0;
            }

            existingStats.Team2NoDirectFreeKickMisses = existingStats.Team2NoDirectFreeKickHeaderMisses + existingStats.Team2NoDirectFreeKickRightFootMisses + existingStats.Team2NoDirectFreeKickLeftFootMisses + existingStats.Team2NoDirectFreeKickOtherBodyPartMisses;

            //Open Play

            if (headToHeadTeamStatsResponse.AwayGoalTypeStat[0].Where(x => (string)x[0] == "miss" && (string)x[1] == "openplay" && (string)x[2] == "header").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.AwayGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "miss" && (string)x[1] == "openplay" && (string)x[2] == "header").ToList().Skip(3).Take(1).First();
                existingStats.Team2NoOpenPlayHeaderMisses = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team2NoOpenPlayHeaderMisses = 0;
            }

            if (headToHeadTeamStatsResponse.AwayGoalTypeStat[0].Where(x => (string)x[0] == "miss" && (string)x[1] == "openplay" && (string)x[2] == "rightfoot").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.AwayGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "miss" && (string)x[1] == "openplay" && (string)x[2] == "rightfoot").ToList().Skip(3).Take(1).First();
                existingStats.Team2NoOpenPlayRightFootMisses = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team2NoOpenPlayRightFootMisses = 0;
            }

            if (headToHeadTeamStatsResponse.AwayGoalTypeStat[0].Where(x => (string)x[0] == "miss" && (string)x[1] == "openplay" && (string)x[2] == "leftfoot").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.AwayGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "miss" && (string)x[1] == "openplay" && (string)x[2] == "leftfoot").ToList().Skip(3).Take(1).First();
                existingStats.Team2NoOpenPlayLeftFootMisses = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team2NoOpenPlayLeftFootMisses = 0;
            }

            if (headToHeadTeamStatsResponse.AwayGoalTypeStat[0].Where(x => (string)x[0] == "miss" && (string)x[1] == "openplay" && (string)x[2] == "otherbodypart").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.AwayGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "miss" && (string)x[1] == "openplay" && (string)x[2] == "otherbodypart").ToList().Skip(3).Take(1).First();
                existingStats.Team2NoOpenPlayOtherBodyPartMisses = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team2NoOpenPlayOtherBodyPartMisses = 0;
            }

            existingStats.Team2NoOpenPlayMisses = existingStats.Team2NoOpenPlayHeaderMisses + existingStats.Team2NoOpenPlayRightFootMisses + existingStats.Team2NoOpenPlayLeftFootMisses + existingStats.Team2NoOpenPlayOtherBodyPartMisses;


            //Penalty

            if (headToHeadTeamStatsResponse.AwayGoalTypeStat[0].Where(x => (string)x[0] == "miss" && (string)x[1] == "penalty" && (string)x[2] == "header").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.AwayGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "miss" && (string)x[1] == "penalty" && (string)x[2] == "header").ToList().Skip(3).Take(1).First();
                existingStats.Team2NoPenaltyHeaderMisses = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team2NoPenaltyHeaderMisses = 0;
            }

            if (headToHeadTeamStatsResponse.AwayGoalTypeStat[0].Where(x => (string)x[0] == "miss" && (string)x[1] == "penalty" && (string)x[2] == "rightfoot").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.AwayGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "miss" && (string)x[1] == "penalty" && (string)x[2] == "rightfoot").ToList().Skip(3).Take(1).First();
                existingStats.Team2NoPenaltyRightFootMisses = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team2NoPenaltyRightFootMisses = 0;
            }

            if (headToHeadTeamStatsResponse.AwayGoalTypeStat[0].Where(x => (string)x[0] == "miss" && (string)x[1] == "penalty" && (string)x[2] == "leftfoot").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.AwayGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "miss" && (string)x[1] == "penalty" && (string)x[2] == "leftfoot").ToList().Skip(3).Take(1).First();
                existingStats.Team2NoPenaltyLeftFootMisses = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team2NoPenaltyLeftFootMisses = 0;
            }

            if (headToHeadTeamStatsResponse.AwayGoalTypeStat[0].Where(x => (string)x[0] == "miss" && (string)x[1] == "penalty" && (string)x[2] == "otherbodypart").Any())
            {
                var value = (JArray)headToHeadTeamStatsResponse.AwayGoalTypeStat[0].FirstOrDefault(x => (string)x[0] == "miss" && (string)x[1] == "penalty" && (string)x[2] == "otherbodypart").ToList().Skip(3).Take(1).First();
                existingStats.Team2NoPenaltyOtherBodyPartMisses = value.First().ToObject<int>();
            }
            else
            {
                existingStats.Team2NoPenaltyOtherBodyPartMisses = 0;
            }

            existingStats.Team2NoPenaltyMisses = existingStats.Team2NoPenaltyHeaderMisses + existingStats.Team2NoPenaltyRightFootMisses + existingStats.Team2NoPenaltyLeftFootMisses + existingStats.Team2NoPenaltyOtherBodyPartMisses;








              return existingStats;
        }


        public string WhoScoredJson()
        {
         
            using (StreamReader r = new StreamReader("Assets/whoscored-match.json"))
            {
                string json = r.ReadToEnd();
                return json;
            }
        }



    }
}
