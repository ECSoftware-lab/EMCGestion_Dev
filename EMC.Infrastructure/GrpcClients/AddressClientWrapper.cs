using Grpc.Net.Client;
using EMC.Address.Protos;
using Grpc.Core;
using EMC.Application.AppService.Interfaces;
using Microsoft.Extensions.Configuration;
namespace EMC.Infrastructure.GrpcClients
{
   
    public class AddressClientWrapper : IAddressClientWrapper
    {
        private readonly AddressProtoService.AddressProtoServiceClient _client;

        public AddressClientWrapper(HttpClient httpClient, IConfiguration config)
        {
            var url = config["Grpc:AddressServiceUrl"];

            var channel = GrpcChannel.ForAddress(url, new GrpcChannelOptions
            {
                HttpClient = httpClient
            });

            _client =new AddressProtoService.AddressProtoServiceClient(channel);
        }

        public async Task<CreateAddressResponse> CreateAddressAsync(CreateAddressRequest request)
        {
            try
            { 
                var result= await _client.CreateAddressAsync(request);
                return result;
            }
            catch (RpcException ex)
            { 
                throw new ApplicationException($"Error al llamar a CreateAddress: {ex.Status.Detail}", ex);
            }
            catch(Exception ex)
            {
                var t = ex;
            }
            return new CreateAddressResponse();
        }

        public async Task<CreateListAddressResponse> CreateListAddressAsync(CreateListAddressRequest request)
        {
            try
            {
                return await _client.CreateListAddressAsync(request);
            }
            catch (RpcException ex)
            {
                throw new ApplicationException($"Error al llamar a CreateAddressList: {ex.Status.Detail}", ex);
            }
        }   
        public async Task<AddressDto> GetAddressById(AddressByIdRequest request)
        {
            try
            {
                return await  _client.GetAddressByIdAsync(request);
            }
            catch (RpcException ex)
            { 
                throw new ApplicationException($"Error al llamar a GetAddressById: {ex.Status.Detail}", ex);
            }
        }
    }
}

