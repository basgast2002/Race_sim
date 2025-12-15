namespace Model
{
    public class Section
    {
        public SectionTypes SectionType;

        public static int SectionLength = 56;

        public Section(SectionTypes section)
        {
            SectionType = section;
        }
    }

    public enum SectionTypes
    {
        Straight,

        LeftCorner,

        RightCorner,

        StartGrid,

        Finish
    }
}