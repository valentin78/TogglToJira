namespace TogglToJira.Services.Extensions;

public static class DateTimeExtensions
{
    // Toggl is expecting dates in ISO 8601 https://en.wikipedia.org/wiki/ISO_8601 with timezone offset
    // eg; "2020-05-20T04:51:50+00:00"
    // Because of timezones we want to slice off the Z from the ISO string and add the local offset
    // This gives us an offset from midnight of the date (eg in NZ a date of 20/05/20 should actually be to 12pm on the 19th UTC)
    public static string ToTogglFormat(this DateTime dateTime)
    {
        var isoOffset = DateTimeOffset.Now.ToString("zzz");
        return dateTime.Date.ToString("yyyy-MM-dd'T'HH:mm:ss.fff") + isoOffset;
    }
}