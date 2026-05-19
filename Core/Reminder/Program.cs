using System;
using System.Dynamic;
using Telegram.Bot;
class Program
{
    static void Main(string[] args)
    {
        
    }
}

public abstract class HealthTask
{
    public Guid ID { get; set; } = Guid.NewGuid();
    public string Title {get;set;} = "";
    public DateTime CreatedAt { get; set; } = DateTime.Now;

}

public class PillCourse() : HealthTask
{
    int days = 0;
    int drugRepeats = 0;
    public int Dose {get; set;}
    public int Interval {get; set;}
    public int IfDoseDone()
    {
        return drugRepeats += 1;
    }

    public int IfDosesDone()
    {
        if (drugRepeats == Dose)
        {
            days += 1;
        }
        return days;
    }                     
}

public class NeckWorkout() : HealthTask
{
    int repeats = 0;
    public int WorkoutTime {get; set;}

    public int IfWorkoutDone()
    {
        return repeats += 1;
    }
    public int IfNextDay()
    {
        return repeats += 1;
    }
}

public class TGRemind()
{
    string APIKEY = "";
    
}