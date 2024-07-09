# Football Score Prediction

A .NET Core application that uses machine learning to predict football match results and manage statistical data from various sources. Features an automated ML pipeline with PFI (Permutation Feature Importance) testing, model training, and quality control.

## Overview

This application collects football match data and betting odds from external sources (primarily OddsPortal), trains machine learning models using ML.NET, and provides comprehensive quality control mechanisms. The system includes an automated pipeline for feature testing, model optimization, and performance evaluation.

## Key Features

- **Automated ML Pipeline**: Complete automated workflow from data collection to model deployment
- **PFI (Permutation Feature Importance) Testing**: Advanced feature importance analysis and optimization
- **Multi-Model Training**: Support for various ML.NET trainers with automated selection
- **Quality Control System**: Comprehensive model validation and performance monitoring
- **OddsPortal Integration**: Automated data collection from OddsPortal using Puppeteer
- **Background Job Processing**: Hangfire-powered job scheduling and execution
- **Dynamic Feature Engineering**: Runtime feature creation and testing
- **Real-time Data Updates**: Live match link processing and odds collection

## Architecture

### Core Components
- **Data Layer**: Entity Framework Core with SQL Server
- **ML Pipeline**: Automated model training and testing workflow
- **Background Processing**: Hangfire for job orchestration
- **Web Scraping**: Puppeteer for OddsPortal data collection
- **Quality Control**: Automated model validation and testing

### Machine Learning Pipeline

The application implements a sophisticated ML pipeline with the following stages:

#### 1. Data Collection & Preparation
- **OddsPortal Scraping**: Automated collection of match data, odds, and statistics
- **Data Validation**: Quality checks and data cleaning
- **Feature Engineering**: Dynamic feature creation from raw match data

#### 2. PFI (Permutation Feature Importance) Testing
```
PFI Test → Best Trainer Selection → Training Time Optimization → 
Season Testing → Top Feature Analysis → Seed Testing → Fine-Tuning
```

- **Initial PFI Test**: Baseline feature importance analysis
- **Trainer Selection**: Tests multiple ML.NET trainers (LbfgsMaximumEntropy, FastForestOva, LightGbm, etc.)
- **Training Time Optimization**: Determines optimal training duration
- **Season Analysis**: Evaluates performance across different seasons
- **Top Feature Testing**: Identifies most important features for predictions
- **Seed Testing**: Multiple seed iterations for model stability
- **Fine-Tuning**: Parameter optimization for best performance

#### 3. Model Training & Validation
- **Automated Model Training**: Configurable training parameters
- **Cross-Validation**: Multiple test seasons and validation approaches
- **Performance Metrics**: Accuracy tracking and ROI analysis
- **Model Persistence**: Automatic saving of high-performing models

#### 4. Quality Control & Testing
- **Blind Testing**: Models tested on unseen future data
- **Performance Monitoring**: Continuous accuracy tracking
- **Model Comparison**: Automated comparison of different approaches
- **Statistical Validation**: Comprehensive testing frameworks

## Supported Predictions

### Match Results
- **Full-Time Result**: Win/Draw/Loss predictions
- **Goal Score**: Exact score predictions
- **Over/Under**: Goal total predictions
- **Both Teams to Score**: BTTS predictions
- **Clean Sheets**: Team clean sheet predictions

### Supported Leagues
- English Premier League (E0)
- English Championship (E1)
- Spanish La Liga (LL)
- German Bundesliga (BL)
- Italian Serie A (SA)
- French Ligue 1 (L1)
- UEFA Champions League (CL)
- EFL Cup (EFL)

## Technology Stack

- **.NET Core 3.1**: Main application framework
- **ML.NET**: Machine learning framework with multiple trainers
- **Entity Framework Core**: Data access and ORM
- **Hangfire**: Background job processing and pipeline orchestration
- **PuppeteerSharp**: Web scraping for OddsPortal integration
- **SQL Server**: Primary database for data storage
- **Serilog**: Comprehensive logging to database
- **AutoMapper**: Object mapping between layers

## ML.NET Trainers Supported

The system tests multiple ML.NET trainers automatically:
- LbfgsMaximumEntropy
- FastForestOva
- LbfgsLogisticRegressionOva
- LightGbm
- SdcaMaximumEntropy
- FastTreeOva

## Setup & Installation

### Prerequisites
- .NET Core 3.1 SDK
- SQL Server (2016 or later)
- Chrome browser (for web scraping)

