using System.Xml;
using System.Xml.Xsl;
namespace XmlSchedule;
public sealed class HtmlExporter
{
    public void Transform(string xml,string xsl,string destination)
    {
        var transform=new XslCompiledTransform();using var style=XmlSafety.Open(xsl);
        transform.Load(style,new XsltSettings(false,false),null);
        using var input=XmlSafety.Open(xml);using var output=XmlWriter.Create(destination,transform.OutputSettings);
        transform.Transform(input,output);
    }
}
