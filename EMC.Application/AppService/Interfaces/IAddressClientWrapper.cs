using EMC.Address.Protos;

namespace EMC.Application.AppService.Interfaces
{
    public interface IAddressClientWrapper
    {
        Task<CreateAddressResponse> CreateAddressAsync(CreateAddressRequest request); 
        Task<CreateListAddressResponse> CreateListAddressAsync(CreateListAddressRequest request);
        Task<AddressDto> GetAddressById(AddressByIdRequest request);
    }
}
