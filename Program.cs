RunTests();
Console.WriteLine("Все проверки прошли");

static void RunTests()
{
    Employee regular = new("Анна", 100_000m, 3, true);
    Employee experienced = new("Иван", 100_000m, 6, true);
    Employee partTime = new("Олег", 100_000m, 10, false);

    AssertEqual(12_000m, CreateCalculator(regular, 12).Calculate(1), "обычный сотрудник");
    AssertEqual(15_000m, CreateCalculator(experienced, 12).Calculate(1), "опытный сотрудник");
    AssertEqual(7_000m, CreateCalculator(partTime, 12).Calculate(1), "неполная ставка");
    AssertEqual(0m, CreateCalculator(regular, 5).Calculate(1), "не декабрь");
}

static BonusCalculator CreateCalculator(Employee employee, int month)
{
    return new BonusCalculator(
        new FakeEmployeeRepository(employee),
        new FakeClock(new DateTime(2026, month, 1)),
        new FakeLogger());
}

static void AssertEqual(decimal expected, decimal actual, string testName)
{
    if (expected != actual)
        throw new Exception($"{testName}: ожидалось {expected}, получено {actual}");

    Console.WriteLine($"{testName}: OK");
}

record Employee(string Name, decimal Salary, int YearsOfExperience, bool IsFullTime);

interface IEmployeeRepository
{
    Employee GetById(int id);
}

interface IClock
{
    DateTime Now { get; }
}

interface ILogger
{
    void Log(string message);
}

class BonusCalculator
{
    private readonly IEmployeeRepository repository;
    private readonly IClock clock;
    private readonly ILogger logger;

    public BonusCalculator(IEmployeeRepository repository, IClock clock, ILogger logger)
    {
        this.repository = repository;
        this.clock = clock;
        this.logger = logger;
    }

    public decimal Calculate(int employeeId)
    {
        Employee employee = repository.GetById(employeeId);

        if (clock.Now.Month != 12)
            return 0m;

        logger.Log($"Расчет премии для {employee.Name}");

        if (!employee.IsFullTime)
            return employee.Salary * 0.07m;

        return employee.YearsOfExperience > 5
            ? employee.Salary * 0.15m
            : employee.Salary * 0.12m;
    }
}

class FakeEmployeeRepository : IEmployeeRepository
{
    private readonly Employee employee;

    public FakeEmployeeRepository(Employee employee)
    {
        this.employee = employee;
    }

    public Employee GetById(int id)
    {
        return employee;
    }
}

class FakeClock : IClock
{
    public FakeClock(DateTime now)
    {
        Now = now;
    }

    public DateTime Now { get; }
}

class FakeLogger : ILogger
{
    public void Log(string message)
    {
    }
}
