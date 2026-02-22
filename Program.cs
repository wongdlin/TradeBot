var marketData = new MarketDataService();
var candleService = new CandleService();
var swingService = new SwingService(candleService);
var levelService = new LevelService();

// Load CSV
marketData.LoadFromCsv("eurusd-m15-bid-2025-01-01-2025-12-31.csv");

// Subscribe to candles: add to history first, then run swing detection
marketData.OnNewCandle += c =>
{
    candleService.AddCandle(c);
    swingService.ProcessCandle(c);
    levelService.ProcessCandle(c);
};

// Start replay (simulate live feed)
await marketData.StartReplay(50); // 200ms delay for faster testing