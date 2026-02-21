public class SwingService
{
    private readonly CandleService _candleService;
    private readonly List<Candle> _swingHighs = new();
    private readonly List<Candle> _swingLows = new();
    private readonly int _lookback;

    public SwingService(CandleService candleService, int lookback = 1)
    {
        _candleService = candleService;
        _lookback = lookback;
    }

    public void ProcessCandle(Candle newCandle)
    {
        // Always add the new candle to CandleService first (already done)
        DetectSwing();
    }

    private void DetectSwing()
    {
        var candles = _candleService.GetLastCandles(_lookback * 2 + 1);
        if (candles.Count < _lookback * 2 + 1)
        {
            Console.WriteLine("Not enough candles");
            return;
        }

        var middleIndex = _lookback;
        var middle = candles[middleIndex];

        if (IsSwingHigh(candles, middleIndex)){
            _swingHighs.Add(middle);
            Console.WriteLine("Swing High: " + middle.Time);
        }

        if (IsSwingLow(candles, middleIndex))
        {
            _swingLows.Add(middle);
            Console.WriteLine("Swing Low: " + middle.Time);
        }
    }

    private bool IsSwingHigh(List<Candle> candles, int index)
    {
        var middle = candles[index].High;
        for (int i = 0; i < candles.Count; i++)
        {
            if (i == index) continue;
            if (candles[i].High >= middle) return false;
        }
        return true;
    }

    private bool IsSwingLow(List<Candle> candles, int index)
    {
        var middle = candles[index].Low;
        for (int i = 0; i < candles.Count; i++)
        {
            if (i == index) continue;
            if (candles[i].Low <= middle) return false;
        }
        return true;
    }

    public IReadOnlyList<Candle> GetSwingHighs() => _swingHighs.AsReadOnly();
    public IReadOnlyList<Candle> GetSwingLows() => _swingLows.AsReadOnly();
}