### Database Configuration
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=your_server;Database=FootballScorePredictionDb;...",
    "HangfireConnection": "Server=your_server;Database=HangFireDB;..."
  }
}
```

### Working Directory Setup
```json
{
  "Directories": {
    "RootWorkingDirectory": "D:\\FootballScorePrediction\\Working-Directory\\"
  }
}
```

### Installation Steps
1. Clone the repository
2. Update connection strings in appsettings.json
3. Run `dotnet restore`
4. Run `dotnet ef database update`
5. Configure working directory path
6. Install Chrome browser for web scraping

## Usage

### Starting the Application
```bash
dotnet run
```

### API Endpoints

#### Main Pipeline Initialization
```http
GET /JobInit
```
Starts the automated ML pipeline and data collection processes.

**Response**: `true` if successful

### Common Code Snippets

#### Initialize PFI Job Configuration
```csharp
PFIProccessingJob pfiJob = new PFIProccessingJob
{
    LabelName = "FullTimeResult",
    StoredProcedureName = "OP_Result_Stats_Train",
    PFIIterations = 200,
    NoMainSeedsToTest = 50,
    TrainerId = 2,
    LeagueId = "E0",
    BlindTestSeasonId = "2223",
    TestSeasonId = "1819",
    MinSaveScore = 0.52
};
```

#### Extract Season from URL Helper
```csharp
public static string ExtractSeasonFromURL(string url)
{
    string pattern = @"(\d{4}-\d{4})";
    Regex regex = new Regex(pattern);
    Match match = regex.Match(url);
    
    if (match.Success)
    {
        return match.Groups[1].Value;
    }
    return null;
}
```

#### Get Live Match Links
```csharp
List<string> matchLinks = await _oddsPortalDataImportService
    .GetOddsPortalLiveMatchLinksByLeagueId("E0");
```

#### Filter New Matches
```csharp
var matches = _oddsPortalService.GetAllMatches();
var existingMatchesList = matches.Select(x => x.OddsPortalMatchUrl).ToList();

var newLinks = matchLinks
    .Where(link => !existingMatchesList
        .Any(existingMatchUrl => existingMatchUrl.Contains(link)))
    .ToList();
```

### Pipeline Configuration

Example PFI job configuration:
```csharp
PFIProccessingJob pfiJob = new PFIProccessingJob
{
    LabelName = "FullTimeResult",
    StoredProcedureName = "OP_Result_Stats_Train", 
    PFIIterations = 200,
    NoMainSeedsToTest = 50,
    TrainerId = 2,
    LeagueId = "E0",
    BlindTestSeasonId = "2223",
    TestSeasonId = "1819",
    MinSaveScore = 0.52
};
```

## Automated Pipeline Workflow

### 1. Job Initialization
- Creates PFI processing jobs
- Configures training parameters
- Sets up Hangfire job chains

### 2. Feature Testing Pipeline
```
InitializeJobs() → PFITest() → GetBestTrainer() → 
GetOptimumTrainingTime() → GetBestTestSeason() → 
GetPFITopFeature() → RunPFISeedTest() → RunPFIFineTuneTest()
```

### 3. Background Jobs
- **Data Collection**: Scheduled OddsPortal scraping
- **Model Training**: Automated ML model creation
- **Quality Testing**: Continuous model validation
- **Performance Monitoring**: Accuracy tracking and reporting

### 4. Data Processing Workflow
```csharp
// 1. Get live match links
List<string> matchLinks = await _oddsPortalDataImportService
    .GetOddsPortalLiveMatchLinksByLeagueId("E0");

// 2. Clean up incomplete matches
var matchesToDelete = _oddsPortalService.GetAllMatches()
    .Where(x => x.FullTimeResult == null);

// 3. Filter new matches
var newLinks = matchLinks.Where(link => !existingUrls.Contains(link));

// 4. Process each new match
foreach (var link in newLinks)
{
    var match = await _oddsPortalDataImportService
        .ProcessOddsPortalmatchLink(link, bookies);
    
    // Validate required data
    if (match.Team1Name != null &&
        match.OddsPortalAsianHandicapOdds != null &&
        match.OddsPortalBothTeamsScoreOdds != null &&
        /* ... other validations ... */)
    {
        // Save to database
        _oddsPortalService.SaveMatch(match);
    }
}
```

## Data Sources & Features

### OddsPortal Data Collection
- Match results and fixtures
- 1X2 betting odds (Win/Draw/Loss)
- Over/Under odds
- Asian Handicap odds
- Correct Score odds
- Both Teams to Score odds
- European Handicap odds

### Feature Engineering
Models use comprehensive features including:
- Historical match results
- Team performance statistics
- Head-to-head records
- Betting odds patterns
- Home/away performance
- Recent form data
- Goal scoring patterns
- Clean sheet statistics

### Sample Data Structures
```csharp
// OddsPortal Match Data
public class OddsPortalMatchDto
{
    public string Team1Name { get; set; }
    public string Team2Name { get; set; }
    public string SeasonId { get; set; }
    public int? Team1Score { get; set; }
    public int? Team2Score { get; set; }
    public string FullTimeResult { get; set; }
    public List<OddsPortalOneTwoOdds> OddsPortalOneTwoOdds { get; set; }
    public List<OddsPortalOverUnderOdds> OddsPortalOverUnderOdds { get; set; }
    // ... additional odds properties
}
```

## Model Performance & Quality Control

### Performance Metrics
- **Accuracy Percentage**: Overall prediction accuracy
- **ROI Analysis**: Return on investment for betting applications
- **Seasonal Performance**: Performance across different seasons
- **Feature Importance**: PFI-based feature ranking

### Quality Control Features
- **Blind Testing**: Models tested on completely unseen data
- **Cross-Validation**: Multiple validation approaches
- **Model Comparison**: Automated comparison of different models
- **Performance Monitoring**: Continuous tracking and alerting

### Quality Control Example
```csharp
// Quality control validation snippet
var validationStats = await _qualityControlService.QualityControl();

