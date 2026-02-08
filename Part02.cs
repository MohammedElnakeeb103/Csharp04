using System;

class Part02
{
    static void Main()
    {
        #region Article
    https://www.linkedin.com/posts/mohammed-elnakib-936244303_csharp-dotnet-softwaredevelopment-share-7426106197595934721-Txd8?utm_source=social_share_send&utm_medium=member_desktop_web&rcm=ACoAAE10rDoBzJ1AE_ec1NGEm6GmRGmwcceO8lU
    #endregion

        #region Enum DayOfWeek
        int input = 1;

        DayOfWeekEnum day =
            (DayOfWeekEnum)Enum.Parse(typeof(DayOfWeekEnum), input.ToString());

        Console.WriteLine(day);
        #endregion


        #region Question - Value outside 1 to 7
        // Causes invalid enum value or exception
        // Validation is required
        #endregion
    }
}

enum DayOfWeekEnum
{
    Monday = 1,
    Tuesday,
    Wednesday,
    Thursday,
    Friday,
    Saturday,
    Sunday
}
