namespace Entities
{
    public class Entrepreneur : Person, IParachutable
    {
        public string CompanyName { get; set; }

        public Entrepreneur(string firstName, string lastName, string companyName)
            : base(firstName, lastName)
        {
            CompanyName = companyName;
        }

        public string ManageBusiness()
        {
            return $"Entrepreneur {GetFullName()} manages company '{CompanyName}'.";
        }

        public string JumpWithParachute()
        {
            return $"Entrepreneur {GetFullName()} is jumping with a parachute!";
        }

        public override string GetFullName()
        {
            return $"{FirstName} {LastName}";
        }
    }
}
