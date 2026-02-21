public class CandleService 
{
    private readonly List<Candle> _candles = new();
    
    public void AddCandle(Candle candle)
    {
        _candles.Add(candle);
    }

    public Candle GetLast()
    {
        if (_candles.Count == 0)
        {
            throw new InvalidOperationException("No candles available");
        }
        return _candles[^1];
    }

    public List<Candle> GetLastCandles(int count)
    {
        if (count > _candles.Count)
            count = _candles.Count;
        return _candles.GetRange(_candles.Count - count, count);
    }

    public Candle GetPrevious(int barsBack)
    {
        if (barsBack >= _candles.Count)
            throw new InvalidOperationException("Not enough candles in history.");
        return _candles[_candles.Count - 1 - barsBack];
    }

    public IReadOnlyList<Candle> GetAll() => _candles.AsReadOnly();
}