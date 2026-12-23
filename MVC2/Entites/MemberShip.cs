using System.ComponentModel.DataAnnotations.Schema;

namespace MVC2.Entites
{
    public class MemberShip : BaseEntity
    {
        public int MemberId { get; set; }
        public Member Member { get; set; } = default!;
        public int PlanId { get; set; }
        public Plan Plan { get; set; } = default!;
        public DateTime startDate { get; set; }
        public DateTime endDate { get; set; }

        [NotMapped]
        public string status => startDate > DateTime.Now ?"UnComping"
                               : startDate <= DateTime.Now && endDate >= DateTime.Now ? "Ongoing"
                               : "Expired";

        [NotMapped]
        public bool isActive => startDate <= DateTime.Now && endDate >= DateTime.Now;
    }
}
