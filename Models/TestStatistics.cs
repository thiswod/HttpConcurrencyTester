namespace test.Models
{
    /// <summary>
    /// 测试统计信息
    /// </summary>
    public class TestStatistics
    {
        private int _successCount = 0;
        private int _failCount = 0;

        /// <summary>
        /// 成功请求数
        /// </summary>
        public int SuccessCount => _successCount;

        /// <summary>
        /// 失败请求数
        /// </summary>
        public int FailCount => _failCount;

        /// <summary>
        /// 总请求数
        /// </summary>
        public int TotalCount => _successCount + _failCount;

        /// <summary>
        /// 成功率（百分比）
        /// </summary>
        public double SuccessRate
        {
            get
            {
                if (TotalCount == 0) return 0;
                return (_successCount * 100.0) / TotalCount;
            }
        }

        /// <summary>
        /// 增加成功计数
        /// </summary>
        public void IncrementSuccess()
        {
            Interlocked.Increment(ref _successCount);
        }

        /// <summary>
        /// 增加失败计数
        /// </summary>
        public void IncrementFail()
        {
            Interlocked.Increment(ref _failCount);
        }

        /// <summary>
        /// 重置统计信息
        /// </summary>
        public void Reset()
        {
            _successCount = 0;
            _failCount = 0;
        }
    }
}

