namespace Entities
{
    public class Baker : Person, IParachutable
    {
        public int ExperienceYears { get; set; }

        public Baker(string firstName, string lastName, int experienceYears)
            : base(firstName, lastName)
        {
            ExperienceYears = experienceYears;
        }

        public string Bake()
        {
            return $"Baker {GetFullName()} is baking bread.";
        }

        public string JumpWithParachute()
        {
            return $"Baker {GetFullName()} is jumping with a parachute!";
        }

        public override string GetFullName()
        {
            return $"{FirstName} {LastName}";
        }
    }
}
