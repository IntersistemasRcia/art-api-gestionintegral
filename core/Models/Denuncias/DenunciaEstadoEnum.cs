using System.Runtime.Serialization;

namespace core.Models.Denuncias;

public enum DenunciaEstadoEnum
{
    [EnumMember(Value = "Borrador")]
    Borrador,
    [EnumMember(Value = "Pendiente")]
    Pendiente,
    [EnumMember(Value = "Validada")]
    Validada,
    [EnumMember(Value = "Rechazada")]
    Rechazada,
    [EnumMember(Value = "Pendiente de información")]
    PendienteDeInformacion,
    [EnumMember(Value = "Transferida")]
    Transferida
}
