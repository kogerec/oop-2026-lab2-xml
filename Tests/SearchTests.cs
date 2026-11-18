using XmlSchedule;
using Xunit;
public class SearchTests
{
    [Theory]
    [InlineData("<Teacher faculty='F'>Оле<![CDATA[кса]]>ндр</Teacher>","Олександр","F")]
    [InlineData("<Other><Teacher>Зайвий</Teacher></Other><Teacher faculty='F'>Правильний</Teacher>","Правильний","F")]
    [InlineData("<Teacher faculty='F'>Перший</Teacher><Teacher faculty='G'>Другий</Teacher>","Перший","F")]
    [InlineData("<Teacher faculty='F'>Ім’я <Name>Прізвище</Name></Teacher>","Ім’я Прізвище","F")]
    [InlineData("<Teacher faculty='F'/>","","F")]
    public void StrategiesAgreeOnXmlStructure(string content,string teacher,string faculty)
    {
        string p=Path.GetTempFileName();
        try
        {
            File.WriteAllText(p,$"<Schedule><Lesson id='1'>{content}</Lesson><Lesson id='2'/></Schedule>");
            var expected=new DomSearch().Search(p,new());
            Assert.Equal(2,expected.Count);Assert.Equal(teacher,expected[0].Teacher);Assert.Equal(faculty,expected[0].Faculty);
            Assert.Equal(expected,new SaxSearch().Search(p,new()));Assert.Equal(expected,new LinqSearch().Search(p,new()));
        }
        finally { File.Delete(p); }
    }
    [Fact] public void RejectsUnsupportedDefaultNamespace()
    {
        string p=Path.GetTempFileName();
        try { File.WriteAllText(p,"<Schedule xmlns='urn:other'><Lesson/></Schedule>");foreach(var s in new IXmlSearchStrategy[]{new SaxSearch(),new DomSearch(),new LinqSearch()})Assert.Throws<InvalidDataException>(()=>s.Search(p,new())); }
        finally { File.Delete(p); }
    }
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
