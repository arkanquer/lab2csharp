using System.Collections.Generic;
using System.Xml;
using Lab.Models;

namespace Lab.Strategies
{
    public class SaxSearch : Strategy
    {
        public List<ParliamentMember> Search(SearchFilter filter, string filePath)
        {
            var results = new List<ParliamentMember>();
            string currentFaculty = "";

            using (var reader = XmlReader.Create(filePath))
            {
                while (reader.Read())
                {
                    if (reader.NodeType == XmlNodeType.Element)
                    {
                        if (reader.Name == "Faculty")
                        {
                            currentFaculty = reader.GetAttribute("name");
                        }
                        else if (reader.Name == "Member")
                        {
                            string speciality = reader.GetAttribute("Speciality");
                            string fullName = reader.GetAttribute("FullName");
                            string eventTime = reader.GetAttribute("EventTime");

                            bool matchFaculty = string.IsNullOrEmpty(filter.Faculty) || currentFaculty == filter.Faculty;
                            bool matchSpec = string.IsNullOrEmpty(filter.Speciality) || speciality == filter.Speciality;
                            bool matchName = string.IsNullOrEmpty(filter.FullName) || fullName == filter.FullName;
                            bool matchTime = string.IsNullOrEmpty(filter.EventTime) || eventTime == filter.EventTime;

                            if (matchFaculty && matchSpec && matchName && matchTime)
                            {
                                results.Add(new ParliamentMember
                                {
                                    FullName = fullName,
                                    Faculty = currentFaculty,
                                    Speciality = speciality,
                                    EventTime = eventTime
                                });
                            }
                        }
                    }
                }
            }
            return results;
        }
    }
}
