namespace test.Services
{
    /// <summary>
    /// 随机数据生成器，用于生成各种随机数据
    /// </summary>
    public class RandomDataGenerator
    {
        private readonly Random _random;

        public RandomDataGenerator()
        {
            _random = new Random();
        }

        /// <summary>
        /// 生成随机手机号（中国手机号格式）
        /// </summary>
        public string GenerateRandomPhone()
        {
            // 中国手机号前缀
            string[] prefixes = { "130", "131", "132", "133", "134", "135", "136", "137", "138", "139",
                                 "150", "151", "152", "153", "155", "156", "157", "158", "159",
                                 "180", "181", "182", "183", "184", "185", "186", "187", "188", "189" };
            
            string prefix = prefixes[_random.Next(prefixes.Length)];
            string suffix = _random.Next(10000000, 99999999).ToString();
            return prefix + suffix;
        }

        /// <summary>
        /// 生成指定长度的随机字符串
        /// </summary>
        public string GenerateRandomString(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[_random.Next(s.Length)]).ToArray());
        }

        /// <summary>
        /// 生成随机整数
        /// </summary>
        public int GenerateRandomInt()
        {
            return _random.Next();
        }

        /// <summary>
        /// 生成指定范围内的随机整数
        /// </summary>
        public int GenerateRandomInt(int min, int max)
        {
            return _random.Next(min, max + 1);
        }

        /// <summary>
        /// 生成 UUID
        /// </summary>
        public string GenerateUuid()
        {
            return Guid.NewGuid().ToString();
        }
    }
}

