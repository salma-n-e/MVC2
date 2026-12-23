using MVC2.Entites.eunms;

namespace MVC2.Entites
{
    public class Trainer : GymUser
    {
        public DateTime hireDate { get; set; }
        public Specialities Speciality { get; set; }

        public ICollection<Session> Sessions { get; set; } = default!;
    }
}
