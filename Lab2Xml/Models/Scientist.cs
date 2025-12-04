namespace Lab2Xml.Models
{
    public class Scientist
    {
        public string Name { get; set; }        
        public string Faculty { get; set; }       
        public string Department { get; set; }      
        public string Degree { get; set; }       
        public string Title { get; set; }          
        public string TitleDate { get; set; }       

        public override string ToString()
        {
            return $"{Name} | {Degree}, {Title}"; 
        }
    }
}