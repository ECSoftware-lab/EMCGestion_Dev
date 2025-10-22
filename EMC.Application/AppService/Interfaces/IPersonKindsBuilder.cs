using EMC.Application.AppService.Models;
using EMC.Domain.Entity;

namespace EMC.Application.AppService.Interfaces
{
    public interface IPersonKindsBuilder
    {
        List<PersonKindsAppModel> Build(ICollection<PersonKinds>? kindsToUse);
        List<PersonKindsAppModel> Build(ICollection<PersonKindsAppModel>? kindsToUse);
    }
}
