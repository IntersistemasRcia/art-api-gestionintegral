using APIArt.core.Contracts;
using ArtApiGestionIntegral.core.Vms;
using MediatR;

namespace APIArt.logic.Features.Empresas.Commands.ParametroUpdate;

public class EmpresaParametroUpdateBody
{
    public required string Nombre { get; set; }
    public required string Valor { get; set; }
}

public class EmpresaParametroUpdateCommand : EmpresaParametroUpdateBody, IRequest<ParametroVm>
{
    public required int EmpresaId { get; set; }
}

public class EmpresaParametroUpdateCommandBuilder() : IBuilder<EmpresaParametroUpdateCommand>
{
    private int empresaId;
    private string nombre = string.Empty;
    private string valor = string.Empty;

    public EmpresaParametroUpdateCommandBuilder(EmpresaParametroUpdateBody body) : this()
        => WithNombre(body.Nombre).WithValor(body.Valor);

    public EmpresaParametroUpdateCommandBuilder WithEmpresaId(int empresaId)
    {
        this.empresaId = empresaId;
        return this;
    }
    public EmpresaParametroUpdateCommandBuilder WithNombre(string nombre)
    {
        this.nombre = nombre;
        return this;
    }
    public EmpresaParametroUpdateCommandBuilder WithValor(string valor)
    {
        this.valor = valor;
        return this;
    }
    public EmpresaParametroUpdateCommand Build() => new()
    {
        EmpresaId = empresaId,
        Nombre = nombre,
        Valor = valor,
    };
}
