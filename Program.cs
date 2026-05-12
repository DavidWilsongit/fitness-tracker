/*
 * COPYRIGHT NOTICE
 * 
 * Copyright (c) 2026 Keith MacDonald. All rights reserved.
 *
 * This code is provided solely for educational use in 420-2P6
 * at John Abbott College. You are permitted to copy, modify, and submit this
 * code and any derived works only to GitHub and Gradescope for the purposes of
 * completing course assignments.
 *
 * Any other reproduction, distribution, transmission, or publication of this
 * code or any derived works — including but not limited to posting to public
 * repositories, or uploading to any platform or agent other than those listed
 * above — is strictly prohibited without the express written consent of the
 * copyright holder.
 *
 * Violations may result in academic disciplinary action and/or legal action
 * under applicable copyright law.
 */

/*
 * Programming 2 - Assignment 4 – Winter 2026 
 * Created by: David Wilson and 2585469
 *
 * Description: ...
 */

using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks.Dataflow;

namespace Assignment4;

public class Program
{
    //learned how to use 'this' keyword here: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/this
    public struct Workout
    {
        public DateTime dayofworkout;
        public TimeSpan workoutlength;
        public double distance;
        public int lostcalories;
        public int steps;
        public PartOfDay Period()
        {
            int i = this.dayofworkout.Hour;
            if (i >= 5 && i < 12)
            {
                return PartOfDay.Morning;
            }
            if (i >= 12 && i < 17)
            {
                return PartOfDay.Afternoon;
            }
            if (i >= 17 && i < 21)
            {
                return PartOfDay.Evening;
            }
            else
            {
                return PartOfDay.Night;
            }
        }
        public double CaloriesPerHour()
        {
            return this.lostcalories / this.workoutlength.TotalHours; //Update: I know how it works now lmao
        }
        public static Workout Parse(string data)
        {
            string[] splitter = data.Split(',');

            DateTime date = DateTime.Parse(splitter[0]);
            int calories = int.Parse(splitter[1]);
            int steps = int.Parse(splitter[2]);
            TimeSpan duration = TimeSpan.Parse(splitter[3]);
            double distance = double.Parse(splitter[4]);

            return new Workout(date, calories, steps, duration, distance);
        }
        public Workout(DateTime date, int calories, int steps, TimeSpan duration, double distance)
        {
            this.dayofworkout = date;
            this.lostcalories = calories;
            this.steps = steps;
            this.workoutlength = duration;
            this.distance = distance;
        }
        //used AI to explain what was needed to complete this, along with my previously acquired knowledge of the 'this' keyword/function/command (idk what to call it tbh)
    }

    public enum PartOfDay
    {
        Morning,
        Afternoon,
        Evening,
        Night
    }

    static string[] GetSampleData()
    {
        string[] fitnessData = new string[]
        {
            // Morning workouts
            "2026-03-01 06:15:00,1850,7200,00:55:00,5.1",
            "2026-03-02 07:30:00,2100,8500,01:15:00,6.2",
            "2026-03-03 06:45:00,1620,6100,00:48:00,4.4",
            "2026-03-04 07:00:00,2340,9800,01:22:00,7.3",
            "2026-03-05 06:30:00,1980,7800,01:05:00,5.7",
            "2026-03-06 07:15:00,2210,8900,01:18:00,6.6",
            "2026-03-08 06:00:00,1750,6800,00:52:00,4.9",
            "2026-03-09 07:45:00,2450,10200,01:30:00,7.8",

            // Evening workouts
            "2026-03-01 18:30:00,2050,8100,01:10:00,5.9",
            "2026-03-03 19:00:00,1890,7400,01:02:00,5.3",
            "2026-03-05 18:45:00,2280,9100,01:20:00,6.8",
            "2026-03-06 19:15:00,1760,6900,00:58:00,5.0",
            "2026-03-07 18:00:00,2390,9600,01:25:00,7.1",
            "2026-03-09 19:30:00,2120,8400,01:14:00,6.3",
            "2026-03-10 18:15:00,1940,7600,01:04:00,5.5",
            "2026-03-11 19:45:00,2560,10500,01:35:00,8.1",

            // Afternoon workouts
            "2026-03-04 13:30:00,1680,6500,00:50:00,4.6",
            "2026-03-07 14:00:00,2030,8000,01:08:00,5.8",
            "2026-03-10 12:45:00,1820,7100,00:57:00,5.2",

            // Late night workout
            "2026-03-11 22:00:00,1550,5900,00:45:00,4.1",
        };

        return fitnessData;
    }




