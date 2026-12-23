namespace MVC2.Entites
{
    public class Member : GymUser
    {
        public string? photo { get; set; }

        public ICollection<MemberShip> MemberShips { get; set; } = default!;
    }
}
