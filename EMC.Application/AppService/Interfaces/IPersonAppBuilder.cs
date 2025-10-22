using EMC.Application.AppService.Models;
using EMC.Application.Common.Requests;
using EMC.Domain.Entity;

namespace EMC.Application.AppService.Interfaces
{
    public interface IPersonAppBuilder
    {
        Task<PersonAppModel> Build(CompanyPerson person );
        Task<PersonAppModel> MapToPersonAppModelAsync(Guid companyId, PersonRequest person);
   
    }

}
