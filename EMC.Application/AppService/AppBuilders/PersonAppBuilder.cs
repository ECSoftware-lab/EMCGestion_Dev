using EMC.Application.AppService.Interfaces;
using EMC.Application.AppService.Models;
using EMC.Application.Common.Requests;
using EMC.BuildingBlocks.Dtos;
using EMC.Domain.Entity;

namespace EMC.Application.AppService.AppBuilders
{
    public class PersonAppBuilder : IPersonAppBuilder
    {
        private readonly IPersonKindsBuilder _personKindsBuilder;
        private readonly IPersonAttributeManagerFactory _managerFactory;
        public PersonAppBuilder(IPersonKindsBuilder personKindsBuilder,
                                IPersonAttributeManagerFactory managerFactory)
        {
            _personKindsBuilder = personKindsBuilder;
            _managerFactory = managerFactory;
        }
        #region private methods
        private List<AddressAppModel> BuildAddresses(ICollection<CompanyPersonAddress>? addressToUse)
        {
            return addressToUse?.Select(a => new AddressAppModel
            {
                AddressId = a.AddressId.ToString(),
                IsFavorit = a.Favorite,
                Status = a.Status,
                IsCreate = a.IsRegister,
            }).ToList() ?? new();
        }
        private List<PhoneAppModel> BuildPhones(ICollection<CompanyPersonPhone>? phoneToUse)
        {
            return phoneToUse?.Select(pk => new PhoneAppModel
            {
                Phone = $"{pk.Phone.Prefix}-{pk.Phone.Number}",
                Favorite = pk.Favorite,
                IsRegister = pk.IsRegister,
                IsValid = pk.IsValid,
                Status = pk.Status,
                IdPhone = pk.Id,

            }).ToList() ?? new();
        }

        private List<EmailAppModel> BuildEmails(ICollection<CompanyPersonEmail>? emailToUse)
        {
            return emailToUse?.Select(pk => new EmailAppModel
            {
                Email = $"{pk.Email.EmailName}@{pk.Email.Domain}",
                Favorite = pk.Favorite,
                IsRegister = pk.IsRegister,
                IsValid = pk.IsValid,
                IdEmail = pk.Id,
                Status = pk.Status,

            }).ToList() ?? new();
        }
        #endregion
        public async Task<PersonAppModel> Build(CompanyPerson companyPerson)
        {
            var attrManager = await _managerFactory.CreateAsync(companyPerson); //no esta funcionando bien
            var model = new PersonAppModel
            {
                PersonId = companyPerson.Id,
                CompanyId = companyPerson.CompanyId,
                Document = companyPerson.Person?.DNI ?? string.Empty,
                Attributes = attrManager.BuildAppModelList(),
                FirstName = attrManager.GetValue<string>("FirstName") ?? string.Empty,
                LastName = attrManager.GetValue<string>("LastName") ?? string.Empty,
                Phones = BuildPhones(companyPerson.PersonPhones),
                Emails = BuildEmails(companyPerson.PersonEmails),
                Address = BuildAddresses(companyPerson.PersonAddress),
                KindsAppModel = _personKindsBuilder.Build(companyPerson.Kinds),
                Status = companyPerson.Person?.Status ?? false
            };

            return model;
        }

        public Task<PersonAppModel> MapToPersonAppModelAsync(Guid companyId, PersonRequest personRequest)
        {
            var model = new PersonAppModel
            {
                CompanyId = companyId,
                Document = personRequest.DocumentNumber,
                Emails = new List<EmailAppModel>
                {
                    new EmailAppModel
                    {
                        Email = personRequest.Email.ToLowerInvariant().Trim(),
                        IsRegister = true,
                        Status = true,
                        IsValid = false,
                        Favorite = true
                    }
                 },
                Phones = new List<PhoneAppModel>
                {
                    new PhoneAppModel
                    {
                        Phone = personRequest.Phone,
                        IsRegister = true,
                        Status = true,
                        IsValid = false,
                        Favorite = true,
                        Type=!string.IsNullOrEmpty( personRequest.PhoneType ) ? personRequest.PhoneType.ToLowerInvariant().Trim():"PERSONAL",

                    }
                },
                Attributes = personRequest.PersonAttributes.Select(attr => new PersonAttributeAppModel
                {
                    Key = attr.Key,
                    Value = attr.Value,
                    Label = string.Empty,
                    Type = string.Empty
                }).ToList(),
                Address = personRequest.Addres != null
              ? new List<AddressAppModel>
              {
                    new AddressAppModel
                    {
                        AddressId = personRequest.Addres.AddressId,
                        CityId = personRequest.Addres.CityId,
                        Street = personRequest.Addres.StreetName,
                        StreetNumber = personRequest.Addres.StreetNumber,
                        Floor = personRequest.Addres.Floor,
                        FloorLetter = personRequest.Addres.FloorLetter,
                        Complement = personRequest.Addres.Complement,
                        ZipCode = personRequest.Addres.ZipCode
                    }
              }
              : new List<AddressAppModel>(),

                CreateBy = 1,
                Status = true
            };

            return Task.FromResult(model);

        }
    }

}
