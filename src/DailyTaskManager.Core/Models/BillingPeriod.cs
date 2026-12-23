using System;

namespace DailyTaskManager.Core.Models;

/// <summary>
/// The month as it is invoiced: from the 26th of the previous month to the 25th of the month.
/// A month is always given as its first day, so December 2026 is 26.11.2026. - 25.12.2026.
/// </summary>
public static class BillingPeriod
{
    public const int StartDay = 26;

    /// <summary>The billing month a day belongs to (from the 26th on it is already the next month)</summary>
    public static DateTime MonthOf(DateTime date)
    {
        var month = new DateTime(date.Year, date.Month, 1);
        return date.Day >= StartDay ? month.AddMonths(1) : month;
    }

    /// <summary>First day of the billing month: the 26th of the month before</summary>
    public static DateTime From(DateTime month) => new DateTime(month.Year, month.Month, 1).AddMonths(-1).AddDays(StartDay - 1);

    /// <summary>Last day of the billing month: the 25th</summary>
    public static DateTime To(DateTime month) => new DateTime(month.Year, month.Month, StartDay - 1);
}
