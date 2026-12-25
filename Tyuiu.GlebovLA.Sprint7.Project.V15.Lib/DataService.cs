using System.Globalization;
using System.Text;
using Microsoft.VisualBasic.FileIO;

namespace Tyuiu.GlebovLA.Sprint7.Project.V15.Lib;

//Данные сотрудника на период его работы по конкретному договору.
public record Assignment(string Number, string FullName, string Address, string Phone,
    string Position, decimal Salary, DateTime Start, DateTime End);

public record Contract(string Code, string Company, string Kind, DateTime Start,
    DateTime End, decimal Amount, string Notes, IReadOnlyList<Assignment> Staff)
{
    public string Status(DateTime today) => today.Date < Start.Date ? "Запланирован"
        : today.Date > End.Date ? "Срок истёк" : "Действует";

    public string StaffNames => string.Join(", ", Staff.Select(a => a.FullName));
}

public record Statistics(int Count, decimal Total, decimal Average, decimal Minimum, decimal Maximum);
public record CategoryTotal(string Name, decimal Amount);

public class DataService
{
    public static readonly CultureInfo Russian = CultureInfo.GetCultureInfo("ru-RU");

    public static DateTime ParseDate(string value)
    {
        if (DateTime.TryParseExact(value.Trim(), new[] { "dd.MM.yyyy", "d.M.yyyy", "yyyy-MM-dd" },
            CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)) return date;
        throw new FormatException($"Неверная дата «{value}». Введите дату в формате ДД.ММ.ГГГГ.");
    }

