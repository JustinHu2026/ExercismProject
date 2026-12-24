using Exercism;

static void BirdCountRun()
{
    int[] birdList = { 2, 5, 0, 7, 4, 1 };
    var birdCount = new BirdCount(birdList);
    Console.WriteLine(string.Join(", ", BirdCount.LastWeek()));
    Console.WriteLine(birdCount.Today());
    birdCount.IncrementTodaysCount();
    Console.WriteLine(birdCount.Today());
    Console.WriteLine(birdCount.HasDayWithoutBirds());
    Console.WriteLine(birdCount.CountForFirstDays(4));
    Console.WriteLine(birdCount.BusyDays());
}

static void Lucian()
{
    var lasagna = new Lasagna();
    Console.WriteLine(lasagna.ExpectedMinutesInOven());
    Console.WriteLine(lasagna.RemainingMinutesInOven(30));
    Console.WriteLine(lasagna.PreparationTimeInMinutes(2));
    Console.WriteLine(lasagna.ElapsedTimeInMinutes(3, 20));
}

static void Annalyn()
{
    Console.WriteLine(QuestLogic.CanFastAttack(true));
    Console.WriteLine(QuestLogic.CanSpy(false, true, false));
    Console.WriteLine(QuestLogic.CanSignalPrisoner(false, true));
    Console.WriteLine(QuestLogic.CanFreePrisoner(false, true, false, false));
}

static void Manchester()
{
    var spm = new SecurityPassMaker();
    var spm2 = new SecurityPassMaker();
    Console.WriteLine(spm.GetDisplayName(new Manager()));
    Console.WriteLine(spm.GetDisplayName(new Physio()));
    Console.WriteLine(spm2.GetDisplayName(new Security()));
    Console.WriteLine(spm2.GetDisplayName(new SecurityJunior()));
    Console.WriteLine(spm2.GetDisplayName(new PoliceLiaison()));
}

static void Squeaky()
{
    Console.WriteLine(Identifier.Clean("my   Id"));
    Console.WriteLine(Identifier.Clean("a-bc"));
    Console.WriteLine(Identifier.Clean("1😀2😀3😀"));
}

static void JedliksToys()
{
    var car = RemoteControlCar.Buy();
    Console.WriteLine(car.DistanceDisplay());
    Console.WriteLine(car.BatteryDisplay());
    car.Drive();
    car.Drive();
    Console.WriteLine(car.DistanceDisplay());
    Console.WriteLine(car.BatteryDisplay());
    for (int i = 0; i < 100; i++) car.Drive();
    Console.WriteLine(car.DistanceDisplay());
    Console.WriteLine(car.BatteryDisplay());
}

Console.Write("Please input the name of Exercism: ");
string nameExercism = Console.ReadLine() ?? "";
switch (nameExercism)
{
    case "BirdCount": BirdCountRun(); break;
    case "Lucian": Lucian(); break;
    case "Annalyn": Annalyn(); break;
    case "Manchester": Manchester(); break;
    case "Squeaky": Squeaky(); break;
    case "JedliksToys": JedliksToys(); break;
    default: Console.WriteLine("Invalid input!"); break;
}