using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using System.Xml.Xsl;
using Lab.Models;
using Lab.Strategies;

namespace Lab.Services
{
    public class ParliamentService
    {
        private string _path;
        public Strategy Strategy { get; set; }

        public ParliamentService(string path)
        {
            _path = path;
            Strategy = new LinqSearch();
        }

        public List<ParliamentMember> Find(SearchFilter filter)
        {
            return Strategy.Search(filter, _path);
        }

        public (List<string> Faculties, List<string> Specialties, List<string> Names, List<string> Times) GetFilterOptions()
        {
            var doc = XDocument.Load(_path);

            var faculties = doc.Descendants("Faculty")
                        .Select(x => x.Attribute("name")?.Value)
                        .Where(x => x != null).Distinct().ToList();

            var specialities = doc.Descendants("Member")
                        .Select(x => x.Attribute("Speciality")?.Value)
                        .Where(x => x != null).Distinct().ToList();

            var names = doc.Descendants("Member")
                        .Select(x => x.Attribute("FullName")?.Value)
                        .Where(x => x != null).Distinct().ToList();

            var times = doc.Descendants("Member")
                        .Select(x => x.Attribute("EventTime")?.Value)
                        .Where(x => x != null).Distinct().ToList();

            return (faculties, specialities, names, times);
        }

        public void TransformToHtml(string xslPath, string htmlPath)
        {
            XslCompiledTransform xslt = new XslCompiledTransform();
            xslt.Load(xslPath);
            xslt.Transform(_path, htmlPath);
        }
    }
}
