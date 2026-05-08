namespace Topup.Shared;

 
    public class AppSettings
    {
        public string ShaparakBaseUrl { get; set; }
        public string HamrahBaseUrl { get; set; }
        public string SwitchBaseUrl { get; set; }
        public RetryConfig RetryConfig { get; set; }
        public IdempotencyConfig IdempotencyConfig { get; set; }
    }

    public class RetryConfig
    {
        public int MaxRetryCount { get; set; }
        public int BaseDelaySeconds { get; set; }
        public int MaxDelaySeconds { get; set; }
    }

    public class IdempotencyConfig
    {
        public int CacheExpiryHours { get; set; }
    }
 


