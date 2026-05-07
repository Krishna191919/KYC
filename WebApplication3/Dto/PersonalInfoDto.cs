namespace WebApplication3.Dto
{
    public class PersonalInfoDto
    {
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public required string PhoneNumber { get; set; }
        public required string Email { get; set; }
        public string? Status { get; set; }
    }
}