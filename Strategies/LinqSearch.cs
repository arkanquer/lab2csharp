using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Lab.Models;

namespace Lab.Strategies
{
    public class LinqSearch : Strategy
    {
        public List<ParliamentMember> Search(SearchFilter filter, string filePath)
        {
            var doc = XDocument.Load(filePath);

            var query = doc.Descendants("Member").Select(m => new
            {
                Member = m,
                FacultyName = m.Parent?.Attribute("name")?.Value
            });

            if (!string.IsNullOrEmpty(filter.Faculty))
                query = query.Where(x => x.FacultyName == filter.Faculty);
            if (!string.IsNullOrEmpty(filter.Speciality))
                query = query.Where(x => x.Member.Attribute("Speciality")?.Value == filter.Speciality);
            if (!string.IsNullOrEmpty(filter.FullName))
                query = query.Where(x => x.Member.Attribute("FullName")?.Value == filter.FullName);
            if (!string.IsNullOrEmpty(filter.EventTime))
                query = query.Where(x => x.Member.Attribute("EventTime")?.Value == filter.EventTime);

            return query.Select(x => new ParliamentMember
            {
                FullName = x.Member.Attribute("FullName")?.Value,
                Faculty = x.FacultyName,
                Speciality = x.Member.Attribute("Speciality")?.Value,
                EventTime = x.Member.Attribute("EventTime")?.Value
            }).ToList();
        }
    }
}
