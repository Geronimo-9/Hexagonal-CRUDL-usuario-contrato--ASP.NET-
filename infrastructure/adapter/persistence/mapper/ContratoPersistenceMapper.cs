using UsersManagement.Domain.Enums;
using UsersManagement.Domain.Models;
using UsersManagement.Domain.ValueObjects;
using UsersManagement.Domain.ValueObjects.Contrato;
using Jcaa.UsersManagement.Infrastructure.Adapter.Persistence.Dto;
using Jcaa.UsersManagement.Infrastructure.Adapter.Persistence.Entity;
using MySqlConnector;

namespace Jcaa.UsersManagement.Infrastructure.Adapter.Persistence.Mapper;

public static class ContratoPersistenceMapper
{
    public static ContratoPersistenceDto FromModelToDto(Contrato contrato) =>
        new(
            contrato.Id,
            contrato.IdUsuario.Value,
            contrato.Empresa.Value,
            contrato.Empleado.Value,
            contrato.Funciones.Value,
            contrato.Monto.Value,
            contrato.FrecuenciaPago.ToString(),
            contrato.FechaFirma.Value,
            contrato.FechaInicio.Value,
            contrato.FechaFin.Value,
            contrato.Estado.ToString(),
            null,
            null);

    public static ContratoEntity FromReaderToEntity(MySqlDataReader reader) =>
        new(
            reader.GetInt32("id"),
            reader.GetValue(reader.GetOrdinal("id_usuario")).ToString()!,
            reader.GetString("empresa"),
            reader.GetString("empleado"),
            reader.GetString("funciones"),
            reader.GetDecimal("monto"),
            reader.GetString("frecuencia_pago"),
            reader.GetDateOnly("fecha_firma"),
            reader.GetDateOnly("fecha_inicio"),
            reader.GetDateOnly("fecha_fin"),
            reader.GetString("estado"),
            GetNullableTimestampAsString(reader, "created_at"),
            GetNullableTimestampAsString(reader, "updated_at"));

    public static Contrato FromEntityToModel(ContratoEntity entity) =>
        new(
            entity.Id,
            new UserId(entity.IdUsuario),
            new Empresa(entity.Empresa),
            new Empleado(entity.Empleado),
            new Funciones(entity.Funciones),
            new Monto(entity.Monto),
            Enum.Parse<FrecuenciaPago>(entity.FrecuenciaPago, ignoreCase: true),
            new FechaFirma(entity.FechaFirma),
            new FechaInicio(entity.FechaInicio),
            new FechaFin(entity.FechaFin),
            Enum.Parse<Estado>(entity.Estado, ignoreCase: true));

    public static Contrato FromReaderToModel(MySqlDataReader reader) =>
        FromEntityToModel(FromReaderToEntity(reader));

    public static async Task<IReadOnlyList<Contrato>> FromReaderToModelListAsync(
        MySqlDataReader reader,
        CancellationToken cancellationToken = default)
    {
        var contratos = new List<Contrato>();
        while (await reader.ReadAsync(cancellationToken))
        {
            contratos.Add(FromReaderToModel(reader));
        }

        return contratos;
    }

    private static string? GetNullableTimestampAsString(MySqlDataReader reader, string columnName)
    {
        var ordinal = reader.GetOrdinal(columnName);
        if (reader.IsDBNull(ordinal))
        {
            return null;
        }

        var value = reader.GetValue(ordinal);
        return value is DateTime dateTime ? dateTime.ToString("O") : value.ToString();
    }
}

