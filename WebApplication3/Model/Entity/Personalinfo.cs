namespace WebApplication3.Model.Entity
{
    public class Personalinfo
    {
        public int Id { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public int Age { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public required string PhoneNumber { get; set; }
        public required string Email { get; set; }
        public string? Status { get; set; }

        // One-to-One: each person has one Guardian
        public int? GuardianId { get; set; }
        public Guardian? Guardian { get; set; }

        // One-to-One: each person has one Document
        public int? DocumentId { get; set; }
        public Document? Document { get; set; }
    }
}