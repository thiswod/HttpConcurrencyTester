namespace test.Models
{
    /// <summary>
    /// HTTP 请求结果
    /// </summary>
    public class HttpRequestResult
    {
        /// <summary>
        /// 请求索引
        /// </summary>
        public int RequestIndex { get; set; }

        /// <summary>
        /// 是否成功
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// HTTP 状态码
        /// </summary>
        public int StatusCode { get; set; }

        /// <summary>
        /// 响应时间（毫秒）
        /// </summary>
        public double ResponseTimeMs { get; set; }

        /// <summary>
        /// 错误消息（如果有）
        /// </summary>
        public string? ErrorMessage { get; set; }
    }
}

