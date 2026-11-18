using System.Xml;
using System.Xml.Linq;

namespace XmlSchedule;

public sealed record Lesson(string Id,string Subject,string Teacher,string Faculty,string Room,string Day,string Group);
public sealed record SearchQuery(string Keyword="",string? Day=null)
{
    public bool Matches(Lesson l)=>(Day==null||l.Day==Day)&&string.Join(" ",l.Id,l.Subject,l.Teacher,l.Faculty,l.Room,l.Day,l.Group).Contains(Keyword,StringComparison.OrdinalIgnoreCase);
}
public interface IXmlSearchStrategy { IReadOnlyList<Lesson> Search(string path,SearchQuery query); }
public static class XmlSafety
{
    public static XmlReader Open(string path)=>XmlReader.Create(path,new XmlReaderSettings{DtdProcessing=DtdProcessing.Prohibit,XmlResolver=null,MaxCharactersInDocument=10_000_000});
}
public sealed class DomSearch:IXmlSearchStrategy
{
    public IReadOnlyList<Lesson> Search(string path,SearchQuery query)
    {
        using var reader=XmlSafety.Open(path);var doc=new XmlDocument{XmlResolver=null,PreserveWhitespace=true};doc.Load(reader);
        if(doc.DocumentElement?.Name!="Schedule" || doc.DocumentElement.NamespaceURI!="")throw new InvalidDataException("Кореневий елемент має бути Schedule без простору імен.");
        var result=new List<Lesson>();foreach(XmlElement e in doc.SelectNodes("/Schedule/Lesson")!)
        {string A(string key)=>e.GetAttribute(key);var l=new Lesson(A("id"),A("subject"),e["Teacher"]?.InnerText??"",e["Teacher"]?.GetAttribute("faculty")??"",A("room"),A("day"),A("group"));if(query.Matches(l))result.Add(l);}return result;
    }
}
public sealed class LinqSearch:IXmlSearchStrategy
{
    public IReadOnlyList<Lesson> Search(string path,SearchQuery query)
    {
        using var reader=XmlSafety.Open(path);var doc=XDocument.Load(reader,LoadOptions.PreserveWhitespace);
        if(doc.Root?.Name!="Schedule")throw new InvalidDataException("Кореневий елемент має бути Schedule.");
        return (doc.Root?.Elements("Lesson")??[]).Select(e=>new Lesson((string?)e.Attribute("id")??"",(string?)e.Attribute("subject")??"",(string?)e.Element("Teacher")??"",(string?)e.Element("Teacher")?.Attribute("faculty")??"",(string?)e.Attribute("room")??"",(string?)e.Attribute("day")??"",(string?)e.Attribute("group")??"")).Where(query.Matches).ToList();
    }
}
// XmlReader is the .NET forward-only pull equivalent used in the course's SAX exercises.
// Reads events sequentially; does not load a document tree.
public sealed class SaxSearch:IXmlSearchStrategy
{
    public IReadOnlyList<Lesson> Search(string path,SearchQuery query)
    {
        using var reader=XmlSafety.Open(path);var result=new List<Lesson>();
        if(reader.MoveToContent()!=XmlNodeType.Element||reader.Name!="Schedule"||reader.NamespaceURI!="")throw new InvalidDataException("Кореневий елемент має бути Schedule без простору імен.");
        while(reader.Read())
        {
            if(reader.NodeType!=XmlNodeType.Element||reader.Name!="Lesson"||reader.NamespaceURI!=""||reader.Depth!=1)continue;
            string A(string key)=>reader.GetAttribute(key)??"";
            string id=A("id"),subject=A("subject"),room=A("room"),day=A("day"),group=A("group"),teacher="",faculty="";
            bool foundTeacher=false;
            using(var subtree=reader.ReadSubtree())while(subtree.Read())
            {
                // Match the first direct Teacher child, exactly as DOM and LINQ do.
                if(!foundTeacher && subtree.NodeType==XmlNodeType.Element && subtree.Depth==1 && subtree.Name=="Teacher" && subtree.NamespaceURI=="")
                {
                    foundTeacher=true;faculty=subtree.GetAttribute("faculty")??"";
                    var content=new System.Text.StringBuilder();
                    using(var teacherReader=subtree.ReadSubtree())while(teacherReader.Read())
                        if(teacherReader.NodeType is XmlNodeType.Text or XmlNodeType.CDATA or XmlNodeType.Whitespace or XmlNodeType.SignificantWhitespace)
                            content.Append(teacherReader.Value);
                    teacher=content.ToString();
                }
            }
            var l=new Lesson(id,subject,teacher,faculty,room,day,group);if(query.Matches(l))result.Add(l);
        }
        return result;
    }
}
public sealed class SearchContext(IXmlSearchStrategy strategy)
{
    public IXmlSearchStrategy Strategy {get;set;}=strategy;
    public IReadOnlyList<Lesson> Find(string path,SearchQuery query)=>Strategy.Search(path,query);
    public IReadOnlyList<string> Days(string path)=>Strategy.Search(path,new()).Select(x=>x.Day).Where(x=>x.Length>0).Distinct().Order().ToList();
}
