[![Review Assignment Due Date](https://classroom.github.com/assets/deadline-readme-button-22041afd0340ce965d47ae6ef1cefeee28c7c493a6346c4f15d667ab976d596c.svg)](https://classroom.github.com/a/VhgXR05a)
<div style="background-color: #22549F; padding: 20px; display: flex; flex-direction: row; justify-content: space-between; align-items: center; color: white; font-family:Arial, sans-serif;">
<div style="display:flex; flex-direction: column;">
    <span style="font-weight: bolder; font-size: 1.5em;">420-2P6 Programming II</span>
    <span style="font-weight: normal; font-size: 1.5em;">W2026 Assignment #4</span> 
    </div>
<img src="https://johnabbott.qc.ca/wp-content/uploads/2020/07/logo-1.png" alt="John Abbott College" style="filter: brightness(0) invert(1); padding-right: 20px;"/>
</div>
&nbsp;
&nbsp;

> &nbsp;  
> **Late submissions:** There is a 10% penalty per day late on each deliverable. Submissions received more than 3 days late will recieve a grade of zero.  
> **Academic Integrity:** Work submitted that was generated all or in part by AI or another person will receive a **grade of zero**. Use AI to help you learn, not to do your work.
>  
> This assignment is worth: 5% of your final grade  
> This assignment is out of 10 marks.  
>
> **Submit this assignment on Gradescope: https://www.gradescope.ca/courses/36234/assignments/191359**  
> **Make sure you log into Gradescope before the due date so that you can ask for help logging in if needed.**  
> **Use course entry code 9KK2KR to enroll in the course.**      
> Checklist:
> | Done |   |
> |--- | --- |
> | ☐ | Cloned repository in GitHub Classroom |
> | ☐ | Put visual design into diagram.pdf in GitHub |
> | ☐ | Added written design as text in diagram.pdf in GitHub, or as written-design.pdf in GitHub, **in the design folder** |
> | ☐ | Tested your code |
> | ☐ | Added code comments to explain anything you use that you didn't learn in class or from the notes |
> &nbsp;

For this assignment you will load data, calculate & display statistics. Programming constructs/concepts that are required:
- Enumerations
- Lists
- DateTime
- Structures
- Parsing strings
- StringBuilder
- Exceptions

You will write a small program that loads data fitness-related data and generates a report.

## Functional Requirements
**1.1** There is no menu in the program

**1.2** Your fitness tracker must keep track of the following pieces of information for each workout:
- Date/Time (i.e. when the workout started)
- Duration (how long the workout took)
- Calories Burned
- Steps (the number of steps stepped)
- Distance (the distance covered)

**1.3** Your program must print a report like the following after
loading fitness data:

```text
FITNESS ACTIVITY REPORT - <your name> <your student ID>
Generated: <current date>
---------------------------------------------------------------------------

Morning Workouts
Date/Time            | Duration | Calories | Steps  | Distance | Cal/Hr
---------------------------------------------------------------------------
2026-03-01 08:30:00  | 01:15:00 | 650      | 8500   | 6.2 km   | 520.0
2026-03-04 06:45:00  | 01:05:00 | 580      | 7800   | 5.4 km   | 535.4
2026-03-08 07:00:00  | 00:45:00 | 400      | 5100   | 3.9 km   | 533.3

Morning Stats:
 - Number of Workouts: 3
 - Average Duration:   01:01:40
 - Average Intensity:  529.6 Cal/Hr

---------------------------------------------------------------------------

Afternoon Workouts
Date/Time            | Duration | Calories | Steps  | Distance | Cal/Hr
---------------------------------------------------------------------------
2026-03-05 12:00:00  | 01:40:00 | 820      | 10200  | 8.1 km   | 492.0
2026-03-07 14:30:00  | 00:50:00 | 450      | 6000   | 4.5 km   | 540.0

Afternoon Stats:
 - Number of Workouts: 2
 - Average Duration:   01:15:00
 - Average Intensity:  516.0 Cal/Hr

---------------------------------------------------------------------------

Evening Workouts
Date/Time            | Duration | Calories | Steps  | Distance | Cal/Hr
---------------------------------------------------------------------------
2026-03-03 17:00:00  | 02:10:00 | 1100     | 12500  | 10.5 km  | 507.7
2026-03-06 18:15:00  | 00:55:00 | 510      | 6800   | 5.2 km   | 556.4

Evening Stats:
 - Number of Workouts: 2
 - Average Duration:   01:32:30
 - Average Intensity:  532.1 Cal/Hr

---------------------------------------------------------------------------

Night Workouts
Date/Time            | Duration | Calories | Steps  | Distance | Cal/Hr
---------------------------------------------------------------------------
2026-03-02 22:15:00  | 00:45:30 | 380      | 4200   | 2.8 km   | 501.1

Night Stats:
 - Number of Workouts: 1
 - Average Duration:   00:45:30
 - Average Intensity:  501.1 Cal/Hr

---------------------------------------------------------------------------
```

**1.4**
After showing the report on-screen, the exact same text must be written to a text file named "fitness-report.txt". **You must use the same code to generate the text that is shown in the console as what gets written into the file.** This file must get created in the same folder as your Program.cs file. You must **not** cause the file to get opened automatically. Make sure you have try/catch to handle any errors that might happen.

## Bonus(es) 
### (5%) Load data from file
Instead of loading data from the given array, load it from a file instead. Use File.ReadLines() to read and process the text from the file one line at a time. Make sure you have try/catch to handle any errors that might happen. **You must include a paragraph as a comment in your code explaining how you learned how to do this.**

### (5%) Sorting
Sort the data so that the oldest Workout is shown first within each section of the report. **You must include a paragraph as a comment in your code explaining how you learned how to do this.**

## Implementation Requirements

**2.1** The top of your source file must have this header:
```csharp
/*
* Programming 2 - Assignment 4 – Winter 2026 
* Created by: YOUR NAME and ID
*
* Description: ...
*/
```

**2.2** Make your application's class **public**. This is required for the automated testing.

**2.3** Create a public enum type called **PartOfDay** with values to represent these 4 parts of a day (you choose what to name these members):
- the morning (05:00-11:59)
- the afternoon (12:00-16:59)
- evening (17:00-20:59)
- nighttime (21:00-04:59)  
**You must define them in that order and let C# assign numeric values itself.**

**2.4** Create a public struct called **Workout** that will hold the following:
| Field | Type | Contents |
| -------- | ---- | -------- |
| TBD | DateTime | Holds the date & time of the workout |
| TBD | int | The number of calories burned during the workout |
| TBD | int | The number of steps stepped |
| TBD | TimeSpan | How long the workout lasted |
| TBD | double | The distance covered in km |

Your Workout struct must have a *constructor* with this signature:
```csharp
/*
 * This constructor creates an instance of Workout using the provided data
 */
public Workout(DateTime date, int calories, int steps, TimeSpan duration, double distance)
```

Your Workout struct must also have these methods:
```csharp
/* This function will extract the individual pieces of data that we 
 * need from a string then create & return a new Workout instance based
 * on that data.
 *
 * The input string must be formatted with commas between the values
 * and the order of the values must be:
 *   date
 *   calories
 *   steps
 *   duration
 *   distance
 *
 * An example is:
 * "2026-03-01 08:30:00,2100,8500,01:15:00,6.2"
 */
public static Workout Parse(string data)
```
```csharp
/*
 * This function returns the number of calories burned per hour for the workout
 */
public double CaloriesPerHour()
```
```csharp
/*
 * This function returns when during the day the workout was (morning/afternoon/...)
 */
public PartOfDay Period()
```

**2.5** To generate your report, your program must have a function like:
```csharp
public static string ReportForPartOfDay(PartOfDay part, List<Workout> workouts);
```
and **you must call that function in a loop that is looping through all of the possible values for a PartOfDay.**


## Deliverables & Review
**Designs** Due March 30 2026, 10:00 PM  
Submission in Gradescope, pulling from your GitHub.
1. Block diagram showing the main functions and/or processes/jobs that your function needs to do and which parts use which functions. Save this as a PDF export of your diagram (you can export from draw.io/diagrams.net) in your github as a file called **diagram.pdf**
2. A text description of how you'll implement these two parts of your program:
    - "To load the data I will need to..."
    - "To generate the report I will need to..."
Each of those descriptions should be at least a few sentences long and just in plain English (not pseudo-code). Submit this as a separate PDF file, or include it as text in the same PDF as your block diagram.


**Implementation** Due April 2 2026, 10:00 PM  
Submission in Gradescope, pulling from your GitHub.

## Grading
| Item                   | Weight |
|------------------------|--------| 
| Configure Gradescope + GitHub | **5%** |
| Design                 | **30%** <br>15% for visual flowchart and/or block diagrams<br>15% for textual descriptions |
| Implementation         | **35%** <br>Program does what it is supposed to do |
| Code quality           | **20%** <br>no compiler warnings, naming conventions, using small functions, nice formatting etc.|
| Git Activity           | **10%** <br>I want to see multiple commits pushed to git (not everything magically done in one day) |

