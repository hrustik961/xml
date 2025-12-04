using Lab2Xml.Models;
using System.Xml;

namespace Lab2Xml.Strategies
{
    public class SaxXmlStrategy : IXmlParsingStrategy
    {
        public List<Scientist> Parse(string filePath, Scientist criteria)
        {
            var results = new List<Scientist>();
            var currentScientist = new Scientist();
            string currentProperty = "";

            using (XmlReader reader = XmlReader.Create(filePath)) 
            {
                  while (reader.Read())
                {
                    if (reader.NodeType == XmlNodeType.Element)
                    {
                        currentProperty = reader.Name;
                        if (currentProperty == "Scientist") currentScientist = new Scientist();
                    }
                    else if (reader.NodeType == XmlNodeType.Text)
                    {
                        string value = reader.Value;
                        switch (currentProperty)
                        {
                            case "Name": currentScientist.Name = value; break;
                            case "Faculty": currentScientist.Faculty = value; break;
                            case "Department": currentScientist.Department = value; break;
                            case "Degree": currentScientist.Degree = value; break;
                            case "Title": currentScientist.Title = value; break;
                            case "TitleDate": currentScientist.TitleDate = value; break;
                        }
                    }
                    else if (reader.NodeType == XmlNodeType.EndElement && reader.Name == "Scientist")
                    {
                        if (IsMatch(currentScientist, criteria))
                        {
                            results.Add(currentScientist);
                        }
                    }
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