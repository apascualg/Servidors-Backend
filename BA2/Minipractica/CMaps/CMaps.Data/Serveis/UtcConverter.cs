using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Minipractica.CMaps.Data.Serveis;

public class UtcConverter() : ValueConverter<DateTime, DateTime>(
    v => v.ToUniversalTime(),
    v => DateTime.SpecifyKind(v, DateTimeKind.Utc));