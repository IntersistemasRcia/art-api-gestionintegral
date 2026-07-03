using core.Contracts;
using core.Models;
using core.Specification;
using System.Linq.Expressions;

namespace core.Features.AfiliadosCuentaCorriente.Specs;

public class AfiliadosCuentaCorrienteParameters : BaseSpecificationParameters<AfiliadoCuentaCorriente>
{
    public Int64 CUIT { get; set; }
    public int Periodo { get; set; }

    public override Expression<Func<AfiliadoCuentaCorriente, bool>> GetCriteria()
    {
        return r => r.CuitContribuyente == CUIT && r.Periodo == Periodo;
    }

    public override ISpecification<AfiliadoCuentaCorriente>.OrderDetails StringToOrderDetails(string str)
    {
        return new()
        {
            Descending = str.StartsWith("-"),
            By = str.Replace("+", "").Replace("-", "") switch
            {
                "Periodo" => r => r.Periodo,
                _ => r => r.Interno
            }
        };
    }

}