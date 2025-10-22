namespace EMC.Domain.Entity.SubsidiaryEntity
{
    public class SubsidiaryPhone
    {
        public int Id { get; set; }

        public Guid SubsidiaryId { get; set; }
        public Subsidiary Subsidiary { get; set; } // sepuede repetir una person puede tener muchos emails

        public int PhoneId { get; set; }
        public Phone Phone { get; set; }    //no puede repetir para la misma person 

        public bool Favorite { get; set; }
        public bool IsValid { get; set; }
    }
}