System.Diagnostics.Debug.WriteLine($"" +
    $"Correct Result Percent: {Math.Round((double)(validationStats.Sum(x => x.CorrectResult) * 100) / validationStats.Sum(x => x.TotalNoMatches), 2)}% " +
    $"Correct Score Percent: {Math.Round((double)(validationStats.Sum(x => x.CorrectScore) * 100) / validationStats.Sum(x => x.TotalNoMatches), 2)}%");
```

## Project Structure

```
FootballScorePrediction/
├── FootballScorePrediction/              # Main web application
│   ├── Controllers/                      # API controllers
│   │   └── JobInitController.cs          # Main pipeline controller
│   ├── PipelineHelpers/                  # Pipeline infrastructure
│   │   ├── IAwaitablePipeline.cs         # Pipeline interface
│   │   └── TPLDataflowSteppedAsyncFinal.cs # TPL Dataflow implementation
│   └── Quality-Control-Test-1/           # Quality control tests
├── FootballScorePrediction.Data.Local/   # Data access layer
│   ├── Context/                          # EF Core context
│   │   └── FootballScorePredictionContext.cs
│   ├── Domain/                           # Entity models
│   │   ├── OddsPortal/                   # OddsPortal entities
│   │   ├── ModelTesting/                 # Model testing entities
│   │   ├── PFIJobSavedModel.cs          # Saved model entity
│   │   ├── PFIProccessingJob.cs         # Processing job entity
│   │   └── PFITest.cs                   # PFI test entity
│   ├── Repos/                            # Repository implementations
│   └── Migrations/                       # Database migrations
├── FootballScorePrediction.Services/     # Business logic services
│   ├── Providers/                        # Service implementations
│   │   ├── ExternalDataService.cs        # External data management
│   │   ├── JobSchedulingService.cs       # Background job scheduling
│   │   ├── OddsPortalService.cs          # OddsPortal operations
│   │   └── OddsPortalDataImportService.cs # Data import logic
│   ├── Dtos/                            # Data transfer objects
│   └── Interfaces/                       # Service contracts
└── FootballScorePrediction.Services.Ml/  # ML-specific services
    ├── Providers/                        # ML service implementations
    │   ├── FeatureTestingService.cs      # PFI testing and optimization
    │   ├── ModelTrainingService.cs       # Model training workflows
    │   ├── ModelTestingService.cs        # Model validation
    │   ├── QualityControlService.cs      # Quality assurance
    │   └── PredictionService.cs          # Prediction generation
    ├── Helpers/                          # ML utilities
    │   ├── Helpers.cs                    # ML.NET helper functions
    │   └── DynamicTypeProperty.cs        # Runtime type creation
    └── Dtos/                            # ML-specific DTOs
```

## Key Classes & Services

### ML Pipeline Services
- **FeatureTestingService**: PFI testing and feature optimization
- **ModelTrainingService**: Model training and seed testing
- **ModelTestingService**: Model validation and testing
- **QualityControlService**: Quality assurance and monitoring
- **PredictionService**: Generates predictions using trained models

### Data Services
- **OddsPortalService**: OddsPortal integration and data management
- **OddsPortalDataImportService**: Web scraping and data import
- **ExternalDataService**: External data source management
- **JobSchedulingService**: Pipeline orchestration

### Utilities
- **MlHelpers**: ML.NET utilities and helper functions
- **DynamicType**: Runtime type creation for flexible features

## Development Workflows

### Adding a New League
1. Add league ID to supported leagues list
2. Update OddsPortal scraping configuration
3. Test data collection for the new league
4. Train models with the new data
5. Validate prediction accuracy

### Model Optimization Workflow
1. Run PFI tests to identify important features
2. Test different ML.NET trainers
3. Optimize training parameters
4. Validate on blind test data
5. Deploy high-performing models

### Debugging Data Collection Issues
```csharp
// Check for incomplete matches
var incompleteMatches = _oddsPortalService.GetAllMatches()
    .Where(x => x.FullTimeResult == null && x.Team1Score == null)
    .ToList();

// Validate required odds data
bool IsValidMatch(OddsPortalMatchDto match) =>
    match.Team1Name != null &&
    match.OddsPortalAsianHandicapOdds != null &&
    match.OddsPortalBothTeamsScoreOdds != null &&
    match.OddsPortalCorrectScoreOdds != null &&
    match.OddsPortalOneTwoOdds != null;
```
