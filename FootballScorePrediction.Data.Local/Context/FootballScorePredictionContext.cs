using FootballScorePrediction.Data.Local.Domain;
using FootballScorePrediction.Services.Dtos.OddsPortal;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballScorePrediction.Data.Local.Context
{


    public class FootballScorePredictionContext : DbContext
    {

        public FootballScorePredictionContext(DbContextOptions<FootballScorePredictionContext> options) : base(options)
        {

        }

        
        public DbSet<PFIProccessingJob> PFIProccessingJobs { get; set; }
        public DbSet<PFITest> PFITests { get; set; }
        public DbSet<PFIJobSavedModel> PFIJobSavedModels { get; set; }
        public DbSet<Trainer> Trainers { get; set; }



        public DbSet<OddsPortalMatch> OddsPortalMatches { get; set; }
        public DbSet<OddsPortalBookMaker> BookMakers { get; set; }
        public DbSet<OddsPortalAsianHandicapOdds> OddsPortalAsianHandicapOdds { get; set; } 
        public DbSet<OddsPortalBothTeamsScoreOdds> OddsPortalBothTeamsScoreOdds { get; set; }
        public DbSet<OddsPortalCorrectScoreOdds> OddsPortalCorrectScoreOdds { get; set; }
        public DbSet<OddsPortalDrawNoBetOdds> OddsPortalDrawNoBetOdds { get; set; }
        public DbSet<OddsPortalEuropeanHandicapOdds> OddsPortalEuropeanHandicapOdds { get; set; }     
        public DbSet<OddsPortalOneTwoOdds> OddsPortalOneTwoOdds { get; set; }
        public DbSet<OddsPortalOverUnderOdds> OddsPortalOverUnderOdds { get; set; }






        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PFIProccessingJob>().Property(t => t.BlindTestSeasonId).IsRequired();
            modelBuilder.Entity<PFIProccessingJob>().Property(t => t.BlindTestSeasonId).HasMaxLength(10);

            modelBuilder.Entity<PFIProccessingJob>().Property(t => t.TestDirectoryPath).IsRequired();
            modelBuilder.Entity<PFIProccessingJob>().Property(t => t.TestDirectoryPath).HasMaxLength(400);

            modelBuilder.Entity<PFIProccessingJob>().Property(t => t.StoredProcedureName).IsRequired();
            modelBuilder.Entity<PFIProccessingJob>().Property(t => t.StoredProcedureName).HasMaxLength(200);

            modelBuilder.Entity<PFIProccessingJob>().Property(t => t.TestSeasonId).IsRequired();
            modelBuilder.Entity<PFIProccessingJob>().Property(t => t.TestSeasonId).HasMaxLength(4);

            modelBuilder.Entity<PFIProccessingJob>().Property(t => t.Description).IsRequired();
            modelBuilder.Entity<PFIProccessingJob>().Property(t => t.Description).HasMaxLength(1000);

            modelBuilder.Entity<PFIProccessingJob>().Property(t => t.IgnoreSeasonId).HasMaxLength(10);

            modelBuilder.Entity<PFIProccessingJob>().Property(t => t.LabelName).IsRequired();
            modelBuilder.Entity<PFIProccessingJob>().Property(t => t.LabelName).HasMaxLength(20);

            modelBuilder.Entity<PFIProccessingJob>().Property(t => t.LeagueId).IsRequired();
            modelBuilder.Entity<PFIProccessingJob>().Property(t => t.LeagueId).HasMaxLength(5);

            modelBuilder.Entity<PFIProccessingJob>().Property(t => t.Name).IsRequired();
            modelBuilder.Entity<PFIProccessingJob>().Property(t => t.Name).HasMaxLength(150);

            modelBuilder.Entity<PFIProccessingJob>().Property(t => t.Notes).HasMaxLength(500);



            modelBuilder.Entity<Trainer>().Property(t => t.TrainerName).HasMaxLength(200);
            modelBuilder.Entity<Trainer>().Property(t => t.TrainerName).IsRequired();
            modelBuilder.Entity<Trainer>().Property(t => t.TrainerType).IsRequired();
            modelBuilder.Entity<Trainer>().Property(t => t.TrainerType).HasMaxLength(200);

            modelBuilder.Entity<PFIJobSavedModel>().Property(t => t.ModelName).HasMaxLength(300);
            modelBuilder.Entity<PFIJobSavedModel>().Property(t => t.ModelName).IsRequired();
            modelBuilder.Entity<PFIJobSavedModel>().Property(t => t.ModelPath).HasMaxLength(500);
            modelBuilder.Entity<PFIJobSavedModel>().Property(t => t.ModelPath).IsRequired();

            modelBuilder.Entity<PFIJobSavedModel>().HasOne(x => x.PFIProccessingJob).WithMany(x => x.PFIJobSavedModels).HasForeignKey(x => x.PFIProccessingJobId);



            modelBuilder.Entity<OddsPortalAsianHandicapOdds>()
                .HasOne(p => p.OddsPortalMatch)
                .WithMany(b => b.OddsPortalAsianHandicapOdds)
                .HasForeignKey(p => p.OddsPortalMatchId);

            modelBuilder.Entity<OddsPortalAsianHandicapOdds>()
                .HasOne(p => p.BookMaker)
                .WithMany()
                .HasForeignKey(p => p.OddsPortalBookMakerId);

            modelBuilder.Entity<OddsPortalBothTeamsScoreOdds>()
                .HasOne(p => p.OddsPortalMatch)
                .WithMany(b => b.OddsPortalBothTeamsScoreOdds)
                .HasForeignKey(p => p.OddsPortalMatchId);

            modelBuilder.Entity<OddsPortalBothTeamsScoreOdds>()
                .HasOne(p => p.BookMaker)
                .WithMany()
                .HasForeignKey(p => p.OddsPortalBookMakerId);

            modelBuilder.Entity<OddsPortalCorrectScoreOdds>()
                .HasOne(p => p.OddsPortalMatch)
                .WithMany(b => b.OddsPortalCorrectScoreOdds)
                .HasForeignKey(p => p.OddsPortalMatchId);

            modelBuilder.Entity<OddsPortalCorrectScoreOdds>()
                .HasOne(p => p.BookMaker)
                .WithMany()
                .HasForeignKey(p => p.OddsPortalBookMakerId);

            modelBuilder.Entity<OddsPortalDrawNoBetOdds>()
                .HasOne(p => p.OddsPortalMatch)
                .WithMany(b => b.OddsPortalDrawNoBetOdds)
                .HasForeignKey(p => p.OddsPortalMatchId);

            modelBuilder.Entity<OddsPortalDrawNoBetOdds>()
                .HasOne(p => p.BookMaker)
                .WithMany()
                .HasForeignKey(p => p.OddsPortalBookMakerId);

            modelBuilder.Entity<OddsPortalEuropeanHandicapOdds>()
                .HasOne(p => p.OddsPortalMatch)
                .WithMany(b => b.OddsPortalEuropeanHandicapOdds)
                .HasForeignKey(p => p.OddsPortalMatchId);

            modelBuilder.Entity<OddsPortalEuropeanHandicapOdds>()
                .HasOne(p => p.BookMaker)
                .WithMany()
                .HasForeignKey(p => p.OddsPortalBookMakerId);

            modelBuilder.Entity<OddsPortalOneTwoOdds>()
                .HasOne(p => p.OddsPortalMatch)
                .WithMany(b => b.OddsPortalOneTwoOdds)
                .HasForeignKey(p => p.OddsPortalMatchId);

            modelBuilder.Entity<OddsPortalOneTwoOdds>()
                .HasOne(p => p.BookMaker)
                .WithMany()
                .HasForeignKey(p => p.OddsPortalBookMakerId);

            modelBuilder.Entity<OddsPortalOverUnderOdds>()
                .HasOne(p => p.OddsPortalMatch)
                .WithMany(b => b.OddsPortalOverUnderOdds)
                .HasForeignKey(p => p.OddsPortalMatchId);

            modelBuilder.Entity<OddsPortalOverUnderOdds>()
                .HasOne(p => p.BookMaker)
                .WithMany()
                .HasForeignKey(p => p.OddsPortalBookMakerId);


            modelBuilder.Entity<OddsPortalMatch>(entity =>
            {
                entity.HasKey(e => e.OddsPortalMatchId);
                entity.Property(e => e.OddsPortalMatchId).HasColumnName("OddsPortalMatchId");
                entity.Property(e => e.OddsPortalSiteMatchId).HasMaxLength(20);
                entity.Property(e => e.OddsPortalSiteLeagueId);
                entity.Property(e => e.Team1Name).HasMaxLength(50);
                entity.Property(e => e.Team2Name).HasMaxLength(50);
                entity.Property(e => e.MatchDate);
                entity.Property(e => e.MatchDateTime);
                entity.Property(e => e.LeagueId).HasMaxLength(5);
                entity.Property(e => e.SeasonId).HasMaxLength(5);
                entity.Property(e => e.OddsPortalMatchUrl).HasMaxLength(500);
                entity.Property(e => e.GoalScore).HasMaxLength(6);

                entity.Property(e => e.Team1Score);
                entity.Property(e => e.Team2Score);
                entity.Property(e => e.FullTimeResult).HasMaxLength(2);
                entity.Property(e => e.MatchFinished);
                entity.Property(e => e.MatchStarted);
            });

            modelBuilder.Entity<OddsPortalBookMaker>(entity =>
            {
                entity.HasKey(e => e.OddsPortalBookMakerId);
                entity.Property(e => e.OddsPortalBookMakerId).HasColumnName("OddsPortalBookMakerId");
                entity.Property(e => e.BookMakerName).HasMaxLength(50);
                entity.Property(e => e.BookMakerSafeName).HasMaxLength(50);
            });

            modelBuilder.Entity<OddsPortalAsianHandicapOdds>(entity =>
            {
                entity.HasKey(e => e.OddsPortalAsianHandicapId);
                entity.Property(e => e.OddsPortalAsianHandicapId).HasColumnName("OddsPortalAsianHandicapId");
                entity.Property(e => e.OddsPortalMatchId).HasColumnName("OddsPortalMatchId");
                entity.Property(e => e.OddsPortalBookMakerId).HasColumnName("OddsPortalBookMakerId");
                entity.Property(e => e.BookMakerName).HasColumnName("BookMakerName").HasMaxLength(50);
                entity.Property(e => e.Handicap).HasColumnName("Handicap").HasPrecision(10, 2);
                entity.Property(e => e.Team1WinOdds).HasColumnName("Team1WinOdds");
                entity.Property(e => e.Team2WinOdds).HasColumnName("Team2WinOdds");
                entity.Property(e => e.Team1WinOpeningOdds).HasColumnName("Team1WinOpeningOdds");
                entity.Property(e => e.Team2WinOpeningOdds).HasColumnName("Team2WinOpeningOdds");
                entity.Property(e => e.OddsActive).HasColumnName("OddsActive");
            });

            modelBuilder.Entity<OddsPortalBothTeamsScoreOdds>(entity =>
            {
                entity.HasKey(e => e.OddsPortalBothTeamsToScoreId);
                entity.Property(e => e.OddsPortalBothTeamsToScoreId).HasColumnName("OddsPortalBothTeamsToScoreId");
                entity.Property(e => e.OddsPortalMatchId).HasColumnName("OddsPortalMatchId");
                entity.Property(e => e.OddsPortalBookMakerId).HasColumnName("OddsPortalBookMakerId");
                entity.Property(e => e.BookMakerName).HasColumnName("BookMakerName").HasMaxLength(50);
                entity.Property(e => e.BothTeamsScoreYesOdds).HasColumnName("BothTeamsScoreYesOdds");
                entity.Property(e => e.BothTeamsScoreNoOdds).HasColumnName("BothTeamsScoreNoOdds");
                entity.Property(e => e.BothTeamsScoreYesOpeningOdds).HasColumnName("BothTeamsScoreYesOpeningOdds");
                entity.Property(e => e.BothTeamsScoreNoOpeningOdds).HasColumnName("BothTeamsScoreNoOpeningOdds");
                entity.Property(e => e.OddsActive).HasColumnName("OddsActive");
            });

            modelBuilder.Entity<OddsPortalCorrectScoreOdds>(entity =>
            {
                entity.HasKey(e => e.OddsPortalCorrectScoreId);
                entity.Property(e => e.OddsPortalCorrectScoreId).HasColumnName("OddsPortalCorrectScoreId");
                entity.Property(e => e.OddsPortalMatchId).HasColumnName("OddsPortalMatchId");
                entity.Property(e => e.OddsPortalBookMakerId).HasColumnName("OddsPortalBookMakerId");
                entity.Property(e => e.BookMakerName).HasColumnName("BookMakerName").HasMaxLength(50);
                entity.Property(e => e.Score).HasColumnName("Score").HasMaxLength(6);
                entity.Property(e => e.Odds).HasColumnName("Odds");
                entity.Property(e => e.OpeningOdds).HasColumnName("OpeningOdds");
                entity.Property(e => e.OddsActive).HasColumnName("OddsActive");
            });

            modelBuilder.Entity<OddsPortalDrawNoBetOdds>(entity =>
            {
                entity.HasKey(e => e.OddsPortalDrawNoBetsId);
                entity.Property(e => e.OddsPortalDrawNoBetsId).HasColumnName("OddsPortalDrawNoBetsId");
                entity.Property(e => e.OddsPortalMatchId).HasColumnName("OddsPortalMatchId");
                entity.Property(e => e.OddsPortalBookMakerId).HasColumnName("OddsPortalBookMakerId");
                entity.Property(e => e.BookMakerName).HasColumnName("BookMakerName").HasMaxLength(50);
                entity.Property(e => e.Team1WinOdds).HasColumnName("Team1WinOdds");
                entity.Property(e => e.Team2WinOdds).HasColumnName("Team2WinOdds");
                entity.Property(e => e.Team1WinOpeningOdds).HasColumnName("Team1WinOpeningOdds");
                entity.Property(e => e.Team2WinOpeningOdds).HasColumnName("Team2WinOpeningOdds");
                entity.Property(e => e.OddsActive).HasColumnName("OddsActive");
            });

            modelBuilder.Entity<OddsPortalEuropeanHandicapOdds>(entity =>
            {
                entity.HasKey(e => e.OddsPortalEuropeanHandicapId);
                entity.Property(e => e.OddsPortalEuropeanHandicapId).HasColumnName("OddsPortalEuropeanHandicapId");
                entity.Property(e => e.OddsPortalMatchId).HasColumnName("OddsPortalMatchId");
                entity.Property(e => e.OddsPortalBookMakerId).HasColumnName("OddsPortalBookMakerId");
                entity.Property(e => e.BookMakerName).HasColumnName("BookMakerName").HasMaxLength(50);
                entity.Property(e => e.Handicap).HasColumnName("Handicap").HasPrecision(10, 2);
                entity.Property(e => e.Team1WinOdds).HasColumnName("Team1WinOdds");
                entity.Property(e => e.DrawOdds).HasColumnName("DrawOdds");
                entity.Property(e => e.Team2WinOdds).HasColumnName("Team2WinOdds");
                entity.Property(e => e.Team1WinOpeningOdds).HasColumnName("Team1WinOpeningOdds");
                entity.Property(e => e.DrawOpeningOdds).HasColumnName("DrawOpeningOdds");
                entity.Property(e => e.Team2WinOpeningOdds).HasColumnName("Team2WinOpeningOdds");
                entity.Property(e => e.OddsActive).HasColumnName("OddsActive");
            });

            modelBuilder.Entity<OddsPortalOneTwoOdds>(entity =>
            {
                entity.HasKey(e => e.OddsPortalOneTwoOddsId);
                entity.Property(e => e.OddsPortalOneTwoOddsId).HasColumnName("OddsPortalOneTwoOddsId");
                entity.Property(e => e.OddsPortalMatchId).HasColumnName("OddsPortalMatchId");
                entity.Property(e => e.OddsPortalBookMakerId).HasColumnName("OddsPortalBookMakerId");
                entity.Property(e => e.BookMakerName).HasColumnName("BookMakerName").HasMaxLength(50);
                entity.Property(e => e.Team1WinOdds).HasColumnName("Team1WinOdds");
                entity.Property(e => e.DrawOdds).HasColumnName("DrawOdds");
                entity.Property(e => e.Team2WinOdds).HasColumnName("Team2WinOdds");
                entity.Property(e => e.Team1WinOpeningOdds).HasColumnName("Team1WinOpeningOdds");
                entity.Property(e => e.DrawOpeningOdds).HasColumnName("DrawOpeningOdds");
                entity.Property(e => e.Team2WinOpeningOdds).HasColumnName("Team2WinOpeningOdds");
                entity.Property(e => e.OddsActive).HasColumnName("OddsActive");
            });

            modelBuilder.Entity<OddsPortalOverUnderOdds>(entity =>
            {
                entity.HasKey(e => e.OddsPortaloverUnderOddsId);
                entity.Property(e => e.OddsPortaloverUnderOddsId).HasColumnName("OddsPortaloverUnderOddsId");
                entity.Property(e => e.OddsPortalMatchId).HasColumnName("OddsPortalMatchId");
                entity.Property(e => e.OddsPortalBookMakerId).HasColumnName("OddsPortalBookMakerId");
                entity.Property(e => e.BookMakerName).HasColumnName("BookMakerName").HasMaxLength(50);
                entity.Property(e => e.GoalsOver).HasColumnName("GoalsOver").HasPrecision(5, 2);
                entity.Property(e => e.OverOdds).HasColumnName("UnderOdds");
                entity.Property(e => e.UnderOdds).HasColumnName("OverOdds");
                entity.Property(e => e.OverOpeningOdds).HasColumnName("OverOpeningOdds");
                entity.Property(e => e.UnderOpeningOdds).HasColumnName("UnderOpeningOdds");
                entity.Property(e => e.OddsActive).HasColumnName("OddsActive");
            });






            //modelBuilder.Entity<PFIProccessingJob>().Property(t => t.FineTuneTestHangfireJobId).HasMaxLength(10);
            //modelBuilder.Entity<PFIProccessingJob>().Property(t => t.MainSeedTestHangfireJobId).HasMaxLength(10);
            //modelBuilder.Entity<PFIProccessingJob>().Property(t => t.PFITopFeatureHangfireJobId).HasMaxLength(10);

            var bookmakersToAdd = new Dictionary<int, (string, string)>
{
    { 1, ("Interwetten", "Interwetten") },
    { 2, ("bwin", "Bwin") },
    { 3, ("bet-at-home", "BetAtHome") },
    { 5, ("Unibet", "Unibet") },
    { 14, ("10Bet", "TenBet") },
    { 15, ("William Hill", "WilliamHill") },
    { 16, ("bet365", "Bet365") },
    { 18, ("Pinnacle", "Pinnacle") },
    { 21, ("Betfred", "Betfred") },
    { 24, ("Betsafe", "Betsafe") },
    { 26, ("Betway", "Betway") },
    { 27, ("888sport", "EightEightEightsport") },
    { 28, ("Ladbrokes", "Ladbrokes") },
    { 33, ("NordicBet", "NordicBet") },
    { 43, ("Betsson", "Betsson") },
    { 44, ("Betfair Exchange", "BetfairExchange") },
    { 45, ("Chance.cz", "ChanceCZ") },
    { 46, ("iFortuna.cz", "IFortunaCZ") },
    { 49, ("Tipsport.cz", "TipsportCZ") },
    { 53, ("bwin.it", "BwinIT") },
    { 71, ("Coral", "Coral") },
    { 76, ("BetVictor", "BetVictor") },
    { 129, ("bwin.fr", "BwinFR") },
    { 139, ("France Pari", "FrancePari") },
    { 141, ("Betclic.fr", "BetclicFR") },
    { 147, ("Dafabet", "Dafabet") },
    { 157, ("Unibet.it", "UnibetIT") },
    { 163, ("eFortuna.pl", "EFortunaPL") },
    { 164, ("iFortuna.sk", "IFortunaSK") },
    { 165, ("STS.pl", "STSPL") },
    { 322, ("Eurobet.it", "EurobetIT") },
    { 372, ("WilliamHill.it", "WilliamHillIT") },
    { 381, ("Marathonbet", "Marathonbet") },
    { 383, ("ComeOn", "ComeOn") },
    { 390, ("Matchbook", "Matchbook") },
    { 392, ("bwin.es", "BwinES") },
    { 406, ("Sportium.es", "SportiumES") },
    { 411, ("Tipsport.sk", "TipsportSK") },
    { 417, ("1xBet", "OnexBet") },
    { 419, ("bet365.it", "Bet365IT") },
    { 429, ("Betfair", "Betfair") },
    { 451, ("Vulkan Bet", "VulkanBet") },
    { 467, ("Planetwin365", "Planetwin365") },
    { 470, ("Marsbet", "Marsbet") },
    { 550, ("GGBET", "GGBET") },
    { 575, ("BetInAsia", "BetInAsia") },
    { 581, ("10x10bet", "TenxTenbet") },
    { 583, ("Curebet", "Curebet") },
    { 584, ("Lasbet", "Lasbet") },
    { 617, ("VOBET", "VOBET") },
    { 638, ("Alphabet", "Alphabet") },
    { 641, ("Suprabets", "Suprabets") }
};

            foreach (var bookmaker in bookmakersToAdd)
            {
                modelBuilder.Entity<OddsPortalBookMaker>().HasData(new OddsPortalBookMaker
                {
                    OddsPortalBookMakerId = bookmaker.Key,
                    BookMakerName = bookmaker.Value.Item1,
                    BookMakerSafeName = bookmaker.Value.Item2
                });
            }



            modelBuilder.Entity<Trainer>().HasData(new Trainer
            {
                TrainerId = 1,
                TrainerName = "LbfgsMaximumEntropy",
                TrainerType = "MulticlassClassificationTrainer",
            });

            modelBuilder.Entity<Trainer>().HasData(new Trainer
            {
                TrainerId = 2,
                TrainerName = "AveragedPerceptronOva",
                TrainerType = "MulticlassClassificationTrainer",
                OneVsAll = true
            });

            modelBuilder.Entity<Trainer>().HasData(new Trainer
            {
                TrainerId = 3,
                TrainerName = "AveragedPerceptronOva",
                TrainerType = "MulticlassClassificationTrainer",
                PairWiseCoupling = true
            });





         

            base.OnModelCreating(modelBuilder);
        }





    }
}
