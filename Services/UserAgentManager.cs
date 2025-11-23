namespace test.Services
{
    /// <summary>
    /// User-Agent 管理器，提供内置 UA 列表和获取功能
    /// </summary>
    public class UserAgentManager
    {
        private readonly Dictionary<string, string> _builtInUAs;

        public UserAgentManager()
        {
            _builtInUAs = new Dictionary<string, string>
            {
                { "Chrome Windows", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36" },
                { "Chrome Mac", "Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36" },
                { "Firefox Windows", "Mozilla/5.0 (Windows NT 10.0; Win64; x64; rv:121.0) Gecko/20100101 Firefox/121.0" },
                { "Firefox Mac", "Mozilla/5.0 (Macintosh; Intel Mac OS X 10.15; rv:121.0) Gecko/20100101 Firefox/121.0" },
                { "Safari Mac", "Mozilla/5.0 (Macintosh; Intel Mac OS X 10_15_7) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/17.1 Safari/605.1.15" },
                { "Edge Windows", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36 Edg/120.0.0.0" },
                { "Opera Windows", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Safari/537.36 OPR/106.0.0.0" },
                { "移动端 Chrome", "Mozilla/5.0 (Linux; Android 13; SM-S918B) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0.0.0 Mobile Safari/537.36" },
                { "移动端 Safari", "Mozilla/5.0 (iPhone; CPU iPhone OS 17_1 like Mac OS X) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/17.1 Mobile/15E148 Safari/604.1" }
            };
        }

        /// <summary>
        /// 获取所有内置 UA 名称列表
        /// </summary>
        public IEnumerable<string> GetBuiltInUANames()
        {
            return _builtInUAs.Keys;
        }

        /// <summary>
        /// 根据名称获取 User-Agent 字符串
        /// </summary>
        public string? GetUserAgent(string name)
        {
            return _builtInUAs.TryGetValue(name, out var ua) ? ua : null;
        }

        /// <summary>
        /// 检查是否存在指定的 UA 名称
        /// </summary>
        public bool Contains(string name)
        {
            return _builtInUAs.ContainsKey(name);
        }
    }
}

