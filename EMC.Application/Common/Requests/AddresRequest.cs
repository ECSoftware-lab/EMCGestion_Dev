namespace EMC.Application.Common.Requests
{
    public record AddresRequest(
            string? AddressId,
           int CityId, 
           string StreetName,
           string StreetNumber,
           string Floor,
           string FloorLetter,
           string Complement,
           string ZipCode
       );
} 