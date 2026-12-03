using Agridron.Backend.API.Shared.Application.Model;
using Agridron.Backend.API.Shared.Domain.Model.Exceptions;
using Agridron.Backend.API.Shared.Domain.Repositories;
using Agridron.Backend.API.WeatherIntegration.Application.CommandServices;
using Agridron.Backend.API.WeatherIntegration.Domain.Model.Aggregates;
using Agridron.Backend.API.WeatherIntegration.Domain.Model.Commands;
using Agridron.Backend.API.WeatherIntegration.Domain.Model.Errors;
using Agridron.Backend.API.WeatherIntegration.Domain.Repositories;

namespace Agridron.Backend.API.WeatherIntegration.Application.Internal.CommandServices;

/// <summary>
///     Use cases that change weather records.
/// </summary>
internal sealed class WeatherRecordCommandService(
    IWeatherRecordRepository weatherRecordRepository,
    IUnitOfWork unitOfWork) : IWeatherRecordCommandService
{
    public async Task<Result<WeatherRecord>> Handle(
        CreateWeatherRecordCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        try
        {
            var weatherRecord = new WeatherRecord(
                command.MissionId,
                command.MissionCode,
                command.ParcelId,
                command.ParcelName,
                command.Latitude,
                command.Longitude,
                command.Temperature,
                command.Humidity,
                command.WindSpeed,
                command.Precipitation,
                command.PrecipitationProbability,
                command.ObservedAt);

            if (await weatherRecordRepository.ExistsByMissionIdAsync(weatherRecord.MissionId, cancellationToken))
            {
                return Result<WeatherRecord>.Failure(
                    WeatherIntegrationErrors.WeatherRecordAlreadyExists(weatherRecord.MissionId));
            }

            await weatherRecordRepository.AddAsync(weatherRecord, cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);

            return Result<WeatherRecord>.Success(weatherRecord);
        }
        catch (DomainException exception)
        {
            return Result<WeatherRecord>.Failure(exception.Error);
        }
    }
}