    /*
     * Put code in here if you do the bonus to load data from a file
     */
    static string[] GetSampleData(string filePath)
    {
        StreamReader? sr = null;
        string[]? fitnessdata = new string[20]; //using the # of lines in the sample data
        int linenum = 0;
        try
        {
            sr = new StreamReader(filePath);
            string? line = sr.ReadLine();

            for (int i = 0; line != null; i++)
            {
                linenum++;
                fitnessdata[i] = line;
                line = sr.ReadLine();
            }
            return fitnessdata;
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return [];
        }
        finally
        {
            if (sr != null)
            {
                sr.Close();
            }
        }
    }




    /* 
     * Use this as part of your code that generates the report
     */
    public static string ReportForPartOfDay(PartOfDay part, List<Workout> workouts)
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine();
        sb.AppendLine(GenerateHeader(part));
        for (int i = 0; i < workouts.Count; i++)
        {
            Workout w = workouts[i];
            if (w.Period() == part)
            {
                sb.AppendLine($"{w.dayofworkout}\t| {w.workoutlength}\t| {w.lostcalories}\t| {w.steps}\t| {w.distance} km\t| {w.CaloriesPerHour()}");
            }
        }
        sb.AppendLine();
        sb.Append(GenerateFooter(workouts, part));
        return sb.ToString();
    }



    public static string Report(List<Workout> allworkouts)
    {
        StringBuilder sb = new StringBuilder();
        sb.Append(GenerateHeader());
        //filepath = GetSampleData(filepath);
        //used https://learn.microsoft.com/en-us/dotnet/api/system.string.padright?view=net-10.0
        //to figure out how to use the "padleft/padright" keyword (didn't use it, but I decided to learn how it worked anyways)
        for (int i = 0;i < 4; i++)
        {
            PartOfDay part = (PartOfDay)i;
            sb.Append(ReportForPartOfDay(part, allworkouts));
        }
        return sb.ToString();
    }



    public static string GenerateHeader()
    {
        return $"FITNESS ACTIVITY REPORT - David Wilson 2585469\nGenerated: {DateTime.Now}\n---------------------------------------------------------------------------";
    }



    public static string GenerateHeader(PartOfDay part)
    {
        return $"\n{part} Workouts\nDate/Time\t\t| Duration\t| Calories | Steps  | Distance | Cal/Hr\n" +
            $"---------------------------------------------------------------------------";
    }



    public static string GenerateFooter(List<Workout> w, PartOfDay part)
    {
        TimeSpan average = TimeSpan.Zero;
        TimeSpan total = TimeSpan.Zero;
        int numofw = 0;
        double averageintensity = 0;
        double totalintensity = 0;
        for (int i = 0; i < w.Count; i++)
        {
            if (w[i].Period() == part)
            {
                numofw++;
                total += w[i].workoutlength;
                totalintensity += w[i].CaloriesPerHour();
            }
        }
        if (numofw > 0)
        {
            average = total / numofw;
            averageintensity = totalintensity / numofw;
        }
        return $"{part} stats:\n - Number of Workouts:\t {numofw}\n - Average Duration:\t {average}\n - Average Intensity:\t {averageintensity}\n\n---------------------------------------------------------------------------";
    }


    public static void SaveTracker(string reportdata)
    {
        string filepath = "../../../savedtracker.txt";
        StreamWriter writer = new StreamWriter(filepath);
        try
        {
            writer.Write(reportdata);
        }
        catch (Exception e)
        {
            Console.WriteLine(e.ToString());
        }
        finally
        {
            writer.Dispose();
        }
    }

    public static void showreport(string reportdata)
    {
        Console.Clear();
        Console.WriteLine("Show report on screen? \n1. Yes\n2. No");
        int i;
        bool success = int.TryParse(Console.ReadLine(), out i);
        if (success && i == 1)
        {
            Console.Clear();
            Console.WriteLine(reportdata);
        }
        else if (success && i == 2)
        {
            Console.Clear();
        }
        else
        {
            Console.Clear();
            Console.WriteLine("Invalid input!");
        }
    }

    static void Tracker()
    {
        string filepath = "../../../fitness-data.csv";
        string report = "";
        string[] fitnessdata = GetSampleData(filepath);
        List<Workout> allworkouts = new List<Workout>();
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < fitnessdata.Length; i++)
        {
            allworkouts.Add(Workout.Parse(fitnessdata[i]));
        }
        report = Report(allworkouts);
        Console.WriteLine("Would you like me to:\n1. Save to a text file\n2. Not save to text file");
        int eye;
        bool success = int.TryParse(Console.ReadLine(), out eye);
        if (success && eye == 1)
        {
            SaveTracker(report);
            showreport(report);
        }
        else if (success && eye ==2)
        {
            showreport(report);
        }
        else
        {
            Console.WriteLine("Invalid input!");
        }
    }
    static void Main(string[] args)
    {
        Tracker();
    }
}