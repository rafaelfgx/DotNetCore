namespace DotNetCore.Extensions;

public static class DateTimeExtensions
{
    private static readonly TimeSpan EndOfDay = new(23, 59, 59);

    public static List<(DateTime, DateTime)> Chunks(this DateTime startDate, DateTime endDate, int days)
    {
        endDate = endDate.Date.Add(EndOfDay);

        List<(DateTime, DateTime)> chunks = [];

        var currentDate = startDate;

        while (currentDate <= endDate)
        {
            var chunkEndDate = currentDate.AddDays(days).Add(EndOfDay);

            if (chunkEndDate > endDate) chunkEndDate = endDate;

            chunks.Add((currentDate, chunkEndDate));

            currentDate = chunkEndDate.AddSeconds(1);
        }

        return chunks;
    }
}
