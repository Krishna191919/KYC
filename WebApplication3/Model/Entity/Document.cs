namespace WebApplication3.Model.Entity
{
    public class Document
    {
        public int Id { get; set; }
        public required string CitizenshipNumber { get; set; }
        public required string IssuedDate { get; set; }

        // Navigation back to PersonalInfo
        public Personalinfo? Personalinfo { get; set; }
    }
}