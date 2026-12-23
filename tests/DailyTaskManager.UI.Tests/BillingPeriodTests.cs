using System;
using DailyTaskManager.Core.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace DailyTaskManager.UI.Tests;

[TestClass]
public class BillingPeriodTests
{
    [TestMethod]
    public void Month_RunsFromThe26thToThe25th()
    {
        var december = new DateTime(2026, 12, 1);
        Assert.AreEqual(new DateTime(2026, 11, 26), BillingPeriod.From(december));
        Assert.AreEqual(new DateTime(2026, 12, 25), BillingPeriod.To(december));
    }

    [TestMethod]
    public void January_StartsInTheYearBefore()
    {
        Assert.AreEqual(new DateTime(2026, 12, 26), BillingPeriod.From(new DateTime(2027, 1, 1)));
    }

    [TestMethod]
    public void Day_BelongsToTheNextMonthFromThe26th()
    {
        Assert.AreEqual(new DateTime(2026, 12, 1), BillingPeriod.MonthOf(new DateTime(2026, 11, 26)));
        Assert.AreEqual(new DateTime(2026, 12, 1), BillingPeriod.MonthOf(new DateTime(2026, 12, 25, 23, 59, 0)));
        Assert.AreEqual(new DateTime(2027, 1, 1), BillingPeriod.MonthOf(new DateTime(2026, 12, 26)));
    }
}
