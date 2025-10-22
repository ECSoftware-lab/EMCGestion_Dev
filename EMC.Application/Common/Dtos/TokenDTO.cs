namespace EMC.Application.Common.Dtos
{
    public class TokenDTO
    {
        public string AccessToken { get; set; } = null!;
        public string RefreshToken { get; set; } = null!;
        public DateTime ExpireAt { get; set; }
    }

}
