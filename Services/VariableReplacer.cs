using System.Text.RegularExpressions;

namespace test.Services
{
    /// <summary>
    /// 变量替换器，用于替换字符串中的动态变量
    /// </summary>
    public class VariableReplacer
    {
        private readonly RandomDataGenerator _randomGenerator;

        public VariableReplacer(RandomDataGenerator randomGenerator)
        {
            _randomGenerator = randomGenerator;
        }

        /// <summary>
        /// 替换字符串中的变量
        /// </summary>
        public string ReplaceVariables(string input)
        {
            if (string.IsNullOrEmpty(input))
                return input;

            string result = input;
            DateTime now = DateTime.Now;

            // 随机手机号 {randphone}
            result = Regex.Replace(result, @"\{randphone\}", match => _randomGenerator.GenerateRandomPhone(), RegexOptions.IgnoreCase);

            // 时间戳（秒）{timestamp}
            result = Regex.Replace(result, @"\{timestamp\}", match => ((long)(now - new DateTime(1970, 1, 1)).TotalSeconds).ToString(), RegexOptions.IgnoreCase);

            // 时间戳（毫秒）{timestampms}
            result = Regex.Replace(result, @"\{timestampms\}", match => ((long)(now - new DateTime(1970, 1, 1)).TotalMilliseconds).ToString(), RegexOptions.IgnoreCase);

            // 日期时间 {datetime}
            result = Regex.Replace(result, @"\{datetime\}", match => now.ToString("yyyy-MM-dd HH:mm:ss"), RegexOptions.IgnoreCase);

            // 日期 {date}
            result = Regex.Replace(result, @"\{date\}", match => now.ToString("yyyy-MM-dd"), RegexOptions.IgnoreCase);

            // 时间 {time}
            result = Regex.Replace(result, @"\{time\}", match => now.ToString("HH:mm:ss"), RegexOptions.IgnoreCase);

            // 随机数 {random} 或 {random:min:max}
            result = Regex.Replace(result, @"\{random(?::(\d+):(\d+))?\}", match =>
            {
                if (match.Groups[1].Success && match.Groups[2].Success)
                {
                    int min = int.Parse(match.Groups[1].Value);
                    int max = int.Parse(match.Groups[2].Value);
                    return _randomGenerator.GenerateRandomInt(min, max).ToString();
                }
                return _randomGenerator.GenerateRandomInt().ToString();
            }, RegexOptions.IgnoreCase);

            // 随机字符串 {randstr:length}
            result = Regex.Replace(result, @"\{randstr:(\d+)\}", match =>
            {
                int length = int.Parse(match.Groups[1].Value);
                return _randomGenerator.GenerateRandomString(length);
            }, RegexOptions.IgnoreCase);

            // UUID {uuid}
            result = Regex.Replace(result, @"\{uuid\}", match => _randomGenerator.GenerateUuid(), RegexOptions.IgnoreCase);

            return result;
        }
    }
}

