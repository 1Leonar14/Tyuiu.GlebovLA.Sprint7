using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.GlebovLA.Sprint7.Project.V15.Lib;

namespace Tyuiu.GlebovLA.Sprint7.Project.V15.Test;

[TestClass]
public class DataServiceTest
{
    private readonly DataService service = new();
    private readonly string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid()+".csv");
    private static readonly DateTime today = new(2026,12,25);
    private static readonly Assignment employee = new("01","Тестов А. В.","Адрес","+7","Инженер",15000,today,today);
    private static readonly Contract first = new("Д-01","ООО «А»","Подряд",today,today,42.35m,"Два этапа",
        new[] {employee,employee with { Number = "02", FullName = "Олег Иванов" }});
    private static readonly Contract second = new("Д-02","Бета","Услуги",today.AddDays(-5),today.AddDays(-1),5m,"",Array.Empty<Assignment>());
    private readonly Contract[] rows = {first,second};

    [TestCleanup] public void Cleanup() => File.Delete(path);

    [TestMethod]
    public void CsvRoundTrip()
    {
        var changed = first with { Notes = "Текст; \"кавычки\"\r\nЕщё строка" };
        service.SaveData(path,new[] {changed,second});
        var saved=service.LoadData(path);
        Assert.AreEqual(2,saved.Count);
        Assert.AreEqual(changed.Notes.ReplaceLineEndings(),saved[0].Notes.ReplaceLineEndings());
        Assert.AreEqual(changed.Amount,saved[0].Amount);
        CollectionAssert.AreEqual(changed.Staff.ToArray(),saved[0].Staff.ToArray());
        Assert.AreEqual(0,saved[1].Staff.Count);
    }

    [TestMethod]
    public void SearchAndFilter()
    {
        Assert.AreEqual(first,service.SearchData(rows,"ИВАН","Подряд","Действует",today).Single());
        Assert.AreEqual(0,service.SearchData(rows,"Иван","Услуги",null,today).Count);
        Assert.AreEqual(second,service.SearchData(rows,"",null,"Срок истёк",today).Single());
    }

    [TestMethod]
    public void SortByMoney()
    {
        Assert.AreEqual(second,service.SortData(rows,"Amount",false,today).First());
        Assert.AreEqual(first,service.SortData(rows,"Amount",true,today).First());
    }

    [TestMethod]
    public void StatisticsCountEachContractOnce()
    {
        Assert.AreEqual(new Statistics(2,47.35m,23.68m,5m,42.35m),service.GetStatistics(rows));
        Assert.AreEqual(new Statistics(0,0,0,0,0),service.GetStatistics(Array.Empty<Contract>()));
        Assert.AreEqual(47.35m,service.GroupByKind(new[]{first,second with {Kind="подряд"}}).Single().Amount);
    }

    [TestMethod]
    public void StaffValidation()
    {
        Assert.ThrowsException<FormatException>(()=>DataService.Validate(first with {Staff=new[]{employee,employee}}));
        Assert.ThrowsException<FormatException>(()=>DataService.Validate(first with {Staff=new[]{employee with {End=today.AddDays(1)}}}));
        Assert.ThrowsException<FormatException>(()=>DataService.Validate(first with {End=today.AddDays(-1)}));
    }

}
