using Lab2Xml.Models;
using System.Xml;

namespace Lab2Xml.Strategies
{
    public class DomXmlStrategy : IXmlParsingStrategy
    {
        public List<Scientist> Parse(string filePath, Scientist criteria)
        {
            var results = new List<Scientist>();
            var doc = new XmlDocument();
            doc.Load(filePath);

            foreach (XmlNode node in doc.SelectNodes("//Scientist"))
            {
                var s = new Scientist
                { 
                    Name = node["Name"]?.InnerText,
                    Faculty = node["Faculty"]?.InnerText,
                    Department = node["Department"]?.InnerText,
                    Degree = node["Degree"]?.InnerText,
                    Title = node["Title"]?.InnerText,
                    TitleDate = node["TitleDate"]?.InnerText
                };

                if (IsMatch(s, criteria))
                {
                    results.Add(s);
                }
            }
            return results;
        }

        private bool IsMatch(Scientist s, Scientist criteria)
        {
            bool nameMatch = string.IsNullOrEmpty(criteria.Name) ||
                             (s.Name != null && s.Name.Trim().Contains(criteria.Name.Trim(), StringComparison.OrdinalIgnoreCase));

            bool facultyMatch = string.IsNullOrEmpty(criteria.Faculty) ||
                                (s.Faculty != null && s.Faculty.Trim().Equals(criteria.Faculty.Trim(), StringComparison.OrdinalIgnoreCase));

            bool degreeMatch = string.IsNullOrEmpty(criteria.Degree) ||
                               (s.Degree != null && s.Degree.Trim().Equals(criteria.Degree.Trim(), StringComparison.OrdinalIgnoreCase));

            return nameMatch && facultyMatch && degreeMatch;
        }
    }
}