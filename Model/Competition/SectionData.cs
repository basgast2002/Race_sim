namespace Model
{
    public class SectionData
    {
        public IParticipant left { get; set; }

        public IParticipant right { get; set; }

        public int distanceRight { get; set; }

        public int distanceLeft { get; set; }
    }
}