    public static decimal ParseMoney(string value)
    {
        value = value.Trim().Replace(" ", "").Replace("\u00A0", "").Replace("\u202F", "").Replace(',', '.');
        if (!decimal.TryParse(value, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign,
            CultureInfo.InvariantCulture, out decimal money) || money < 0 || money > 999999999999.99m
            || decimal.Round(money, 2) != money)
            throw new FormatException("Введите сумму от 0 до 999 999 999 999,99 с точностью до копеек.");
        return money;
    }
    public static void Validate(Contract item)
    {
        if (string.IsNullOrWhiteSpace(item.Code) || string.IsNullOrWhiteSpace(item.Company)
            || string.IsNullOrWhiteSpace(item.Kind))
            throw new FormatException("Укажите шифр, организацию и вид договора.");
        if (item.Start.Date > item.End.Date)
            throw new FormatException("Дата окончания договора раньше даты начала.");
        ParseMoney(item.Amount.ToString(CultureInfo.InvariantCulture));
        var used = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var person in item.Staff)
        {
            if (string.IsNullOrWhiteSpace(person.Number) || string.IsNullOrWhiteSpace(person.FullName)
                || string.IsNullOrWhiteSpace(person.Position))
                throw new FormatException("Для каждого сотрудника укажите номер, ФИО и должность.");
            if (!used.Add(person.Number.Trim()))
                throw new FormatException($"Сотрудник № {person.Number} уже указан в этом договоре.");
            if (person.Start.Date > person.End.Date || person.Start.Date < item.Start.Date
                || person.End.Date > item.End.Date)
                throw new FormatException($"Проверьте период работы сотрудника № {person.Number}. Он должен быть в пределах договора.");
            ParseMoney(person.Salary.ToString(CultureInfo.InvariantCulture));
        }
    }
    public static void CheckCode(IEnumerable<Contract> all, Contract candidate, Contract? previous)
    {
        Validate(candidate);
        if (all.Any(c => !ReferenceEquals(c, previous) &&
            string.Equals(c.Code.Trim(), candidate.Code.Trim(), StringComparison.OrdinalIgnoreCase)))
            throw new FormatException("Этот шифр уже используется. Укажите другой шифр.");
    }

    public List<Contract> SearchData(IEnumerable<Contract> source, string text, string? kind,
        string? status, DateTime today)
    {
        string query = text.Trim();
        var rows = source.Where(c =>
            (kind == null || string.Equals(kind, c.Kind, StringComparison.OrdinalIgnoreCase)) &&
            (status == null || c.Status(today) == status) &&
            (query.Length == 0 || SearchText(c).Contains(query, StringComparison.OrdinalIgnoreCase)));

        return rows.ToList();
    }
    public List<Contract> SortData(IEnumerable<Contract> rows, string sortBy, bool descending, DateTime today)
    {
        Func<Contract, IComparable> key = sortBy switch
        {
            "Company" => c => c.Company, "Kind" => c => c.Kind,
            "Start" => c => c.Start, "End" => c => c.End, "Amount" => c => c.Amount,
            "Status" => c => c.Status(today), "Staff" => c => c.StaffNames,
            _ => c => c.Code
        };
        var ordered = descending ? rows.OrderByDescending(key) : rows.OrderBy(key);
        return ordered.ThenBy(c => c.Code).ToList();
    }
    private static string SearchText(Contract c)
    {
        var people = c.Staff.Select(a => string.Join(" ", a.Number, a.FullName, a.Position, a.Phone, a.Address));
        return string.Join(" ", c.Code, c.Company, c.Kind, c.Notes, string.Join(" ", people));
    }
    public Statistics GetStatistics(IReadOnlyList<Contract> rows)
    {
        if (rows.Count == 0) return new Statistics(0, 0, 0, 0, 0);
        decimal total = rows.Sum(c => c.Amount);
        return new Statistics(rows.Count, total, decimal.Round(total / rows.Count, 2, MidpointRounding.AwayFromZero),
            rows.Min(c => c.Amount), rows.Max(c => c.Amount));

    public List<CategoryTotal> GroupByKind(IEnumerable<Contract> rows) =>
        rows.GroupBy(c => c.Kind, StringComparer.OrdinalIgnoreCase)
            .Select(g => new CategoryTotal(g.Key, g.Sum(c => c.Amount)))
            .OrderByDescending(g => g.Amount).ThenBy(g => g.Name).ToList();

    private const string Header = "Шифр;Организация;Вид;Начало;Окончание;Сумма;Примечания;Номер;ФИО;Адрес;Телефон;Должность;Оклад;С;По";

    public List<Contract> LoadData(string path)
    {
        using var parser = new TextFieldParser(path, Encoding.UTF8, true);
        parser.SetDelimiters(";");
        parser.HasFieldsEnclosedInQuotes = true;
        parser.TrimWhiteSpace = false;
        var result = new List<Contract>();
        var indices = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        try
        {
            var header = parser.ReadFields();
            if (header == null || !header.SequenceEqual(Header.Split(';')))
                throw new FormatException("Неверный заголовок CSV. Используйте образец Contracts.csv из папки Data.");
            while (!parser.EndOfData)
            {
                long line = parser.LineNumber;
                try
                {
                    string[] f = parser.ReadFields() ?? Array.Empty<string>();
                    if (f.Length != 15) throw new FormatException("Требуется 15 полей с разделителем «;».");
                    string code = f[0].Trim();
                    var contract = new Contract(code, f[1].Trim(), f[2].Trim(), ParseDate(f[3]),
                        ParseDate(f[4]), ParseMoney(f[5]), f[6], Array.Empty<Assignment>());
                    bool hasPerson = f.Skip(7).Any(v => !string.IsNullOrWhiteSpace(v));
                    if (!indices.TryGetValue(code, out int index))
                    {
                        index = result.Count;
                        indices.Add(code, index);
                        result.Add(contract with { Staff = new List<Assignment>() });
                    }
                    else
                    {
                        var before = result[index];
                        if (!hasPerson || before.Staff.Count == 0 || (before with { Staff = contract.Staff }) != contract)
                            throw new FormatException($"Повтор или несовпадение данных договора «{code}».");
                    }
                    if (hasPerson)
                    {
                        var person = new Assignment(f[7].Trim(), f[8].Trim(), f[9].Trim(), f[10].Trim(),
                            f[11].Trim(), ParseMoney(f[12]), ParseDate(f[13]), ParseDate(f[14]));
                        ((List<Assignment>)result[index].Staff).Add(person);
                    }
                    Validate(result[index]);
                }
                catch (FormatException e) { throw new FormatException($"Строка {line}. {e.Message}", e); }
            }
        }
        catch (MalformedLineException e) { throw new FormatException($"Проверьте кавычки в строке {e.LineNumber}.", e); }
        return result;
    }

    private static string Quote(string text) => "\"" + text.Replace("\"", "\"\"") + "\"";
    private static string Date(DateTime d) => d.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);
    private static string Money(decimal value) => value.ToString("0.00", Russian);

    public void SaveData(string path, IEnumerable<Contract> records)
    {
        string file = Path.GetFullPath(path);
        string temp = Path.Combine(Path.GetDirectoryName(file)!, Path.GetRandomFileName());
        try
        {
            var codes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using (var writer = new StreamWriter(temp, false, new UTF8Encoding(true)))
            {
                writer.WriteLine(Header);
                foreach (Contract c in records)
                {
                    Validate(c);
                    if (!codes.Add(c.Code.Trim())) throw new FormatException($"Шифр {c.Code} повторяется.");
                    var main = new[] { c.Code, c.Company, c.Kind, Date(c.Start), Date(c.End), Money(c.Amount), c.Notes };
                    foreach (var person in c.Staff.DefaultIfEmpty())
                    {
                        var employee = person == null ? Enumerable.Repeat("", 8) :
                            new[] { person.Number, person.FullName, person.Address, person.Phone, person.Position,
                                Money(person.Salary), Date(person.Start), Date(person.End) };
                        writer.WriteLine(string.Join(";", main.Concat(employee).Select(Quote)));
                    }
                }
            }
            File.Move(temp, file, true);
        }
        finally { if (File.Exists(temp)) File.Delete(temp); }
    }
}
