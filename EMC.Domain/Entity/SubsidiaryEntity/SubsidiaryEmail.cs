namespace EMC.Domain.Entity.SubsidiaryEntity
{
    public class SubsidiaryEmail
    {

        public int Id { get; set; }
        public Guid SubsidiaryId { get; set; }
        public Subsidiary Subsidiary { get; set; } // sepuede repetir una person puede tener muchos emails

        public int EmailId { get; set; }
        public Email Email { get; set; }    //no puede repetir para la misma person 

        public bool Favorite { get; set; }
        public bool IsValid { get; set; }
    }
}
