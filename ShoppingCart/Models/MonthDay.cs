using ShoppingCart.Enums;

namespace ShoppingCart.Models;

public readonly struct MonthDay : IComparable<MonthDay>
{
    public Month Month { get; }
    public int Day { get; }

    public MonthDay(Month month, int day)
    {
        if (!Enum.IsDefined(month))
            throw new ArgumentOutOfRangeException(nameof(month), "Invalid month.");

        if (day < 1 || day > DateTime.DaysInMonth(2024, (int)month)) // 2024 is a leap year
            throw new ArgumentOutOfRangeException(nameof(day), $"Invalid day {day} for {month}.");

        Month = month;
        Day = day;
    }

    public int CompareTo(MonthDay other)
    {
        var monthCompare = ((int)Month).CompareTo((int)other.Month);
        return monthCompare != 0 ? monthCompare : Day.CompareTo(other.Day);
    }

    public static MonthDay FromDateTime(DateTime date) => new MonthDay((Month)date.Month, date.Day);

    public override string ToString() => $"{Month} {Day}";
}