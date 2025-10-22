using AutoMapper;
using EMC.Application.AppService.Models;
using EMC.Application.Common.Dtos;
using EMC.Application.Common.Requests;
using EMC.Application.Feature.User.Commands.CommandCreateUser;
using EMC.Application.Feature.User.Commands.CommandEmailConfirm;
using EMC.Application.Feature.User.Commands.CommandEmailResend;
using EMC.Application.Feature.User.Commands.CommandPasswordReset;
using EMC.Application.Feature.User.Commands.CommandUpdateUser;
using EMC.Application.Feature.User.Queries.QueriesLoguin;
using EMC.BuildingBlocks.Dtos;

namespace EMC.Application.Common.Mappings
{
    public class MappingProfileExtra : Profile
    {
        private static List<EmailAppModel> MapEmails(List<string>? emails)
        {
            return emails?.Select(e => new EmailAppModel { Email = e, Status = true, IsRegister = true }).ToList() ?? new();
        }

        private static List<PhoneAppModel> MapPhones(List<string>? phones)
        {
            return phones?.Select(p => new PhoneAppModel { Phone = p }).ToList() ?? new();
        }

        public MappingProfileExtra()
        {

            // .ForMember(dest => dest.CompanyId, opt => opt.MapFrom(src => src.CompanyId))

            CreateMap<CreateUserCommand, UserAppModel>()

                .ForMember(dest => dest.Person, opt => opt.MapFrom(src => src.Person))
                  .ForPath(dest => dest.Person.CompanyId, opt => opt.MapFrom(src => src.CompanyId));


            CreateMap<PersonRequest, PersonAppModel>()
            //.ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirtName))
            //.ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LastName))
            ////.ForMember(dest => dest.DocumentType, opt => opt.MapFrom(src => src.DocumentType))
            //.ForMember(dest => dest.DocumentNumber, opt => opt.MapFrom(src => src.DocumentNumber))
            .ForMember(dest => dest.Address, opt => opt.MapFrom(src =>
        src.Addres != null
            ? new List<AddresRequest> { src.Addres }
            : new List<AddresRequest>()))

            .ForMember(dest => dest.Emails, opt => opt.MapFrom(src => new List<EmailAppModel>
            {
                new EmailAppModel
                {
                    Email = src.Email ,
                    Status = true,
                    IsRegister = true,
                    IsValid=false
                }
            }))
            .ForMember(dest => dest.Phones, opt => opt.MapFrom(src => new List<PhoneAppModel>
            {
                new PhoneAppModel
                {
                    Phone =  src.Phone,
                    Status = true,
                    IsRegister = true,
                    IsValid=false
                }
            }));



            CreateMap<UpdateUserCommand, UserAppModel>()
    .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => Guid.Parse(src.UserId)))
    .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName))
    .ForMember(dest => dest.Person, opt => opt.MapFrom(src => src.Person))//ojo este person es de tipo PersonRequestUpdate

    .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.Person.FirtName)) // esto no puedo hacer por que viene de person public string FirstName => Person?.FirstName ?? string.Empty;

    .ForMember(dest => dest.Roles, opt => opt.Ignore() // si no viene en el request  
    );
            CreateMap<PersonRequestUpdate, PersonAppModel>()
         .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirtName))
         .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LastName))
         //.ForMember(dest => dest.DocumentType, opt => opt.MapFrom(src => src.DocumentType))
         //.ForMember(dest => dest.DocumentNumber, opt => opt.MapFrom(src => src.DocumentNumber))
        .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src.Addres))
.ForMember(dest => dest.KindsAppModel, opt => opt.MapFrom(src => src.PersonKindRequests))
        .ForMember(dest => dest.Emails, opt => opt.MapFrom(src => MapEmails(src.Email)))
    .ForMember(dest => dest.Phones, opt => opt.MapFrom(src => MapPhones(src.Phone)))
    .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirtName));


            CreateMap<PersonKindRequest, PersonKindsAppModel>()
    .ForMember(dest => dest.PersonTypeId, opt => opt.MapFrom(src => src.PersontType))
    .ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.Status))
    .ForMember(dest => dest.CompanyPersonTypeId, opt => opt.Ignore())
    .ForMember(dest => dest.PersonKindId, opt => opt.Ignore())
    .ForMember(dest => dest.Valor, opt => opt.Ignore())
    .ForMember(dest => dest.PIN, opt => opt.Ignore());

            CreateMap<AddresRequest, AddressAppModel>()
    .ForMember(dest => dest.AddressId, opt => opt.MapFrom(src => src.AddressId))
    .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.CityId))
    .ForMember(dest => dest.Floor, opt => opt.MapFrom(src => src.Floor))
    .ForMember(dest => dest.FloorLetter, opt => opt.MapFrom(src => src.FloorLetter))
    .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.StreetName))
    .ForMember(dest => dest.StreetNumber, opt => opt.MapFrom(src => src.StreetNumber))
    .ForMember(dest => dest.ZipCode, opt => opt.MapFrom(src => src.ZipCode))
    .ForMember(dest => dest.Complement, opt => opt.MapFrom(src => src.Complement))
    .ForMember(dest => dest.IsCreate, opt => opt.MapFrom(_ => true))
    .ForMember(dest => dest.IsFavorit, opt => opt.MapFrom(_ => true));



            CreateMap<PasswordResetCommand, PasswordResetDTO>()
                 .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
                 .ForMember(dest => dest.Token, opt => opt.MapFrom(src => src.Token))
                 .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.UserId))
                 .ForMember(dest => dest.Password, opt => opt.MapFrom(src => src.passwordRequest.Password))
                 .ForMember(dest => dest.ConfirmPassword, opt => opt.MapFrom(src => src.passwordRequest.ConfirmPassword));


            CreateMap<LoguinUserQueries, LoginDTO>();
            /*
            CreateMap<EmailResendCommand, UserEmailDto>()
     .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email));

            CreateMap<EmailConfirmCommand, UserEmailDto>()
  .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
  .ForMember(dest=>dest.Token,opt=>opt.MapFrom(src=>src.Token));*/
            

        }
    }
}
