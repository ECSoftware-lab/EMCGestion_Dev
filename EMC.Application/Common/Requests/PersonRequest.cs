namespace EMC.Application.Common.Requests
{
    public record PersonRequest
    (
            List<PersonAttributeRequest> PersonAttributes,
            //string DocumentType,
            string DocumentNumber,
            string Email,
            string Phone,
            string PhoneType,
            AddresRequest? Addres
        );
}
