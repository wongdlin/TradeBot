public class LevelService
{
    private DateTime? _currentDay;
    private DateTime? _previousDay;
    private decimal? _currentDayHigh;
    private decimal? _currentDayLow;
    private decimal? _previousDayHigh;
    private decimal? _previousDayLow;

    public void ProcessCandle(Candle candle)
    {
        var candleDate = candle.Time.Date;

        if (_currentDay is null || candleDate != _currentDay)
        {
            // New day: current becomes previous, then start new current
            if (_currentDay is not null)
            {
                _previousDay = _currentDay;
                _previousDayHigh = _currentDayHigh;
                _previousDayLow = _currentDayLow;

                Console.WriteLine("Previous Day High: " + _previousDayHigh);
                Console.WriteLine("Previous Day Low: " + _previousDayLow);
            }

            _currentDay = candleDate;
            _currentDayHigh = candle.High;
            _currentDayLow = candle.Low;
            return;
        }

        // Same day: update high/low
        _currentDayHigh = _currentDayHigh is null ? candle.High : decimal.Max(_currentDayHigh.Value, candle.High);
        _currentDayLow = _currentDayLow is null ? candle.Low : decimal.Min(_currentDayLow.Value, candle.Low);
    }
}