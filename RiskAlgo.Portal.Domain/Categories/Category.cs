using RiskAlgo.SharedKernel.Domain;

namespace RiskAlgo.Portal.Domain.Categories;

public class Category : EntityBase<Guid>
{
    public string Name { get; set; }
    public string Description { get; set; }

}
