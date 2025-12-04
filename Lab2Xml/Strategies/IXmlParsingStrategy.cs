using Lab2Xml.Models;

namespace Lab2Xml.Strategies
{
    public interface IXmlParsingStrategy
    {
        List<Scientist> Parse(string filePath, Scientist searchCriteria);
    }
} 