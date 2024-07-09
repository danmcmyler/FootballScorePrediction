using AutoMapper;
using FootballScorePrediction.Data.Local;
using FootballScorePrediction.Data.Local.Context;
using FootballScorePrediction.Data.Local.IRepos;
using FootballScorePrediction.Data.Local.Repos;
using FootballScorePrediction.Services.AutoMapper;
using FootballScorePrediction.Services.Interfaces;
using FootballScorePrediction.Services.Ml.Helpers;
using FootballScorePrediction.Services.Ml.Interfaces;
using FootballScorePrediction.Services.Ml.Providers;
using FootballScorePrediction.Services.Providers;
using Hangfire;
using Hangfire.SqlServer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace FootballScorePrediction
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            var mappingConfig = new MapperConfiguration(mc =>
            {
                mc.AddProfile(new ServiceMappings());
               // mc.AddProfile(new MlMappings());

            });

            IMapper mapper = mappingConfig.CreateMapper();
            services.AddSingleton(mapper);

            services.AddScoped<IFeatureRepository, FeatureRepository>();
            services.AddScoped<IModelTestingRepository, ModelTestingRepository>();
            services.AddScoped<IPFIProccessingJobRepository, PFIProccessingJobRepository>();
            services.AddScoped<IPFIJobSavedResultModelRepository, PFIJobSavedResultModelRepository>();
            services.AddScoped<IOddsPortalRepository, OddsPortalRepository>();

            services.AddScoped<IPFITestRepository, PFITestRepository>();
            services.AddScoped<IJobSchedulingService, JobSchedulingService>();
            services.AddScoped<IFeatureTestingService, FeatureTestingService>();
            services.AddScoped<IModelTrainingService, ModelTrainingService>();
            services.AddScoped<IModelTestingService, ModelTestingService>();
            services.AddScoped<IPredictionService, PredictionService>();
            services.AddScoped<IExternalDataService, ExternalDataService>();
            services.AddScoped<IOddsPortalDataImportService, OddsPortalDataImportService>();
            services.AddScoped<IOddsPortalService, OddsPortalService>();
            services.AddScoped<IQualityControlService, QualityControlService>();

            


            services.AddScoped<IMlHelpers, MlHelpers>();

            services.AddHangfire(configuration => configuration
                   .SetDataCompatibilityLevel(CompatibilityLevel.Version_170)
                   .UseSimpleAssemblyNameTypeSerializer()
                   .UseRecommendedSerializerSettings()
                   
                   .UseSqlServerStorage(Configuration.GetConnectionString("HangfireConnection"), new SqlServerStorageOptions
                   {
                       CommandBatchMaxTimeout = TimeSpan.FromMinutes(5),
                       SlidingInvisibilityTimeout = TimeSpan.FromHours(6),
                       QueuePollInterval = TimeSpan.Zero,
                       UseRecommendedIsolationLevel = true,
                       DisableGlobalLocks = true
                   }));

            //services.AddDbContext<FootballScorePredictionContext>(options =>
            //   options.UseSqlServer(Configuration.GetConnectionString("DefaultConnection"),
            //    sqlServerOptions => sqlServerOptions.CommandTimeout(1200)));

            services.AddDbContext<FootballScorePredictionContext>(options =>
                        options.UseSqlServer(Configuration.GetConnectionString("DefaultConnection")),
             ServiceLifetime.Transient);

 


            services.AddAutoMapper(typeof(Startup));


            services.AddHangfireServer(options =>
            {
                options.Queues = new[] { "alienware-dev" };
                //options.WorkerCount = 1;
            });

            services.AddControllers();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            app.UseHangfireDashboard();

            app.UseRouting();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });

           
        }
    }
}
