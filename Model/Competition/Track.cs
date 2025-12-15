using System.Collections.Generic;
using System.Linq;

namespace Model
{
    public class Track
    {
        public string Name;

        public LinkedList<Section> Sections { get; }

        public Track(string name, SectionTypes[] sections)
        {
            Sections = ConvertSectionTypes(sections);
            this.Name = name;
        }

        public LinkedList<Section> ConvertSectionTypes(SectionTypes[] sectionTypes)
        {
            LinkedList<Section> linkedListSections = new LinkedList<Section>();
            sectionTypes = sectionTypes.ToArray();
            for (int i = 0; i < sectionTypes.Length; i++)
            {
                linkedListSections.AddLast(new Section(sectionTypes[i]));
            }
            return linkedListSections;
        }
    }
}