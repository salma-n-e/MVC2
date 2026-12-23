namespace MVC2.Entites
{
    public class Session : BaseEntity
    {
        public string description { get; set; } = default!;
        public int capacity { get; set; }
        public DateTime startDate { get; set; }
        public DateTime endDate { get; set; }

        public int TrainerId { get; set; }
        public Trainer Trainer { get; set; } = default!;
    }
}
