public class MarketDataService
{
    private readonly List<Candle> _candles = new();
    private int _currentIndex = 0;

    public event Action<Candle>? OnNewCandle;

    // Load candles from CSV
    public void LoadFromCsv(string path)
    {
        // Skip header
        foreach (var line in File.ReadLines(path).Skip(1))
        {
            var parts = line.Split(',');
            // CSV: timestamp (Unix ms), open, high, low, close, optional volume
            var time = DateTimeOffset.FromUnixTimeMilliseconds(long.Parse(parts[0])).UtcDateTime;
            var candle = new Candle(
                time,
                decimal.Parse(parts[1]),
                decimal.Parse(parts[2]),
                decimal.Parse(parts[3]),
                decimal.Parse(parts[4]),
                parts.Length > 5 ? decimal.Parse(parts[5]) : 0
            );
            _candles.Add(candle);
        }
    }

    // Replay candles like live feed
    public async Task StartReplay(int delayMilliseconds = 500)
    {
        while (_currentIndex < _candles.Count)
        {
            var candle = _candles[_currentIndex];

            // Fire event for subscribers
            OnNewCandle?.Invoke(candle);

            _currentIndex++;

            await Task.Delay(delayMilliseconds);
        }
    }
}