using EMC.BuildingBlocks.Dtos;
using EMC.BuildingBlocks.Static;

namespace EMC.Application.AppService.Models
{
    public class PersonAppModel
    {
             
        public Guid CompanyId { get; set; }
        public Guid PersonId { get; set; }//companyPersonId
        public int CompanyNumber { get; set; } 
        public string Document { get; set; }
        public List<PhoneAppModel>? Phones { get; set; } = new();
        public List<EmailAppModel>? Emails { get; set; } = new();
        public List<PersonAttributeAppModel> Attributes { get; set; } = new(); 
        public List<PersonKindsAppModel>? KindsAppModel { get; set; } = new();
        public List<AddressAppModel>? Address { get; internal set; } = new();
        public int CreateBy { get; set; } 
        public bool Status { get; internal set; }

        public int IdEmployed => KindsAppModel
       ?.FirstOrDefault(e => e.PersonTypeId == EMCConstants.PersonTypeConst.Empleado)
       ?.PersonKindId ?? 0;

        public string PIN  => KindsAppModel
       ?.FirstOrDefault(e => e.PersonTypeId == EMCConstants.PersonTypeConst.Empleado)
       ?.PIN ?? string.Empty;
        public int IdCustomer => KindsAppModel
        ?.FirstOrDefault(e => e.PersonTypeId == EMCConstants.PersonTypeConst.Cliente)
        ?.PersonKindId ?? 0;
        public int IdProveedor { get; internal set; }
       
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
       // public string LastName personAppModel?.Attributes?.FirstOrDefault(a => a.Key == "photo")?.Value ?? string.Empty
    }
}
