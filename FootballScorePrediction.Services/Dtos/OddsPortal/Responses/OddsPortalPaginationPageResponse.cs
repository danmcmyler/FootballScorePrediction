using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace FootballScorePrediction.Services.Dtos.OddsPortal.Responses
{
    public class OddsPortalPaginationPageResponse
    {
        public int s { get; set; }
        public Data d { get; set; }
        public int refresh { get; set; }
    }

    public class Data
    {
        public int total { get; set; }
        public int onePage { get; set; }
        public int page { get; set; }
        public List<Row> rows { get; set; }
        public Pagination pagination { get; set; }
    }

    public class Odd
    {
        public double avgOdds { get; set; }
        public int bettingTypeId { get; set; }
        public int eventId { get; set; }
        public double maxOdds { get; set; }
        public int outcomeResultId { get; set; }
        public int scopeId { get; set; }
        public string outcomeId { get; set; }
        public int maxOddsProviderId { get; set; }
        public bool active { get; set; }
    }

    public class Pagination
    {
        public int pageCount { get; set; }
    }



    public class Row
    {
        public int id { get; set; }

        [JsonProperty("home-name")]
        public string homename { get; set; }

        [JsonProperty("away-name")]
        public string awayname { get; set; }

        [JsonProperty("event-stage-name")]
        public string eventstagename { get; set; }
        public string cols { get; set; }
        public string encodeEventId { get; set; }
        public string url { get; set; }

        [JsonProperty("date-start-base")]
        public int datestartbase { get; set; }

        [JsonProperty("date-start-timestamp")]
        public int datestarttimestamp { get; set; }
        public string result { get; set; }
        public string homeResult { get; set; }
        public string awayResult { get; set; }
        public List<Odd> odds { get; set; }
    }
}
