using WodToolkit.Http;
using System.Net;
using System.Text.Json;
using test.Models;

namespace test.Services
{
    /// <summary>
    /// HTTP 测试服务，负责执行 HTTP 请求测试
    /// </summary>
    public class HttpTestService
    {
        private readonly VariableReplacer _variableReplacer;
        private readonly FormDataParser _formDataParser;
         
        public HttpTestService(VariableReplacer variableReplacer, FormDataParser formDataParser)
        {
            _variableReplacer = variableReplacer;
            _formDataParser = formDataParser;
        }

        /// <summary>
        /// 发送 HTTP 请求
        /// </summary>
        public async Task<HttpRequestResult> SendHttpRequestAsync(
            string url, 
            string method, 
            string? postData, 
            string? userAgent, 
            int requestIndex)
        {
            var result = new HttpRequestResult
            {
                RequestIndex = requestIndex
            };

            try
            {
                DateTime requestStart = DateTime.Now;
                HttpRequestClass http = new HttpRequestClass();
                
                // 设置User-Agent
                if (!string.IsNullOrEmpty(userAgent))
                {
                    http.SetUserAgent(userAgent);
                }

                // 替换URL中的变量
                string finalUrl = _variableReplacer.ReplaceVariables(url);

                // 根据请求方法发送请求
                HttpMethod httpMethod = method.ToUpper() == "POST" ? HttpMethod.Post : HttpMethod.Get;
                
                if (httpMethod == HttpMethod.Post && !string.IsNullOrEmpty(postData))
                {
                    // POST请求：替换POST数据中的变量
                    string finalPostData = _variableReplacer.ReplaceVariables(postData);
                    
                    // 判断是否为JSON格式
                    if (_formDataParser.IsJsonFormat(finalPostData))
                    {
                        // JSON格式，尝试解析为对象或直接发送字符串
                        try
                        {
                            // 尝试解析JSON字符串为动态对象
                            using var doc = JsonDocument.Parse(finalPostData.Trim());
                            // 如果能解析，说明是有效JSON，直接发送字符串（库会自动设置Content-Type）
                            await http.Open(finalUrl, httpMethod).SendAsync(finalPostData.Trim());
                        }
                        catch
                        {
                            // 如果解析失败，仍然尝试发送字符串
                            await http.Open(finalUrl, httpMethod).SendAsync(finalPostData.Trim());
                        }
                    }
                    else
                    {
                        // 表单格式，解析为字典
                        var formData = _formDataParser.ParseFormData(finalPostData);
                        if (formData.Count > 0)
                        {
                            await http.Open(finalUrl, httpMethod).SendAsync(formData);
                        }
                        else
                        {
                            // 如果解析失败，直接发送原始字符串
                            await http.Open(finalUrl, httpMethod).SendAsync(finalPostData);
                        }
                    }
                }
                else
                {
                    // GET请求
                    await http.Open(finalUrl, httpMethod).SendAsync();
                }
                
                var responseData = http.GetResponse();

                DateTime requestEnd = DateTime.Now;
                TimeSpan responseTime = requestEnd - requestStart;

                result.StatusCode = responseData.StatusCode;
                result.ResponseTimeMs = responseTime.TotalMilliseconds;

                // 判断是否成功（状态码200-299视为成功）
                result.IsSuccess = responseData.StatusCode >= 200 && responseData.StatusCode < 300;
            }
            catch (Exception ex)
            {
                result.IsSuccess = false;
                result.ErrorMessage = ex.Message;
            }

            return result;
        }
    }
}

