using System;
using System.Text;

namespace Exercism;


public class BirdCount
{
    private readonly int[] birdsPerDay;

    public BirdCount(int[] birdsPerDay) => this.birdsPerDay = birdsPerDay;

    public static int[] LastWeek() => new[] { 0, 2, 5, 3, 7, 8, 4 };

    public int Today() => birdsPerDay[^1];

    public void IncrementTodaysCount()
    {
        birdsPerDay[^1]++;
    }

    public bool HasDayWithoutBirds()
    {
        for (int i = 0; i < birdsPerDay.Length; i++)
        {
            if (birdsPerDay[i] == 0) return true;
        }
        return false;
    }

    public int CountForFirstDays(int numberOfDays)
    {
        int sumBirdDays = 0;
        for (int i = 0; i < numberOfDays; i++)
        {
            sumBirdDays += birdsPerDay[i];
        }
        return sumBirdDays;
    }

    public int BusyDays()
    {
        int sumBusyBirdDays = 0;
        for (int i = 0; i < birdsPerDay.Length; i++)
        {
            if (birdsPerDay[i] >= 5) sumBusyBirdDays++;
        }
        return sumBusyBirdDays;
    }
}


public class Lasagna
{
    private readonly int expectMiuntes = 40;
    private readonly int minutesPerLayer = 2;

    public int ExpectedMinutesInOven() => expectMiuntes;

    public int RemainingMinutesInOven(int overMinutes) => ExpectedMinutesInOven() - overMinutes;

    public int PreparationTimeInMinutes(int layer) => minutesPerLayer * layer;

    public int ElapsedTimeInMinutes(int layer, int overMinutes) => PreparationTimeInMinutes(layer) + overMinutes;
}


public class QuestLogic
{
    public static bool CanFastAttack(bool knightIsAwake) => !knightIsAwake;

    public static bool CanSpy(bool knightIsAwake, bool archerIsAwake, bool prisonerIsAwake)
        => knightIsAwake || archerIsAwake || prisonerIsAwake;

    public static bool CanSignalPrisoner(bool archerIsAwake, bool prisonerIsAwake)
        => !archerIsAwake && prisonerIsAwake;

    public static bool CanFreePrisoner(bool knightIsAwake, bool archerIsAwake, bool prisonerIsAwake, bool petDogIsPresent)
        => !archerIsAwake && (petDogIsPresent || !knightIsAwake && prisonerIsAwake);
}


public class SecurityPassMaker
{
    /*
    public string GetDisplayName(ITeamSupport support)
    {
        if (support is SecurityJunior || support is SecurityIntern || support is PoliceLiaison) return support.Title;
        else if (support is Security) return support.Title + " Priority Personnel";
        else if (support is Staff) return support.Title;
        return "Too Important for a Security Pass";
    }
    */
    public string GetDisplayName(ITeamSupport support) => support switch
    {
        SecurityJunior or SecurityIntern or PoliceLiaison => support.Title,
        Security => $"{support.Title} Priority Personnel",
        Staff => support.Title,
        _ => "Too Important for a Security Pass"
    };
}

public interface ITeamSupport { string Title { get; } }

public abstract class Staff : ITeamSupport { public abstract string Title { get; } }

public class Manager : ITeamSupport { public string Title { get; } = "The Manager"; }

public class Chairman : ITeamSupport { public string Title { get; } = "The Chairman"; }

public class Physio : Staff { public override string Title { get; } = "The Physio"; }

public class OffensiveCoach : Staff { public override string Title { get; } = "Offensive Coach"; }

public class GoalKeepingCoach : Staff { public override string Title { get; } = "Goal Keeping Coach"; }

public class Security : Staff { public override string Title { get; } = "Security Team Member"; }

public class SecurityJunior : Security { public override string Title { get; } = "Security Junior"; }

public class SecurityIntern : Security { public override string Title { get; } = "Security Intern"; }

public class PoliceLiaison : Security { public override string Title { get; } = "Police Liaison Officer"; }


public static class Identifier
{
    public static string Clean(string identifier)
    {
        var sb = new StringBuilder();
        bool upperFlag = false; 
        foreach (char c in identifier)
        {
            if (c == ' ') sb.Append('_');
            else if (char.IsControl(c)) sb.Append("CTRL");
            else if (c == '-') upperFlag = true;
            else if (char.IsLetter(c) || c == '_')
            {
                if (c >= 'α' && c <= 'ω') continue;
                sb.Append(upperFlag ? char.ToUpper(c) : c);
                upperFlag = false;
            }
        }
        return sb.ToString();
    }
}


class RemoteControlCar
{
    private int drivedMeters = 0;
    private int restBattery = 100;

    public static RemoteControlCar Buy() => new RemoteControlCar();

    public string DistanceDisplay() => $"Driven {drivedMeters} meters";

    public string BatteryDisplay() =>
        restBattery > 0 ? $"Battery at {restBattery}%" : "Battery empty";

    public void Drive()
    {
        if (restBattery > 0)
        {
            drivedMeters += 20;
            restBattery -= 1;
        }
    }
}