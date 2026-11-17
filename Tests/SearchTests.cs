using XmlSchedule;
using Xunit;
public class SearchTests
{
    static string Sample(string name)=>Path.Combine(AppContext.BaseDirectory,"samples",name);
    [Theory][InlineData("",null,3)][InlineData("ООП",null,2)][InlineData("ооп","Понеділок",1)][InlineData("невідоме",null,0)]
    public void StrategiesAgree(string keyword,string? day,int count)
    {var q=new SearchQuery(keyword,day);var p=Sample("schedule.xml");var expected=new DomSearch().Search(p,q);Assert.Equal(count,expected.Count);Assert.Equal(expected,new SaxSearch().Search(p,q));Assert.Equal(expected,new LinqSearch().Search(p,q));}
    [Fact] public void MissingOptionalAttribute(){var l=new SaxSearch().Search(Sample("schedule.xml"),new("логіка")).Single();Assert.Equal("",l.Group);}
    [Fact] public void LoadsDistinctDays()=>Assert.Equal(3,new SearchContext(new DomSearch()).Days(Sample("schedule.xml")).Count);
    [Fact] public void ExportsUsingXslt(){string p=Path.GetTempFileName();try{new HtmlExporter().Transform(Sample("schedule.xml"),Sample("schedule.xsl"),p);var text=File.ReadAllText(p);Assert.Contains("<table",text);Assert.Contains("Математична логіка",text);}finally{File.Delete(p);}}
    [Fact] public void RejectsWrongRoot(){string p=Path.GetTempFileName();try{File.WriteAllText(p,"<Other><Lesson id=\"1\"/></Other>");foreach(var strategy in new IXmlSearchStrategy[]{new SaxSearch(),new DomSearch(),new LinqSearch()})Assert.Throws<InvalidDataException>(()=>strategy.Search(p,new()));}finally{File.Delete(p);}}
    [Fact] public void RejectsDtd(){string p=Path.GetTempFileName();try{File.WriteAllText(p,"<!DOCTYPE Schedule [<!ENTITY x 'value'>]><Schedule/>");foreach(var s in new IXmlSearchStrategy[]{new SaxSearch(),new DomSearch(),new LinqSearch()})Assert.Throws<System.Xml.XmlException>(()=>s.Search(p,new()));}finally{File.Delete(p);}}
}
