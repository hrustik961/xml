using Lab2Xml.Models;
using System.Xml.Linq;

namespace Lab2Xml.Strategies
{
    public class LinqXmlStrategy : IXmlParsingStrategy
    {
        public List<Scientist> Parse(string filePath, Scientist criteria)
        {
            var doc = XDocument.Load(filePath);
            var query = from s in doc.Descendants("Scientist")
                        let scientist = new Scientist
                        {
                            Name = ((string)s.Element("Name"))?.Trim(),
                            Faculty = ((string)s.Element("Faculty"))?.Trim(),
                            Department = ((string)s.Element("Department"))?.Trim(),
                            Degree = ((string)s.Element("Degree"))?.Trim(),
                            Title = ((string)s.Element("Title"))?.Trim(),
                            TitleDate = ((string)s.Element("TitleDate"))?.Trim()
                        }
                        where (string.IsNullOrEmpty(criteria.Name) || (scientist.Name != null && scientist.Name.Contains(criteria.Name, StringComparison.OrdinalIgnoreCase))) &&
                              (string.IsNullOrEmpty(criteria.Faculty) || (scientist.Faculty != null && scientist.Faculty.Equals(criteria.Faculty, StringComparison.OrdinalIgnoreCase))) &&
                              (string.IsNullOrEmpty(criteria.Degree) || (scientist.Degree != null && scientist.Degree.Equals(criteria.Degree, StringComparison.OrdinalIgnoreCase)))
                        select scientist;

            return query.ToList(); 
        }
    }
}