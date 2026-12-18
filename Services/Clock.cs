using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace NetGenCalendar.Core.Services
{
    /// <summary>Produces clocks whose values are Unix seconds.</summary>
    public static class Clock
    {
        /// <summary>
        /// Counts up from the specified Unix second, or zero. When useCurrentEpoch is
        /// true, the current Unix second at the time of this call overrides startEpoch.
        /// The first value is emitted when enumeration begins; subsequent values reflect
        /// elapsed whole seconds.
        /// </summary>
        public static IAsyncEnumerable<long> CountUp(long startEpoch = 0, CancellationToken cancellationToken = default, bool useCurrentEpoch = false) => Count(useCurrentEpoch ? DateTimeOffset.UtcNow.ToUnixTimeSeconds() : startEpoch, 1, cancellationToken);

        /// <summary>
        /// Counts down from the specified Unix second, or the current Unix second at the
        /// time of this call. Counting continues below zero, reversing direction of counting effects. The first value is emitted
        /// when enumeration begins; subsequent values reflect elapsed whole seconds.
        /// </summary>
        public static IAsyncEnumerable<long> CountDown(long? startEpoch = null, CancellationToken cancellationToken = default) => Count(startEpoch ?? DateTimeOffset.UtcNow.ToUnixTimeSeconds(), -1, cancellationToken);

        private static async IAsyncEnumerable<long> Count(long startEpoch, int direction,
            [EnumeratorCancellation] CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var elapsed = Stopwatch.StartNew();
            long lastSeconds = 0;
            yield return startEpoch;

            while (true)
            {
                cancellationToken.ThrowIfCancellationRequested();
                long ticks = elapsed.Elapsed.Ticks;
                long seconds = ticks / TimeSpan.TicksPerSecond;
                if (seconds > lastSeconds)
                {
                    lastSeconds = seconds;
                    yield return checked(startEpoch + direction * seconds);
                }
                else
                {
                    long remainingTicks = TimeSpan.TicksPerSecond - ticks % TimeSpan.TicksPerSecond;
                    await Task.Delay(TimeSpan.FromTicks(remainingTicks), cancellationToken);
                }
            }
        }
    }
}