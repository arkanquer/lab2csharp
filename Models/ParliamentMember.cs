namespace Lab.Models
{
    public class ParliamentMember
    {
        public string FullName { get; set; }
        public string Faculty { get; set; }
        public string Speciality { get; set; }
        public string EventTime { get; set; }

        public override string ToString()
        {
            return $"{FullName} - {Faculty} - {Speciality} - {EventTime}";
        }
    }
}
