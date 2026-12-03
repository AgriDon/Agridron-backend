using Agridron.Backend.API.WeatherIntegration.Domain.Model.Aggregates;
using Agridron.Backend.API.WeatherIntegration.Domain.Model.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Agridron.Backend.API.WeatherIntegration.Infrastructure.Persistence.EntityFrameworkCore.Configuration;

/// <summary>
///     Entity Framework Core configuration for the <see cref="WeatherRecord" /> aggregate.
/// </summary>
/// <remarks>
///     The mission and the parcel belong to other bounded contexts, so they are stored as plain
///     indexed identifiers without foreign keys.
/// </remarks>
internal sealed class WeatherRecordConfiguration : IEntityTypeConfiguration<WeatherRecord>
{
    private static readonly ValueConverter<WeatherRecordId, long> WeatherRecordIdConverter =
        new(v => v.Value, v => new WeatherRecordId(v));

    public void Configure(EntityTypeBuilder<WeatherRecord> builder)
    {
        builder.ToTable("weather_records");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.Id)
            .HasColumnName("id")
            .HasConversion(WeatherRecordIdConverter)
            .ValueGeneratedOnAdd();

        builder.Property(r => r.MissionId)
            .HasColumnName("mission_id")
            .IsRequired();

        builder.Property(r => r.MissionCode)
            .HasColumnName("mission_code")
            .IsRequired()
            .HasMaxLength(WeatherRecord.MaxMissionCodeLength);

        builder.Property(r => r.ParcelId)
            .HasColumnName("parcel_id")
            .IsRequired();

        builder.Property(r => r.ParcelName)
            .HasColumnName("parcel_name")
            .IsRequired()
            .HasMaxLength(WeatherRecord.MaxParcelNameLength);

        builder.Property(r => r.Latitude)
            .HasColumnName("latitude")
            .IsRequired();

        builder.Property(r => r.Longitude)
            .HasColumnName("longitude")
            .IsRequired();

        builder.Property(r => r.Temperature)
            .HasColumnName("temperature")
            .IsRequired();

        builder.Property(r => r.Humidity)
            .HasColumnName("humidity")
            .IsRequired();

        builder.Property(r => r.WindSpeed)
            .HasColumnName("wind_speed")
            .IsRequired();

        builder.Property(r => r.Precipitation)
            .HasColumnName("precipitation")
            .IsRequired();

        builder.Property(r => r.PrecipitationProbability)
            .HasColumnName("precipitation_probability")
            .IsRequired();

        builder.Property(r => r.ObservedAt)
            .HasColumnName("observed_at")
            .IsRequired();

        builder.Property(r => r.RecordedAt)
            .HasColumnName("recorded_at")
            .IsRequired();

        builder.Property(r => r.AlertLevel)
            .HasColumnName("alert_level")
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Ignore(r => r.Alerts);

        builder.HasIndex(r => r.MissionId)
            .IsUnique()
            .HasDatabaseName("ux_weather_records_mission_id");

        builder.HasIndex(r => r.ParcelId)
            .HasDatabaseName("ix_weather_records_parcel_id");

        builder.HasIndex(r => r.RecordedAt)
            .HasDatabaseName("ix_weather_records_recorded_at");
    }
}
