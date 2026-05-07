namespace WebApplication3.Model.Entity
{
    public class Guardian
    {
        public int Id { get; set; }
        public required string FatherName { get; set; }
        public required string MotherName { get; set; }

        // Navigation back to PersonalInfo
        public Personalinfo? Personalinfo { get; set; }
    }
}