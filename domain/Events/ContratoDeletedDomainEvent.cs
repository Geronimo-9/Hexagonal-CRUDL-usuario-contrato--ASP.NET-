using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UsersManagement.Domain.Models;

namespace UsersManagement.Domain.Events;

public sealed class ContratoDeletedDomainEvent : DomainEvent
{
    private const string DefaultEventName = "contrato.deleted";

    public Contrato Contrato { get; }

    public ContratoDeletedDomainEvent(Contrato contrato)
        : base(DefaultEventName)
    {
        Contrato = contrato ?? throw new ArgumentNullException(nameof(contrato));
    }

    public override IReadOnlyDictionary<string, string> Payload()
    {
        return new ReadOnlyDictionary<string, string>(new Dictionary<string, string>
        {
            ["idUsuario"] = Contrato.IdUsuario.Value,
            ["empresa"] = Contrato.Empresa.Value,
            ["empleado"] = Contrato.Empleado.Value,
            ["funciones"] = Contrato.Funciones.Value,
            ["monto"] = Contrato.Monto.ToString(),
            ["frecuenciaPago"] = Contrato.FrecuenciaPago.ToString(),
            ["fechaFirma"] = Contrato.FechaFirma.ToString(),
            ["fechaInicio"] = Contrato.FechaInicio.ToString(),
            ["fechaFin"] = Contrato.FechaFin.ToString(),
            ["estado"] = Contrato.Estado.ToString()
        });
    }
}
