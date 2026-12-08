public readonly struct MonthDay : IComparable<MonthDay>
{
    public Month Month { get; }
    public int Day { get; }

    public int CompareTo(MonthDay other)
    {
        var monthCompare = ((int)Month).CompareTo((int)other.Month);
        return monthCompare != 0 ? monthCompare : Day.CompareTo(other.Day);
    }

    public static MonthDay FromDateTime(DateTime date) => new MonthDay((Month)date.Month, date.Day);

    public override string ToString() => $"{Month} {Day}";
}