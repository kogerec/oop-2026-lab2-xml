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
        using var reader=XmlSafety.Open(path);var doc=new XmlDocument{XmlResolver=null};doc.Load(reader);
        if(doc.DocumentElement?.Name!="Schedule")throw new InvalidDataException("Кореневий елемент має бути Schedule.");
        var result=new List<Lesson>();foreach(XmlElement e in doc.SelectNodes("/Schedule/Lesson")!)
        {string A(string key)=>e.GetAttribute(key);var l=new Lesson(A("id"),A("subject"),e["Teacher"]?.InnerText??"",e["Teacher"]?.GetAttribute("faculty")??"",A("room"),A("day"),A("group"));if(query.Matches(l))result.Add(l);}return result;
    }
}
public sealed class LinqSearch:IXmlSearchStrategy
{
    public IReadOnlyList<Lesson> Search(string path,SearchQuery query)
    {
        using var reader=XmlSafety.Open(path);var doc=XDocument.Load(reader);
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
        if(reader.MoveToContent()!=XmlNodeType.Element||reader.Name!="Schedule")throw new InvalidDataException("Кореневий елемент має бути Schedule.");
        while(reader.Read())
        {
            if(reader.NodeType!=XmlNodeType.Element||reader.Name!="Lesson"||reader.Depth!=1)continue;
            string A(string key)=>reader.GetAttribute(key)??"";
            string id=A("id"),subject=A("subject"),room=A("room"),day=A("day"),group=A("group"),teacher="",faculty="";
            using(var subtree=reader.ReadSubtree())while(subtree.Read())
            {
                if(subtree.NodeType==XmlNodeType.Element && subtree.Name=="Teacher")
                { faculty=subtree.GetAttribute("faculty")??"";teacher=subtree.ReadElementContentAsString(); }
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
