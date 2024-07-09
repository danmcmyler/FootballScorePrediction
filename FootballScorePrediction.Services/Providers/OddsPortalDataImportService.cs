using AutoMapper;
using FootballScorePrediction.Services.Dtos;
using FootballScorePrediction.Services.Dtos.OddsPortal;
using FootballScorePrediction.Services.Dtos.OddsPortal.Responses;
using FootballScorePrediction.Services.Interfaces;
using FootballScorePrediction.Services.Responses;
using HtmlAgilityPack;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using PuppeteerSharp;
using PuppeteerSharp.Input;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace FootballScorePrediction.Services.Providers
{
    public class OddsPortalDataImportService : IOddsPortalDataImportService
    {
        //private readonly IOddsPortalDataRepository _oddsPortalRepository;
        private readonly IMapper _mapper;

        public OddsPortalDataImportService(IMapper mapper
            // , IOddsPortalDataRepository oddsPortalRepository
            )
        {
            _mapper = mapper;
            // _oddsPortalRepository = oddsPortalRepository;
        }

        public async Task<List<string>> GetOddsPortalLiveMatchLinksByLeagueId(string leagueId)
        {
            List<string> links = new List<string>();

            //var existingMatches = _oddsPortalExtendedRepository.GetAll().Where(x => x.LeagueId == leagueId);

            StringBuilder sb = new StringBuilder();
            var random = new Random();

            Random rnd = new Random();

            string[] args = new string[]
                                     { "--no-sandbox",
                         "--disable-setuid-sandbox",
                         "--disable-infobars",
                         "--window-size=1920,1080",
                         "--window-position=0,0",
                         "--ignore-certifcate-errors",
                         "--ignore-certifcate-errors-spki-list",
                         @"--user-agent=""Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/96.0.4664.55 Safari/537.36"""};

            var browser = await Puppeteer.LaunchAsync(new LaunchOptions
            {
                Headless = false,
                Args = args,
                ExecutablePath = "local-chrome\\chrome.exe",
                DefaultViewport = null,
                UserDataDir = "super6\\user-data",
            });


            var page = await browser.NewPageAsync();

            await page.SetExtraHttpHeadersAsync(new Dictionary<string, string>
            {
                ["Referer"] = "https://www.oddsportal.com"
            });

            await page.GoToAsync("https://www.oddsportal.com", new NavigationOptions { WaitUntil = new WaitUntilNavigation[] { WaitUntilNavigation.Networkidle2 } });

            var isLoggedIn = await IsLoggedIn(page);

            if (!isLoggedIn)
            {
                await OddsPortalLogin(page);
            }

            var baseUrl = "https://www.oddsportal.com/football/england/premier-league/";

            if (leagueId == "E0")
                baseUrl = "https://www.oddsportal.com/football/england/premier-league/";
            else if (leagueId == "E1")
                baseUrl = "https://www.oddsportal.com/football/england/championship/";
            else if (leagueId == "E2")
                baseUrl = "https://www.oddsportal.com/football/england/league-one/";
            else if (leagueId == "E3")
                baseUrl = "https://www.oddsportal.com/football/england/league-two/";
            else if (leagueId == "FA")
                baseUrl = "https://www.oddsportal.com/football/england/fa-cup/";
            else if (leagueId == "CL")
                baseUrl = "https://www.oddsportal.com/football/europe/champions-league/";
            else if (leagueId == "EFL")
                baseUrl = "https://www.oddsportal.com/football/england/efl-cup/";
            else if (leagueId == "WC")
                baseUrl = "https://www.oddsportal.com/football/world/world-cup-2022/";
            else
                baseUrl = "https://www.oddsportal.com/football/england/premier-league/";

            Thread.Sleep(rnd.Next(1111, 3333));

            await page.GoToAsync(baseUrl, new NavigationOptions { WaitUntil = new WaitUntilNavigation[] { WaitUntilNavigation.Networkidle2 } });

            Thread.Sleep(rnd.Next(3333, 6666));

            var content = await page.GetContentAsync();
            HtmlDocument html = new HtmlDocument();
            html.LoadHtml(content);
            HtmlNode document = html.DocumentNode;

            List<HtmlNode> linkAnchors = new List<HtmlNode>();

            if (leagueId == "CL") {
                linkAnchors = document.SelectNodes("//a[@href]").Where(x => x.OuterHtml.Contains("/football/europe/champions-league/") && x.InnerHtml.Contains("team-logo")).ToList(); //need tp mod for each league

            }
            else if (leagueId == "EFL")
            {
                linkAnchors = document.SelectNodes("//a[@href]").Where(x => x.OuterHtml.Contains("/football/england/efl-cup/") && x.InnerHtml.Contains("team-logo")).ToList(); //need tp mod for each league
            }
            else {
                linkAnchors = document.SelectNodes("//a[@href]").Where(x => x.OuterHtml.Contains("/football/england/premier-league/") && x.InnerHtml.Contains("team-logo")).ToList(); //need tp mod for each league
            }


            foreach (var linkAnchor in linkAnchors)
            {
                links.Add(linkAnchor.Attributes["href"].Value);
            }

            //List<Tuple<string, string>> seasons = new List<Tuple<string, string>>();

            //foreach (var seasonNode in seasonNodes.Where(x => x.InnerText.Any(char.IsDigit)))
            //{
            //    var name = seasonNode.InnerText;
            //    var url = seasonNode.Attributes["href"].Value;
            //    seasons.Add(new Tuple<string, string?>(name, url));
            //}

            //seasons = seasons.Take(1).ToList();

            //foreach (var season in seasons)
            //{
            //    string seasonUrl = $"{season.Item2}";

            //    List<OddsPortalPaginationPageResponse> pageLinkresponses = new List<OddsPortalPaginationPageResponse>();

            //    OddsPortalPaginationPageResponse data = null;
            //    page.Response += async (sender, e) =>
            //    {
            //        var response = e.Response;

            //        if (response.Url.StartsWith("https://www.oddsportal.com/") && response.Url.Contains("/ajax-sport-country-tournament-archive_/"))
            //        {
            //            var json = await response.TextAsync();
            //            try
            //            {
            //                data = JsonConvert.DeserializeObject<OddsPortalPaginationPageResponse>(json);
            //                if (data != null)
            //                {
            //                    pageLinkresponses.Add(data); // Add to the data list
            //                }
            //            }
            //            catch (Exception ex)
            //            {
            //                Console.WriteLine(ex.Message);
            //            }
            //        }
            //    };

            //   // await page.GoToAsync(seasonUrl, new NavigationOptions { WaitUntil = new WaitUntilNavigation[] { WaitUntilNavigation.Networkidle0 }, Timeout = 600000 });
            //    await page.WaitForTimeoutAsync(1000);  //wait for 1 second


            //    content = await page.GetContentAsync();
            //    html.LoadHtml(content);
            //    document = html.DocumentNode;


            //var noPages = pageLinkresponses.First().d.pagination.pageCount;

            //await page.WaitForSelectorAsync(".pagination", new WaitForSelectorOptions { Timeout = 15000 });


            ////Loop to click on pagination buttons
            //for (int pageNo = 1; pageNo <= noPages; pageNo++)
            //{
            //    Thread.Sleep(rnd.Next(1111, 3333));
            //    content = null;
            //    await page.WaitForSelectorAsync(".pagination", new WaitForSelectorOptions { Timeout = 15000 });
            //    content = await page.GetContentAsync();
            //    html.LoadHtml(content);
            //    document = html.DocumentNode;

            //    string xpathExpression = $"//a[contains(@class, 'pagination-link') and @data-number='{pageNo}']";


            //    try
            //    {
            //        await page.WaitForXPathAsync(xpathExpression, new WaitForSelectorOptions { Timeout = 5000 });
            //        await (await page.XPathAsync(xpathExpression))[0].ClickAsync();
            //    }
            //    catch (Exception ex)
            //    {
            //        var ttt = ex;
            //        Console.WriteLine("Element not found or Timeout waiting for element.");
            //    }


            //    Thread.Sleep(rnd.Next(1111, 3333));

            //    content = await page.GetContentAsync();
            //    html.LoadHtml(content);
            //    document = html.DocumentNode;
            //}









            //foreach (var response in pageLinkresponses)
            //{
            //    links.AddRange(response.d.rows.Select(x => x.url).ToList());
            //}

            //var no = 1;
            //foreach (string link in links)
            //{
            //    System.Diagnostics.Debug.WriteLine($"{no}: Url: {link}");
            //    no++;
            //}



            //}


            await page.CloseAsync();
            await browser.CloseAsync();

            return links.Distinct().ToList();
        }
        public async Task<List<string>> GetOddsPortalMatchLinksByLeagueId(string leagueId)
        {
            List<string> links = new List<string>();

            //var existingMatches = _oddsPortalExtendedRepository.GetAll().Where(x => x.LeagueId == leagueId);

            StringBuilder sb = new StringBuilder();
            var random = new Random();

            Random rnd = new Random();

            string[] args = new string[]
                                     { "--no-sandbox",
                         "--disable-setuid-sandbox",
                         "--disable-infobars",
                         "--window-size=1920,1080",
                         "--window-position=0,0",
                         "--ignore-certifcate-errors",
                         "--ignore-certifcate-errors-spki-list",
                         @"--user-agent=""Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/96.0.4664.55 Safari/537.36"""};

            var browser = await Puppeteer.LaunchAsync(new LaunchOptions
            {
                Headless = false,
                Args = args,
                ExecutablePath = "local-chrome\\chrome.exe",
                DefaultViewport = null,
                UserDataDir = "super6\\user-data",
            });

            var page = await browser.NewPageAsync();

            await page.SetExtraHttpHeadersAsync(new Dictionary<string, string>
            {
                ["Referer"] = "https://www.oddsportal.com"
            });

            await page.GoToAsync("https://www.oddsportal.com", new NavigationOptions { WaitUntil = new WaitUntilNavigation[] { WaitUntilNavigation.Networkidle2 } });

            var isLoggedIn = await IsLoggedIn(page);

            if (!isLoggedIn)
            {
                await OddsPortalLogin(page);
            }

            var baseUrl = "https://www.oddsportal.com/football/england/premier-league/results/";

            if (leagueId == "E0")
                baseUrl = "https://www.oddsportal.com/football/england/premier-league/results/";
            else if (leagueId == "E1")
                baseUrl = "https://www.oddsportal.com/football/england/championship/results/";
            else if (leagueId == "E2")
                baseUrl = "https://www.oddsportal.com/football/england/league-one/results/";
            else if (leagueId == "E3")
                baseUrl = "https://www.oddsportal.com/football/england/league-two/results/";
            else if (leagueId == "FA")
                baseUrl = "https://www.oddsportal.com/football/england/fa-cup/results/";
            else if (leagueId == "CL")
                baseUrl = "https://www.oddsportal.com/football/europe/champions-league/results/";
            else if (leagueId == "EFL")
                baseUrl = "https://www.oddsportal.com/football/england/efl-cup/results/";
            else if (leagueId == "WC")
                baseUrl = "https://www.oddsportal.com/football/world/world-championship-2026/results/";
            else if (leagueId == "EL")
                baseUrl = "https://www.oddsportal.com/football/europe/europa-league/results/";
            else if (leagueId == "BL")
                baseUrl = "https://www.oddsportal.com/football/germany/bundesliga/results/";
            else if (leagueId == "SA")
                baseUrl = "https://www.oddsportal.com/football/italy/serie-a/results/";
            else if (leagueId == "L1")
                baseUrl = "https://www.oddsportal.com/football/france/ligue-1/results/";
            else if (leagueId == "LL")
                baseUrl = "https://www.oddsportal.com/football/spain/laliga/results/";
            else
                baseUrl = "https://www.oddsportal.com/football/england/premier-league/results/";

            Thread.Sleep(rnd.Next(1111, 3333));

            await page.GoToAsync(baseUrl, new NavigationOptions { WaitUntil = new WaitUntilNavigation[] { WaitUntilNavigation.Networkidle2 } });

            var content = await page.GetContentAsync();
            HtmlDocument html = new HtmlDocument();
            html.LoadHtml(content);
            HtmlNode document = html.DocumentNode;

            var seasonNodes = document.SelectNodes("//a[@href]").Where(x => x.OuterHtml.Contains("results") && !x.InnerHtml.Contains("Archived Results"));

            List<Tuple<string, string>> seasons = new List<Tuple<string, string>>();

            foreach (var seasonNode in seasonNodes.Where(x => x.InnerText.Any(char.IsDigit)))
            {
                var name = seasonNode.InnerText;
                var url = seasonNode.Attributes["href"].Value;
                seasons.Add(new Tuple<string, string?>(name, url));
            }

            seasons = seasons.Take(1).ToList();

            foreach (var season in seasons)
            {
                string seasonUrl = $"{season.Item2}";

                List<OddsPortalPaginationPageResponse> pageLinkresponses = new List<OddsPortalPaginationPageResponse>();

                OddsPortalPaginationPageResponse data = null;
                page.Response += async (sender, e) =>
                {
                    var response = e.Response;

                    if (response.Url.StartsWith("https://www.oddsportal.com/") && response.Url.Contains("/ajax-sport-country-tournament-archive_/"))
                    {
                        var json = await response.TextAsync();
                        try
                        {
                            data = JsonConvert.DeserializeObject<OddsPortalPaginationPageResponse>(json);
                            if (data != null)
                            {
                                pageLinkresponses.Add(data); // Add to the data list
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                    }
                };

                await page.GoToAsync(seasonUrl, new NavigationOptions { WaitUntil = new WaitUntilNavigation[] { WaitUntilNavigation.Networkidle0 }, Timeout = 600000 });
                await page.WaitForTimeoutAsync(1000);  //wait for 1 second


                content = await page.GetContentAsync();
                html.LoadHtml(content);
                document = html.DocumentNode;


                var noPages = pageLinkresponses.First().d.pagination.pageCount;

                await page.WaitForSelectorAsync(".pagination", new WaitForSelectorOptions { Timeout = 15000 });


               // Loop to click on pagination buttons
                for (int pageNo = 1; pageNo <= noPages; pageNo++)
                {
                    Thread.Sleep(rnd.Next(1111, 3333));
                    content = null;
                    await page.WaitForSelectorAsync(".pagination", new WaitForSelectorOptions { Timeout = 15000 });
                    content = await page.GetContentAsync();
                    html.LoadHtml(content);
                    document = html.DocumentNode;

                    string xpathExpression = $"//a[contains(@class, 'pagination-link') and @data-number='{pageNo}']";


                    try
                    {
                        await page.WaitForXPathAsync(xpathExpression, new WaitForSelectorOptions { Timeout = 5000 });
                        await (await page.XPathAsync(xpathExpression))[0].ClickAsync();
                    }
                    catch (Exception ex)
                    {
                        var ttt = ex;
                        Console.WriteLine("Element not found or Timeout waiting for element.");
                    }


                    Thread.Sleep(rnd.Next(1111, 3333));

                    content = await page.GetContentAsync();
                    html.LoadHtml(content);
                    document = html.DocumentNode;
                }









                foreach (var response in pageLinkresponses)
                {
                    links.AddRange(response.d.rows.Select(x => x.url).ToList());
                }

                var no = 1;
                foreach (string link in links)
                {
                    System.Diagnostics.Debug.WriteLine($"{no}: Url: {link}");
                    no++;
                }

                // var existingMatchesList = existingMatches.Select(x => x.OddsPortalMatchUrl).ToList(); // Load data into memory



                //var newLinks = links
                //    .Where(link => !existingMatchesList
                //    .Any(existingMatchUrl =>
                //    {
                //        var matchId = existingMatchUrl.TrimEnd('/').Split('/').Last().Split('-').Last();
                //        var linkId = link.TrimEnd('/').Split('/').Last().Split('-').Last();
                //        return matchId == linkId;
                //    }))
                //    .ToList();


            }


            await page.CloseAsync();
            await browser.CloseAsync();

            return links;
        }

        public async Task<OddsPortalMatchDto> ProcessLiveOddsPortalmatchLink(string matchUrl, List<OddsPortalBookMakerDto> bookMakers, string leagueId)
        {
            //string matchId = matchUrl.Split('/').Last().TrimEnd('/');

            string matchId = matchUrl.TrimEnd('/').Substring(matchUrl.LastIndexOf('-') + 1);

            OddsPortalMatchDto match = new OddsPortalMatchDto();

            string[] args = new string[]
                            { "--no-sandbox",
                         "--disable-setuid-sandbox",
                         "--disable-infobars",
                         "--window-size=1920,1080",
                         "--window-position=0,0",
                         "--ignore-certifcate-errors",
                         "--ignore-certifcate-errors-spki-list",
                         @"--user-agent=""Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/96.0.4664.55 Safari/537.36"""};

            var browser = await Puppeteer.LaunchAsync(new LaunchOptions
            {
                Headless = false,
                Args = args,
                ExecutablePath = "local-chrome\\chrome.exe",
                DefaultViewport = null,
                UserDataDir = "super6\\user-data",
            });

            var matchPage = await browser.NewPageAsync();

            try
            {



                // Enable request interception
                await matchPage.SetRequestInterceptionAsync(true);

                matchPage.Request += async (sender, e) =>
                {
                    var request = e.Request;
                    await request.ContinueAsync();
                };


                var responseTasks = new List<Task<Response>>();
                matchPage.Response += async (sender, e) =>
                {
                    var responseTask = Task.FromResult(e.Response);
                    responseTasks.Add(responseTask);
                };



                await matchPage.SetExtraHttpHeadersAsync(new Dictionary<string, string>
                {
                    ["Referer"] = "https://www.oddsportal.com"
                });


                await matchPage.GoToAsync(matchUrl, new NavigationOptions { WaitUntil = new WaitUntilNavigation[] { WaitUntilNavigation.Networkidle2 } });
                ///await matchPage.WaitForNetworkIdleAsync();
                var content = await matchPage.GetContentAsync();
                HtmlDocument html = new HtmlDocument();
                html.LoadHtml(content);
                HtmlNode document = html.DocumentNode;
                document = html.DocumentNode;


                var isLoggedIn = await IsLoggedIn(matchPage);

                if (!isLoggedIn)
                {
                    await OddsPortalLogin(matchPage);
                }



 

                var liNames = new List<string>
                     {  
                        "European Handicap",
                        "Asian Handicap",
                        "1X2",
                        "Both Teams to Score",
                        "Draw No Bet",
                        "Correct Score",
                        "European Handicap",
                        "Over/Under"
                    };

                foreach (var name in liNames)
                {
                    var liHandle = await matchPage.EvaluateFunctionHandleAsync(
                          @"(name) => {
                    const listItems = Array.from(document.querySelectorAll('li'));
                    const liElement = listItems.find(li => li.textContent.includes(name));
                    return liElement;
                    }", name);

                    if (liHandle != null)
                    {
                        await liHandle.EvaluateFunctionAsync("element => element.click()");
                     
                        await WaitForLoadingIndicatorsToDisappear(matchPage);
                        await Task.Delay(new Random().Next(1000, 4000));

                    }
                    else
                    {
                        Console.WriteLine($"Element not found for name: {name}");
                    }
                }


                // Wait for all responses to complete
                await Task.WhenAll(responseTasks);

                // Process the responses or perform other operations
                foreach (var responseTask in responseTasks)
                {
                    var response = await responseTask;
                    //var response = e.Response;
                   // var contentType = response.Headers["content-type"];
                    var contentType = response.Headers.ContainsKey("content-type") ? response.Headers["content-type"] : null;

                    if (contentType != null && contentType.Contains("text/html") && contentType.Contains("charset=UTF-8"))
                    {
                        var responseData = await response.TextAsync();

                        if (responseData.Contains("eventData"))
                        {
                            Match matchHtml = Regex.Match(responseData, @"<Event\s*:data\s*=\s*""(?<json>.*?)""\s*>");

                            if (matchHtml.Success)
                            {
                                string jsonData = matchHtml.Groups["json"].Value;
                                string unescapedData = WebUtility.HtmlDecode(jsonData);

                                match = GetLiveMatchData(unescapedData);

                                //match.SeasonId = "2223";
                                match.LeagueId = leagueId;
                            }
                        }
                    }





                    if (contentType != null && contentType.Equals("application/json"))
                    {
                        var responseData = await response.TextAsync();
                        RootOddsDataStatsResponse root = JsonConvert.DeserializeObject<RootOddsDataStatsResponse>(responseData);

                        try
                        {
                            var jsonData = await response.TextAsync();
                            string unescapedOddsData = WebUtility.HtmlDecode(jsonData);

                            if (root.d != null && root.d.bt == 1) //need to check for eventdata
                            {
                                match.OddsPortalOneTwoOdds = await GetOneTwoStats(unescapedOddsData, bookMakers);
                            }
                            else if (root.d != null && root.d.bt == 13)
                            {
                                match.OddsPortalBothTeamsScoreOdds = await GetBothTeamScoreStats(unescapedOddsData, bookMakers);
                            }
                            else if (root.d != null && root.d.bt == 5)
                            {
                                match.OddsPortalAsianHandicapOdds = await GetAsianHandicapStats(unescapedOddsData, bookMakers);
                            }
                            else if (root.d != null && root.d.bt == 6)
                            {
                                match.OddsPortalDrawNoBetOdds = await GetDrawNoBetStats(unescapedOddsData, bookMakers);
                            }
                            else if (root.d != null && root.d.bt == 8)
                            {
                                match.OddsPortalCorrectScoreOdds = await GetCorrectScoreStats(unescapedOddsData, bookMakers);
                            }
                            else if (root.d != null && root.d.bt == 12)
                            {
                                match.OddsPortalEuropeanHandicapOdds = await GetEuropeanHandicapStats(unescapedOddsData, bookMakers);
                            }
                            else if (root.d != null && root.d.bt == 2)
                            {
                                match.OddsPortalOverUnderOdds = await GetOverUnderStats(unescapedOddsData, bookMakers);
                            }
                        }
                        catch (Exception ex)
                        {
                            var error = ex;
                        }

                    }


                }

                await matchPage.CloseAsync();
                await browser.CloseAsync();

            }


            catch (Exception ex)
            {

                var errror = ex;
                await matchPage.CloseAsync();
                await browser.CloseAsync();
            }

            return match;
        }

        public OddsPortalMatchDto GetLiveMatchData(string eventDataJson)
        {
            OddsPortalMatchDto matchData = new OddsPortalMatchDto();


            string decodedJson = WebUtility.HtmlDecode(WebUtility.HtmlDecode(eventDataJson));
            decodedJson = Uri.UnescapeDataString(decodedJson);
            JObject jObject = JsonConvert.DeserializeObject<JObject>(decodedJson);



            DateTime matchDateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc).AddSeconds(Convert.ToInt64(jObject["eventBody"]["startDate"])).ToLocalTime();

           

                try
                {
                    matchData = new OddsPortalMatchDto();

                        matchData.OddsPortalSiteMatchId = (string)jObject["eventData"]["id"];
                        matchData.Team1Name = (string)jObject["eventData"]["home"];
                        matchData.Team2Name = (string)jObject["eventData"]["away"];

                        matchData.MatchDateTime = matchDateTime;
                        matchData.MatchDate = matchDateTime.Date;

                        //Team1Score = Convert.ToInt32(jObject["eventBody"]["homeResult"]);
                        //Team2Score = Convert.ToInt32(jObject["eventBody"]["awayResult"]);

                        //GoalScore = (string)jObject["eventBody"]["homeResult"] + ":" + (string)jObject["eventBody"]["awayResult"];
                        //MatchFinished = (bool)jObject["eventData"]["isFinished"];
                        //MatchStarted = (bool)jObject["eventData"]["isStarted"];
                        //MatchPostponed = (bool)jObject["eventData"]["isPostponed"];

                        matchData.OddsPortalMatchUrl = (string)jObject["eventBody"]["tabs"]["eventDetail"]["prematch"]["url"];
                        matchData.OddsPortalSiteLeagueId = Convert.ToInt32(jObject["eventData"]["tournamentId"]);

                }
                catch (Exception ex)
                {
                    var test = ex;
                }

    

            //matchData.FullTimeResult = matchData.Team1Score == matchData.Team2Score
            //                                 ? "2" : (matchData.Team1Score > matchData.Team2Score ? "1" : "3");

            return matchData;
        }

        public async Task<OddsPortalMatchDto> ProcessOddsPortalmatchLink(string matchUrl, List<OddsPortalBookMakerDto> bookMakers, string leagueId)
        {
            OddsPortalMatchDto match = new OddsPortalMatchDto();

            string[] args = new string[]
                            { "--no-sandbox",
                         "--disable-setuid-sandbox",
                         "--disable-infobars",
                         "--window-size=1920,1080",
                         "--window-position=0,0",
                         "--ignore-certifcate-errors",
                         "--ignore-certifcate-errors-spki-list",
                         @"--user-agent=""Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/96.0.4664.55 Safari/537.36"""};

            var browser = await Puppeteer.LaunchAsync(new LaunchOptions
            {
                Headless = false,
                Args = args,
                ExecutablePath = "local-chrome\\chrome.exe",
                DefaultViewport = null,
                UserDataDir = "super6\\user-data",
            });

             var matchPage = await browser.NewPageAsync();

            try
            {

                // Declare a ConcurrentQueue to hold the response tasks
                var responseTasks = new ConcurrentQueue<Task<Response>>();

                // Create a semaphore for synchronization
                var semaphore = new SemaphoreSlim(1);


                // Enable request interception
                await matchPage.SetRequestInterceptionAsync(true);

                matchPage.Request += async (sender, e) =>
                {
                    var request = e.Request;
                    await request.ContinueAsync();
                };


                //var responseTasks = new List<Task<Response>>();
                //matchPage.Response += async (sender, e) =>
                //{
                //    var responseTask = Task.FromResult(e.Response);
                //    responseTasks.Add(responseTask);
                //};

                matchPage.Response += async (sender, e) =>
                {
                    var responseTask = Task.FromResult(e.Response);

                    // Acquire the semaphore before modifying the collection
                    await semaphore.WaitAsync();
                    responseTasks.Enqueue(responseTask);
                    semaphore.Release(); // Release the semaphore after modifying the collection
                };



                await matchPage.SetExtraHttpHeadersAsync(new Dictionary<string, string>
                {
                    ["Referer"] = "https://www.oddsportal.com"
                });


                await matchPage.GoToAsync(matchUrl, new NavigationOptions { WaitUntil = new WaitUntilNavigation[] { WaitUntilNavigation.Networkidle2 } });
                //await matchPage.WaitForNetworkIdleAsync();
                var content = await matchPage.GetContentAsync();
                HtmlDocument html = new HtmlDocument();
                html.LoadHtml(content);
                HtmlNode document = html.DocumentNode;
                document = html.DocumentNode;


                var isLoggedIn = await IsLoggedIn(matchPage);

                if (!isLoggedIn)
                {
                    await OddsPortalLogin(matchPage);
                }



                var script = @"() => {
                                    const ulElements = Array.from(document.querySelectorAll('ul'));
                                    const desiredContent = '1X2';
                                    const ulElement = ulElements.find(ul => {
                                    const liElements = Array.from(ul.getElementsByTagName('li'));
                                    return liElements.some(li => li.textContent.trim() === desiredContent);
                                 });
                                     return ulElement !== undefined;
                            }";

                var options = new WaitForSelectorOptions();
                await matchPage.WaitForFunctionAsync(script, options);

                var liNames = new List<string>
                     {
                       
                        "European Handicap",
                        "Asian Handicap",
                        "1X2",
                        "Both Teams to Score",
                        "Draw No Bet",
                        "Correct Score",
                        "European Handicap",
                        "Over/Under"
                    };



                foreach (var tabName in liNames)
                {


                        var liHandle = await matchPage.EvaluateFunctionHandleAsync(
                          @"(tabName) => {
                    const listItems = Array.from(document.querySelectorAll('li'));
                    const liElement = listItems.find(li => li.textContent.includes(tabName));
                    return liElement;
                    }", tabName);

                    if (liHandle != null)
                    {
                        await liHandle.EvaluateFunctionAsync("element => element.click()");

                       await WaitForLoadingIndicatorsToDisappear(matchPage);
                        Thread.Sleep(2000);

                    }
                    else
                    {
                        Console.WriteLine($"Element not found for name: {tabName}");
                    }

                }


                // Wait for all responses to complete
                await Task.WhenAll(responseTasks);

                // Process the responses or perform other operations
                foreach (var responseTask in responseTasks)
                {
                    var response = await responseTask;
                    //var response = e.Response;
                    // var contentType = response.Headers["content-type"];
                    var contentType = response.Headers.ContainsKey("content-type") ? response.Headers["content-type"] : null;

                    if (contentType != null && contentType.Contains("text/html") && contentType.Contains("charset=UTF-8"))
                    {
                        var responseData = await response.TextAsync();

                        if (responseData.Contains("eventData"))
                        {
                            Match matchHtml = Regex.Match(responseData, @"<Event\s*:data\s*=\s*""(?<json>.*?)""\s*>");

                            if (matchHtml.Success)
                            {
                                string jsonData = matchHtml.Groups["json"].Value;
                                string unescapedData = WebUtility.HtmlDecode(jsonData);

                                match = GetMatchData(unescapedData);

                                match.SeasonId = "2324";
                                match.LeagueId = leagueId;
                            }
                        }
                    }


                

                        if (!match.MatchPostponed && contentType != null && contentType.Equals("application/json"))
                        {
                            var responseData = await response.TextAsync();
                            RootOddsDataStatsResponse root = JsonConvert.DeserializeObject<RootOddsDataStatsResponse>(responseData);

                            try
                            {
                                var jsonData = await response.TextAsync();
                                string unescapedOddsData = WebUtility.HtmlDecode(jsonData);

                                if (root.d != null && root.d.bt == 1) //need to check for eventdata
                                {
                                    match.OddsPortalOneTwoOdds = await GetOneTwoStats(unescapedOddsData, bookMakers);
                                }
                                else if (root.d != null && root.d.bt == 13)
                                {
                                    match.OddsPortalBothTeamsScoreOdds = await GetBothTeamScoreStats(unescapedOddsData, bookMakers);
                                }
                                else if (root.d != null && root.d.bt == 5)
                                {
                                    match.OddsPortalAsianHandicapOdds = await GetAsianHandicapStats(unescapedOddsData, bookMakers);
                                }
                                else if (root.d != null && root.d.bt == 6)
                                {
                                    match.OddsPortalDrawNoBetOdds = await GetDrawNoBetStats(unescapedOddsData, bookMakers);
                                }
                                else if (root.d != null && root.d.bt == 8)
                                {
                                    match.OddsPortalCorrectScoreOdds = await GetCorrectScoreStats(unescapedOddsData, bookMakers);
                                }
                                else if (root.d != null && root.d.bt == 12)
                                {
                                    match.OddsPortalEuropeanHandicapOdds = await GetEuropeanHandicapStats(unescapedOddsData, bookMakers);
                                }
                                else if (root.d != null && root.d.bt == 2)
                                {
                                    match.OddsPortalOverUnderOdds = await GetOverUnderStats(unescapedOddsData, bookMakers);
                                }
                            }
                            catch (Exception ex)
                            {
                                var error = ex;
                            }

                        }
                    }



                await matchPage.CloseAsync();
                await browser.CloseAsync();

            }


            catch (Exception ex)
            {

                var errror = ex;
                await matchPage.CloseAsync();
                await browser.CloseAsync();
            }

            return match;
        }

        async Task WaitForLoadingIndicatorsToDisappear(Page page)
        {
            await page.WaitForFunctionAsync(@"() => {
        const loadingIndicators = Array.from(document.querySelectorAll('p > .bg-gray-light.animate-pulse'));
        return loadingIndicators.every(indicator => indicator.style.display === 'none');
    }");
        }


        public OddsPortalMatchDto GetMatchData(string eventDataJson)
        {
            OddsPortalMatchDto matchData = new OddsPortalMatchDto();


            string decodedJson = WebUtility.HtmlDecode(WebUtility.HtmlDecode(eventDataJson));
            decodedJson = Uri.UnescapeDataString(decodedJson);
            JObject jObject = JsonConvert.DeserializeObject<JObject>(decodedJson);



            DateTime matchDateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc).AddSeconds(Convert.ToInt64(jObject["eventBody"]["startDate"])).ToLocalTime();

            if ((matchDateTime - DateTime.Now).TotalDays <= 3)
            {

                try
                {
                    matchData = new OddsPortalMatchDto
                    {
                        OddsPortalSiteMatchId = (string)jObject["eventData"]["id"],
                        Team1Name = (string)jObject["eventData"]["home"],
                        Team2Name = (string)jObject["eventData"]["away"],

                        MatchDateTime = matchDateTime,
                        MatchDate = matchDateTime.Date,

                        Team1Score = Convert.ToInt32(jObject["eventBody"]["homeResult"]),
                        Team2Score = Convert.ToInt32(jObject["eventBody"]["awayResult"]),

                        GoalScore = (string)jObject["eventBody"]["homeResult"] + ":" + (string)jObject["eventBody"]["awayResult"],
                        MatchFinished = (bool)jObject["eventData"]["isFinished"],
                        MatchStarted = (bool)jObject["eventData"]["isStarted"],
                        MatchPostponed = (bool)jObject["eventData"]["isPostponed"],

                        OddsPortalMatchUrl = (string)jObject["eventBody"]["tabs"]["eventDetail"]["prematch"]["url"],
                        OddsPortalSiteLeagueId = Convert.ToInt32(jObject["eventData"]["tournamentId"]),
                    };
                }
                catch (Exception ex)
                {
                    var test = ex;
                }

            }
            else
            {
                return new OddsPortalMatchDto();
            }

            matchData.FullTimeResult = matchData.Team1Score == matchData.Team2Score
                                             ? "2" : (matchData.Team1Score > matchData.Team2Score ? "1" : "3");

            return matchData;
        }

        public List<OddsPortalBookMakerDto> GetBookies(string eventDataJson)
        {
            List<OddsPortalBookMakerDto> bookies = new List<OddsPortalBookMakerDto>();

            string decodedJson = WebUtility.HtmlDecode(WebUtility.HtmlDecode(eventDataJson));
            decodedJson = Uri.UnescapeDataString(decodedJson);
            JObject jObject = JsonConvert.DeserializeObject<JObject>(decodedJson);
            JToken dynamicPropertiesToken = jObject.SelectToken("eventBody.providersNames");

            Dictionary<int, string> dynamicProperties = dynamicPropertiesToken.ToObject<Dictionary<int, string>>();
            bookies = dynamicProperties.Select(property => new OddsPortalBookMakerDto
            {
                OddsPortalBookMakerId = property.Key,
                BookMakerName = property.Value
            }).ToList();

            return bookies;
        }

        public async Task<List<OddsPortalAsianHandicapOddsDto>> GetAsianHandicapStats(string statsJson, List<OddsPortalBookMakerDto> bookMakers)
        {
            var odds = new List<OddsPortalAsianHandicapOddsDto>();
            try
            {
                string decodedJson = Uri.UnescapeDataString(WebUtility.HtmlDecode(WebUtility.HtmlDecode(statsJson)));
                JObject jsonObject = JObject.Parse(decodedJson);
                JObject backData = jsonObject["d"]?["oddsdata"]?["back"] as JObject;

                if (backData == null) return odds;

                foreach (JProperty property in backData.Properties())
                {
                    JObject dynamicPropertyData = property.Value as JObject;

                    if (dynamicPropertyData == null) continue;

                    JObject oddsData = dynamicPropertyData["odds"] as JObject;
                    JObject openingOddsData = dynamicPropertyData["openingOdd"] as JObject;
                    JObject betActiveData = dynamicPropertyData["act"] as JObject;

                    if (oddsData == null) continue;

                    foreach (JProperty handicapProperty in oddsData.Properties())
                    {
                        OddsPortalAsianHandicapOddsDto asianHandicapOdds = new OddsPortalAsianHandicapOddsDto();
                        asianHandicapOdds.Handicap = dynamicPropertyData["handicapValue"].Value<decimal>();

                        var oddsPortalBookie = bookMakers.FirstOrDefault(x => x.OddsPortalBookMakerId.ToString() == handicapProperty.Name);
                        if (oddsPortalBookie == null) continue;

                        asianHandicapOdds.OddsPortalBookMakerId = oddsPortalBookie.OddsPortalBookMakerId;
                        asianHandicapOdds.BookMakerName = oddsPortalBookie.BookMakerName;

                        if (handicapProperty.Value is JArray oddsArray)
                        {
                            asianHandicapOdds.Team1WinOdds = oddsArray[0].Value<double?>();
                            asianHandicapOdds.Team2WinOdds = oddsArray[1].Value<double?>();
                        }
                        else if (handicapProperty.Value is JObject oddsObject)
                        {
                            asianHandicapOdds.Team1WinOdds = oddsObject["0"].Value<double?>();
                            asianHandicapOdds.Team2WinOdds = oddsObject["1"].Value<double?>();
                        }

                        var openingOddsProperty = openingOddsData?.Properties().FirstOrDefault(x => x.Name == handicapProperty.Name);
                        if (openingOddsProperty != null)
                        {
                            if (openingOddsProperty.Value is JArray openingOddsArray)
                            {
                                asianHandicapOdds.Team1WinOpeningOdds = openingOddsArray[0].Value<double?>();
                                asianHandicapOdds.Team2WinOpeningOdds = openingOddsArray[1].Value<double?>();
                            }
                            else if (openingOddsProperty.Value is JObject openingOddsObject)
                            {
                                asianHandicapOdds.Team1WinOpeningOdds = openingOddsObject["0"].Value<double?>();
                                asianHandicapOdds.Team2WinOpeningOdds = openingOddsObject["1"].Value<double?>();
                            }
                        }

                        var activeProperty = betActiveData?.Properties().FirstOrDefault(x => x.Name == handicapProperty.Name);
                        if (activeProperty != null && activeProperty.Value.Type == JTokenType.Boolean)
                        {
                            asianHandicapOdds.OddsActive = (bool)activeProperty.Value;
                        }

                        odds.Add(asianHandicapOdds);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }

            return odds;
        }


        public async Task<List<OddsPortalEuropeanHandicapOddsDto>> GetEuropeanHandicapStats(string statsJson, List<OddsPortalBookMakerDto> bookMakers)
        {
            var odds = new List<OddsPortalEuropeanHandicapOddsDto>();
            try
            {
                string decodedJson = Uri.UnescapeDataString(WebUtility.HtmlDecode(WebUtility.HtmlDecode(statsJson)));
                JObject jsonObject = JObject.Parse(decodedJson);
                JObject backData = jsonObject["d"]?["oddsdata"]?["back"] as JObject;

                if (backData == null) return odds;

                foreach (JProperty property in backData.Properties())
                {
                    JObject dynamicPropertyData = property.Value as JObject;

                    if (dynamicPropertyData == null) continue;

                    JObject oddsData = dynamicPropertyData["odds"] as JObject;
                    JObject openingOddsData = dynamicPropertyData["openingOdd"] as JObject;
                    JObject betActiveData = dynamicPropertyData["act"] as JObject;

                    if (oddsData == null) continue;

                    foreach (JProperty handicapProperty in oddsData.Properties())
                    {
                        OddsPortalEuropeanHandicapOddsDto europeanHandicapOdds = new OddsPortalEuropeanHandicapOddsDto();
                        europeanHandicapOdds.Handicap = dynamicPropertyData["handicapValue"].Value<decimal>();


                        var oddsPortalBookie = bookMakers.FirstOrDefault(x => x.OddsPortalBookMakerId.ToString() == handicapProperty.Name);
                        if (oddsPortalBookie == null) continue;

                        europeanHandicapOdds.OddsPortalBookMakerId = oddsPortalBookie.OddsPortalBookMakerId;
                        europeanHandicapOdds.BookMakerName = oddsPortalBookie.BookMakerName;

                        if (handicapProperty.Value is JArray oddsArray)
                        {
                            europeanHandicapOdds.Team1WinOdds = oddsArray[0].Value<double?>();
                            europeanHandicapOdds.DrawOdds = oddsArray[1].Value<double?>();
                            europeanHandicapOdds.Team2WinOdds = oddsArray[2].Value<double?>();
                        }
                        else if (handicapProperty.Value is JObject oddsObject)
                        {
                            europeanHandicapOdds.Team1WinOdds = oddsObject["0"].Value<double?>();
                            europeanHandicapOdds.DrawOdds = oddsObject["1"].Value<double?>();
                            europeanHandicapOdds.Team2WinOdds = oddsObject["2"].Value<double?>();
                        }

                        var openingOddsProperty = openingOddsData?.Properties().FirstOrDefault(x => x.Name == handicapProperty.Name);
                        if (openingOddsProperty != null)
                        {
                            if (openingOddsProperty.Value is JArray openingOddsArray)
                            {
                                europeanHandicapOdds.Team1WinOpeningOdds = openingOddsArray[0].Value<double?>();
                                europeanHandicapOdds.DrawOpeningOdds = openingOddsArray[1].Value<double?>();
                                europeanHandicapOdds.Team2WinOpeningOdds = openingOddsArray[2].Value<double?>();
                            }
                            else if (openingOddsProperty.Value is JObject openingOddsObject)
                            {
                                europeanHandicapOdds.Team1WinOpeningOdds = openingOddsObject["0"].Value<double?>();
                                europeanHandicapOdds.DrawOpeningOdds = openingOddsObject["1"].Value<double?>();
                                europeanHandicapOdds.Team2WinOpeningOdds = openingOddsObject["2"].Value<double?>();
                            }
                        }

                        var activeProperty = betActiveData?.Properties().FirstOrDefault(x => x.Name == handicapProperty.Name);
                        if (activeProperty != null && activeProperty.Value.Type == JTokenType.Boolean)
                        {
                            europeanHandicapOdds.OddsActive = (bool)activeProperty.Value;
                        }

                        odds.Add(europeanHandicapOdds);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }

            return odds;
        }



        public async Task<List<OddsPortalBothTeamsScoreOddsDto>> GetBothTeamScoreStats(string statsJson, List<OddsPortalBookMakerDto> bookMakers)
        {
            var odds = new List<OddsPortalBothTeamsScoreOddsDto>();
            try
            {
                string decodedJson = Uri.UnescapeDataString(WebUtility.HtmlDecode(WebUtility.HtmlDecode(statsJson)));
                JObject jsonObject = JObject.Parse(decodedJson);
                JObject backData = jsonObject["d"]?["oddsdata"]?["back"] as JObject;

                if (backData == null) return odds;

                foreach (JProperty property in backData.Properties())
                {
                    JObject dynamicPropertyData = property.Value as JObject;

                    if (dynamicPropertyData == null) continue;

                    JObject oddsData = dynamicPropertyData["odds"] as JObject;
                    JObject openingOddsData = dynamicPropertyData["openingOdd"] as JObject;
                    JObject betActiveData = dynamicPropertyData["act"] as JObject;

                    if (oddsData == null) continue;

                    foreach (JProperty oddsProperty in oddsData.Properties())
                    {
                        var oddsPortalBookie = bookMakers.FirstOrDefault(x => x.OddsPortalBookMakerId.ToString() == oddsProperty.Name);
                        if (oddsPortalBookie == null) continue;

                        var drawNoBetsOdds = new OddsPortalBothTeamsScoreOddsDto
                        {
                            OddsPortalBookMakerId = oddsPortalBookie.OddsPortalBookMakerId,
                            BookMakerName = oddsPortalBookie.BookMakerName
                        };

                        if (oddsProperty.Value is JArray oddsArray)
                        {
                            drawNoBetsOdds.BothTeamsScoreYesOdds = oddsArray[0].Value<double?>();
                            drawNoBetsOdds.BothTeamsScoreNoOdds = oddsArray[1].Value<double?>();
                        }
                        else if (oddsProperty.Value is JObject oddsObject)
                        {
                            drawNoBetsOdds.BothTeamsScoreYesOdds = oddsObject["0"].Value<double?>();
                            drawNoBetsOdds.BothTeamsScoreNoOdds = oddsObject["1"].Value<double?>();
                        }

                        var openingOddsProperty = openingOddsData?.Properties().FirstOrDefault(x => x.Name == oddsProperty.Name);
                        if (openingOddsProperty != null)
                        {
                            if (openingOddsProperty.Value is JArray openingOddsArray)
                            {
                                drawNoBetsOdds.BothTeamsScoreYesOpeningOdds = openingOddsArray[0].Value<double?>();
                                drawNoBetsOdds.BothTeamsScoreNoOpeningOdds = openingOddsArray[1].Value<double?>();
                            }
                            else if (openingOddsProperty.Value is JObject openingOddsObject)
                            {
                                drawNoBetsOdds.BothTeamsScoreYesOpeningOdds = openingOddsObject["0"].Value<double?>();
                                drawNoBetsOdds.BothTeamsScoreNoOpeningOdds = openingOddsObject["1"].Value<double?>();
                            }
                        }

                        var activeProperty = betActiveData?.Properties().FirstOrDefault(x => x.Name == oddsProperty.Name);
                        if (activeProperty != null && activeProperty.Value.Type == JTokenType.Boolean)
                        {
                            drawNoBetsOdds.OddsActive = (bool)activeProperty.Value;
                        }

                        odds.Add(drawNoBetsOdds);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }

            return odds;
        }

        public async Task<List<OddsPortalDrawNoBetOddsDto>> GetDrawNoBetStats(string statsJson, List<OddsPortalBookMakerDto> bookMakers)
        {
            var odds = new List<OddsPortalDrawNoBetOddsDto>();
            try
            {
                string decodedJson = Uri.UnescapeDataString(WebUtility.HtmlDecode(WebUtility.HtmlDecode(statsJson)));
                JObject jsonObject = JObject.Parse(decodedJson);
                JObject backData = jsonObject["d"]?["oddsdata"]?["back"] as JObject;

                if (backData == null) return odds;

                foreach (JProperty property in backData.Properties())
                {
                    JObject dynamicPropertyData = property.Value as JObject;

                    if (dynamicPropertyData == null) continue;

                    JObject oddsData = dynamicPropertyData["odds"] as JObject;
                    JObject openingOddsData = dynamicPropertyData["openingOdd"] as JObject;
                    JObject betActiveData = dynamicPropertyData["act"] as JObject;

                    if (oddsData == null) continue;

                    foreach (JProperty oddsProperty in oddsData.Properties())
                    {
                        var oddsPortalBookie = bookMakers.FirstOrDefault(x => x.OddsPortalBookMakerId.ToString() == oddsProperty.Name);
                        if (oddsPortalBookie == null) continue;

                        var drawNoBetsOdds = new OddsPortalDrawNoBetOddsDto
                        {
                            OddsPortalBookMakerId = oddsPortalBookie.OddsPortalBookMakerId,
                            BookMakerName = oddsPortalBookie.BookMakerName
                        };

                        if (oddsProperty.Value is JArray oddsArray)
                        {
                            drawNoBetsOdds.Team1WinOdds = oddsArray[0].Value<double?>();
                            drawNoBetsOdds.Team2WinOdds = oddsArray[1].Value<double?>();
                        }
                        else if (oddsProperty.Value is JObject oddsObject)
                        {
                            drawNoBetsOdds.Team1WinOdds = oddsObject["0"].Value<double?>();
                            drawNoBetsOdds.Team2WinOdds = oddsObject["1"].Value<double?>();
                        }

                        var openingOddsProperty = openingOddsData?.Properties().FirstOrDefault(x => x.Name == oddsProperty.Name);
                        if (openingOddsProperty != null)
                        {
                            if (openingOddsProperty.Value is JArray openingOddsArray)
                            {
                                drawNoBetsOdds.Team1WinOpeningOdds = openingOddsArray[0].Value<double?>();
                                drawNoBetsOdds.Team2WinOpeningOdds = openingOddsArray[1].Value<double?>();
                            }
                            else if (openingOddsProperty.Value is JObject openingOddsObject)
                            {
                                drawNoBetsOdds.Team1WinOpeningOdds = openingOddsObject["0"].Value<double?>();
                                drawNoBetsOdds.Team2WinOpeningOdds = openingOddsObject["1"].Value<double?>();
                            }
                        }

                        var activeProperty = betActiveData?.Properties().FirstOrDefault(x => x.Name == oddsProperty.Name);
                        if (activeProperty != null && activeProperty.Value.Type == JTokenType.Boolean)
                        {
                            drawNoBetsOdds.OddsActive = (bool)activeProperty.Value;
                        }

                        odds.Add(drawNoBetsOdds);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }

            return odds;
        }


        public async Task<List<OddsPortalOneTwoOddsDto>> GetOneTwoStats(string statsJson, List<OddsPortalBookMakerDto> bookMakers)
        {
            var odds = new List<OddsPortalOneTwoOddsDto>();
            try
            {
                string decodedJson = Uri.UnescapeDataString(WebUtility.HtmlDecode(WebUtility.HtmlDecode(statsJson)));
                JObject jsonObject = JObject.Parse(decodedJson);
                JObject backData = jsonObject["d"]?["oddsdata"]?["back"] as JObject;

                if (backData == null) return odds;

                foreach (JProperty property in backData.Properties())
                {
                    JObject dynamicPropertyData = property.Value as JObject;

                    if (dynamicPropertyData == null) continue;

                    JObject oddsData = dynamicPropertyData["odds"] as JObject;
                    JObject openingOddsData = dynamicPropertyData["openingOdd"] as JObject;
                    JObject betActiveData = dynamicPropertyData["act"] as JObject;

                    if (oddsData == null) continue;

                    foreach (JProperty oddsProperty in oddsData.Properties())
                    {
                        var oddsPortalBookie = bookMakers.FirstOrDefault(x => x.OddsPortalBookMakerId.ToString() == oddsProperty.Name);
                        if (oddsPortalBookie == null) continue;

                        var oneTwoOdds = new OddsPortalOneTwoOddsDto
                        {
                            OddsPortalBookMakerId = oddsPortalBookie.OddsPortalBookMakerId,
                            BookMakerName = oddsPortalBookie.BookMakerName
                        };

                        if (oddsProperty.Value is JArray oddsArray)
                        {
                            oneTwoOdds.Team1WinOdds = oddsArray[0].Value<double?>();
                            oneTwoOdds.DrawOdds = oddsArray[1].Value<double?>();
                            oneTwoOdds.Team2WinOdds = oddsArray[2].Value<double?>();
                        }
                        else if (oddsProperty.Value is JObject oddsObject)
                        {
                            oneTwoOdds.Team1WinOdds = oddsObject["0"].Value<double?>();
                            oneTwoOdds.DrawOdds = oddsObject["1"].Value<double?>();
                            oneTwoOdds.Team2WinOdds = oddsObject["2"].Value<double?>();
                        }

                        var openingOddsProperty = openingOddsData?.Properties().FirstOrDefault(x => x.Name == oddsProperty.Name);
                        if (openingOddsProperty != null)
                        {
                            if (openingOddsProperty.Value is JArray openingOddsArray)
                            {
                                oneTwoOdds.Team1WinOpeningOdds = openingOddsArray[0].Value<double?>();
                                oneTwoOdds.DrawOpeningOdds = openingOddsArray[1].Value<double?>();
                                oneTwoOdds.Team2WinOpeningOdds = openingOddsArray[2].Value<double?>();
                            }
                            else if (openingOddsProperty.Value is JObject openingOddsObject)
                            {
                                oneTwoOdds.Team1WinOpeningOdds = openingOddsObject["0"].Value<double?>();
                                oneTwoOdds.DrawOpeningOdds = openingOddsObject["1"].Value<double?>();
                                oneTwoOdds.Team2WinOpeningOdds = openingOddsObject["2"].Value<double?>();
                            }
                        }

                        var activeProperty = betActiveData?.Properties().FirstOrDefault(x => x.Name == oddsProperty.Name);
                        if (activeProperty != null && activeProperty.Value.Type == JTokenType.Boolean)
                        {
                            oneTwoOdds.OddsActive = (bool)activeProperty.Value;
                        }

                        odds.Add(oneTwoOdds);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }

            return odds;
        }


        public async Task<List<OddsPortalOverUnderOddsDto>> GetOverUnderStats(string statsJson, List<OddsPortalBookMakerDto> bookMakers)
        {
            var odds = new List<OddsPortalOverUnderOddsDto>();
            try
            {
                string decodedJson = Uri.UnescapeDataString(WebUtility.HtmlDecode(WebUtility.HtmlDecode(statsJson)));
                JObject jsonObject = JObject.Parse(decodedJson);
                JObject backData = jsonObject["d"]?["oddsdata"]?["back"] as JObject;

                if (backData == null) return odds;

                foreach (JProperty property in backData.Properties())
                {
                    JObject dynamicPropertyData = property.Value as JObject;

                    if (dynamicPropertyData == null) continue;

                    JObject oddsData = dynamicPropertyData["odds"] as JObject;
                    JObject openingOddsData = dynamicPropertyData["openingOdd"] as JObject;
                    JObject betActiveData = dynamicPropertyData["act"] as JObject;

                    if (oddsData == null) continue;

                    foreach (JProperty handicapProperty in oddsData.Properties())
                    {
                        OddsPortalOverUnderOddsDto overUnderOdds = new OddsPortalOverUnderOddsDto();
                        overUnderOdds.GoalsOver = dynamicPropertyData["handicapValue"].Value<decimal>();



                        var oddsPortalBookie = bookMakers.FirstOrDefault(x => x.OddsPortalBookMakerId.ToString() == handicapProperty.Name);
                        if (oddsPortalBookie == null) continue;

                        overUnderOdds.OddsPortalBookMakerId = oddsPortalBookie.OddsPortalBookMakerId;
                        overUnderOdds.BookMakerName = oddsPortalBookie.BookMakerName;

                        if (handicapProperty.Value is JArray oddsArray)
                        {
                            overUnderOdds.OverOdds = oddsArray[0].Value<double?>();
                            overUnderOdds.UnderOdds = oddsArray[1].Value<double?>();
                        }
                        else if (handicapProperty.Value is JObject oddsObject)
                        {
                            overUnderOdds.OverOdds = oddsObject["0"].Value<double?>();
                            overUnderOdds.UnderOdds = oddsObject["1"].Value<double?>();
                        }

                        var openingOddsProperty = openingOddsData?.Properties().FirstOrDefault(x => x.Name == handicapProperty.Name);
                        if (openingOddsProperty != null)
                        {
                            if (openingOddsProperty.Value is JArray openingOddsArray)
                            {
                                overUnderOdds.OverOpeningOdds = openingOddsArray[0].Value<double?>();
                                overUnderOdds.UnderOpeningOdds = openingOddsArray[1].Value<double?>();
                            }
                            else if (openingOddsProperty.Value is JObject openingOddsObject)
                            {
                                overUnderOdds.OverOpeningOdds = openingOddsObject["0"].Value<double?>();
                                overUnderOdds.UnderOpeningOdds = openingOddsObject["1"].Value<double?>();
                            }
                        }

                        var activeProperty = betActiveData?.Properties().FirstOrDefault(x => x.Name == handicapProperty.Name);
                        if (activeProperty != null && activeProperty.Value.Type == JTokenType.Boolean)
                        {
                            overUnderOdds.OddsActive = (bool)activeProperty.Value;
                        }

                        odds.Add(overUnderOdds);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }

            return odds;
        }



        public async Task<List<OddsPortalCorrectScoreOddsDto>> GetCorrectScoreStats(string statsJson, List<OddsPortalBookMakerDto> bookMakers)
        {
            var odds = new List<OddsPortalCorrectScoreOddsDto>();
            try
            {
                string decodedJson = Uri.UnescapeDataString(WebUtility.HtmlDecode(WebUtility.HtmlDecode(statsJson)));
                JObject jsonObject = JObject.Parse(decodedJson);
                JObject backData = jsonObject["d"]?["oddsdata"]?["back"] as JObject;

                if (backData == null) return odds;

                foreach (JProperty property in backData.Properties())
                {
                    JObject dynamicPropertyData = property.Value as JObject;

                    if (dynamicPropertyData == null) continue;

                    JObject oddsData = dynamicPropertyData["odds"] as JObject;
                    JObject openingOddsData = dynamicPropertyData["openingOdd"] as JObject;
                    JObject betActiveData = dynamicPropertyData["act"] as JObject;

                    if (oddsData == null) continue;

                    foreach (JProperty handicapProperty in oddsData.Properties())
                    {
                        OddsPortalCorrectScoreOddsDto asianHandicapOdds = new OddsPortalCorrectScoreOddsDto();
                        asianHandicapOdds.Score = dynamicPropertyData["mixedParameterName"].Value<string>();

                        var oddsPortalBookie = bookMakers.FirstOrDefault(x => x.OddsPortalBookMakerId.ToString() == handicapProperty.Name);
                        if (oddsPortalBookie == null) continue;

                        asianHandicapOdds.OddsPortalBookMakerId = oddsPortalBookie.OddsPortalBookMakerId;
                        asianHandicapOdds.BookMakerName = oddsPortalBookie.BookMakerName;

                        if (handicapProperty.Value is JArray oddsArray)
                        {
                            asianHandicapOdds.Odds = oddsArray[0].Value<double?>();
                        }
                        else if (handicapProperty.Value is JObject oddsObject)
                        {
                            asianHandicapOdds.Odds = oddsObject["0"].Value<double?>();
                        }

                        var openingOddsProperty = openingOddsData?.Properties().FirstOrDefault(x => x.Name == handicapProperty.Name);
                        if (openingOddsProperty != null)
                        {
                            if (openingOddsProperty.Value is JArray openingOddsArray)
                            {
                                asianHandicapOdds.OpeningOdds = openingOddsArray[0].Value<double?>();
                            }
                            else if (openingOddsProperty.Value is JObject openingOddsObject)
                            {
                                asianHandicapOdds.OpeningOdds = openingOddsObject["0"].Value<double?>();
                            }
                        }

                        var activeProperty = betActiveData?.Properties().FirstOrDefault(x => x.Name == handicapProperty.Name);
                        if (activeProperty != null && activeProperty.Value.Type == JTokenType.Boolean)
                        {
                            asianHandicapOdds.OddsActive = (bool)activeProperty.Value;
                        }

                        odds.Add(asianHandicapOdds);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }

            return odds;
        }





        //public async Task OddsPortalLogin(Page page)
        //{
        //    await page.WaitForSelectorAsync(".loginModalBtn");
        //    await page.ClickAsync(".loginModalBtn", new ClickOptions { ClickCount = 1 });
        //    // await page.Keyboard.PressAsync("Backspace");
        //    await page.WaitForSelectorAsync(".login-modal-shadow");

        //    await page.TypeAsync("#login-username-sign", "boltoncrime"); //add to config
        //    await page.TypeAsync("#login-password-sign-m", "temppasswordforsharing");
        //    await page.Keyboard.PressAsync("Enter");
        //    await page.WaitForNavigationAsync();
        //}

        public async Task OddsPortalLogin(Page page)
        {
            int maxRetries = 5;

            for (int retry = 1; retry <= maxRetries; retry++)
            {
                try
                {
                    await page.WaitForSelectorAsync(".loginModalBtn");
                    await page.ClickAsync(".loginModalBtn", new ClickOptions { ClickCount = 1 });
                    await page.WaitForSelectorAsync(".login-modal-shadow");

                    await page.TypeAsync("#login-username-sign", "boltoncrime"); //add to config
                    await page.TypeAsync("#login-password-sign-m", "temppasswordforsharing");
                    await page.Keyboard.PressAsync("Enter");
                    await page.WaitForNavigationAsync();

                    // Break the loop if login is successful
                    break;
                }
                catch (Exception)
                {
                    if (retry == maxRetries)
                    {
                        // Throw an exception after the maximum number of retries
                        throw new Exception($"Login failed after {maxRetries} attempts.");
                    }

                    // Refresh the page and wait before the next retry
                    await page.ReloadAsync();
                    await Task.Delay(TimeSpan.FromSeconds(5));
                }
            }
        }












        //public async Task<bool> IsLoggedIn(Page page)
        //{
        //    try
        //    {
        //        await page.WaitForSelectorAsync(".loginModalBtn", new WaitForSelectorOptions { Timeout = 500 });
        //        return false;
        //    }
        //    catch (Exception)
        //    {
        //        return true;
        //    }
        //}

        public async Task<bool> IsLoggedIn(Page page)
        {
            try
            {
                // Wait for the image with the specified alt text to appear
                await page.WaitForSelectorAsync($"img[alt='Profile picture']", new WaitForSelectorOptions { Timeout = 1500 });
                return true; // The user is logged in
            }
            catch (WaitTaskTimeoutException)
            {
                return false; // The user is not logged in
            }
        }


    }
}