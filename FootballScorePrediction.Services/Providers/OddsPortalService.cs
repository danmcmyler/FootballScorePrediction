using AutoMapper;
using FootballScorePrediction.Data.Local.IRepos;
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
using System.Collections.Generic;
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
    public class OddsPortalService : IOddsPortalService
    {
        private readonly IOddsPortalRepository _oddsPortalRepository;
        private readonly IMapper _mapper;

        public OddsPortalService(IMapper mapper , IOddsPortalRepository oddsPortalRepository
            )
        {
            _mapper = mapper;
            _oddsPortalRepository = oddsPortalRepository;
        }


        public OddsPortalMatchDto Addmatch(OddsPortalMatchDto match)
        {
            try
            {
                if (match.FullTimeResult != null)
                {
                    match.Team2CleanSheet = (match.Team1Score.HasValue && match.Team1Score.Value == 0) ? true : false;
                    match.Team1CleanSheet = (match.Team2Score.HasValue && match.Team2Score.Value == 0) ? true : false;
                }

               match = _mapper.Map<OddsPortalMatchDto>(_oddsPortalRepository.AddOddsPortalMatch(_mapper.Map<OddsPortalMatch>(match)));
            }
            catch (Exception ex)
            {
                var error = ex;
            }

            return match;
        }


        public List<OddsPortalMatchDto> GetAllMatches()
        {
            List<OddsPortalMatchDto> matches = new List<OddsPortalMatchDto>();

            matches = _mapper.Map<List<OddsPortalMatchDto>>(_oddsPortalRepository.GetAllMatches());

            return matches;
        }

        public void DeleteMatchById(int oddsportalMatchId)
        {
            List<OddsPortalMatchDto> matches = new List<OddsPortalMatchDto>();

            _oddsPortalRepository.DeleteOddsPortalMatchById(oddsportalMatchId);
        }


        public List<OddsPortalBookMakerDto> GetBookies()
        {
            List<OddsPortalBookMakerDto> bookies = new List<OddsPortalBookMakerDto>();

            bookies = _mapper.Map<List<OddsPortalBookMakerDto>>(_oddsPortalRepository.GetBookies());

            return bookies;
        }


        public string GetLeagueIdByMatchUrl(string baseUrl)
        {

            if (baseUrl.Contains("football/england/premier-league"))
            {
                return "E0";
            }
            else if (baseUrl.Contains("football/england/championship"))
            {
                return "E1";
            }
            else if (baseUrl.Contains("football/england/league-one"))
            {
                return "E2";
            }
            else if (baseUrl.Contains("football/england/league-two"))
            {
                return "E3";
            }
            else if (baseUrl.Contains("football/england/fa-cup"))
            {
                return "FA";
            }
            else if (baseUrl.Contains("football/europe/champions-league"))
            {
                return "CL";
            }
            else if (baseUrl.Contains("football/england/efl-cup") || baseUrl.Contains("england/capital-one-cup"))
            {
                return "EFL";
            }
            else if (baseUrl.Contains("football/world/world-championship"))
            {
                return "WC";
            }
            else if (baseUrl.Contains("football/europe/europa-league"))
            {
                return "EL";
            }
            else if (baseUrl.Contains("football/germany/bundesliga"))
            {
                return "BL";
            }
            else if (baseUrl.Contains("football/italy/serie-a"))
            {
                return "SA";
            }
            else if (baseUrl.Contains("football/france/ligue-1"))
            {
                return "L1";
            }
            else
            {
                return "";
            }

        }



                                                                                                }
                                                                                        }