namespace ProjectBaseNetCore10.Domain.Extensions
{
    public static class DateTimeExtension
    {
        public static long ToUnixEpochDateInSeconds(this DateTime dateTime)
        {
            DateTimeOffset epochStart = new(1970, 1, 1, 0, 0, 0, TimeSpan.Zero);
            return (long)Math.Round((dateTime.ToUniversalTime() - epochStart).TotalSeconds);
        }
    }
}