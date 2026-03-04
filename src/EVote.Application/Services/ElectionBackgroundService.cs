using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using EVote.Core.Interfaces;
using EVote.Core.Entities;

namespace EVote.Application.Services
{
    public class ElectionBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<ElectionBackgroundService> _logger;
        private readonly TimeSpan _checkInterval = TimeSpan.FromMinutes(5); // Check every 5 minutes

        public ElectionBackgroundService(IServiceProvider serviceProvider, ILogger<ElectionBackgroundService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Election Background Service started");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await ProcessElections();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred while processing elections");
                }

                await Task.Delay(_checkInterval, stoppingToken);
            }

            _logger.LogInformation("Election Background Service stopped");
        }

        private async Task ProcessElections()
        {
            using var scope = _serviceProvider.CreateScope();
            var electionRepository = scope.ServiceProvider.GetRequiredService<IElectionRepository>();
            var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

            var now = DateTime.UtcNow;
            var elections = await electionRepository.GetAllAsync();

            foreach (var election in elections)
            {
                var updated = false;

                // Auto-start elections that should be active
                if (election.IsPublished && !election.IsActive && election.StartDate <= now && election.EndDate > now)
                {
                    election.IsActive = true;
                    updated = true;
                    _logger.LogInformation("Auto-started election: {ElectionTitle} (ID: {ElectionId})", election.Title, election.Id);
                }

                // Auto-close elections that have ended
                if (election.IsActive && election.EndDate <= now)
                {
                    election.IsActive = false;
                    updated = true;
                    _logger.LogInformation("Auto-closed election: {ElectionTitle} (ID: {ElectionId})", election.Title, election.Id);
                }

                if (updated)
                {
                    electionRepository.Update(election);
                }
            }

            if (elections.Any())
            {
                await unitOfWork.CompleteAsync();
            }
        }
    }
}