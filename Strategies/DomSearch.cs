using System.Collections.Generic;
using System.Xml;
using Lab.Models;

namespace Lab.Strategies
{
    public class DomSearch : Strategy
    {
        public List<ParliamentMember> Search(SearchFilter filter, string filePath)
        {
            var results = new List<ParliamentMember>();
            var document = new XmlDocument();
            document.Load(filePath);

            foreach (XmlNode facultyNode in document.SelectNodes("//Faculty"))
            {
                string facName = facultyNode.Attributes["name"]?.Value;

                if (!string.IsNullOrEmpty(filter.Faculty) && facName != filter.Faculty)
                    continue;

                foreach (XmlNode memberNode in facultyNode.ChildNodes)
                {
                    if (memberNode.Name != "Member") continue;

                    string spec = memberNode.Attributes["Speciality"]?.Value;
                    string name = memberNode.Attributes["FullName"]?.Value;
                    string time = memberNode.Attributes["EventTime"]?.Value;

                    if (!string.IsNullOrEmpty(filter.Speciality) && spec != filter.Speciality)
                        continue;
                    if (!string.IsNullOrEmpty(filter.FullName) && name != filter.FullName)
                        continue;
                    if (!string.IsNullOrEmpty(filter.EventTime) && time != filter.EventTime)
                        continue;

                    results.Add(new ParliamentMember
                    {
                        FullName = name,
                        Faculty = facName,
                        Speciality = spec,
                        EventTime = time
                    });
                }
            }
            return results;
        }
    }
}
