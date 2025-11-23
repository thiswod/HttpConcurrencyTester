namespace test.Services
{
    /// <summary>
    /// 表单数据解析器，用于解析表单格式的数据
    /// </summary>
    public class FormDataParser
    {
        /// <summary>
        /// 解析表单数据字符串为字典
        /// 支持格式: key=value&key2=value2
        /// </summary>
        public Dictionary<string, string> ParseFormData(string formData)
        {
            var result = new Dictionary<string, string>();
            
            if (string.IsNullOrEmpty(formData))
                return result;

            // 支持 key=value&key2=value2 格式
            string[] pairs = formData.Split('&');
            foreach (string pair in pairs)
            {
                string[] keyValue = pair.Split('=', 2);
                if (keyValue.Length == 2)
                {
                    string key = Uri.UnescapeDataString(keyValue[0].Trim());
                    string value = Uri.UnescapeDataString(keyValue[1].Trim());
                    result[key] = value;
                }
            }

            return result;
        }

        /// <summary>
        /// 判断字符串是否为 JSON 格式
        /// </summary>
        public bool IsJsonFormat(string data)
        {
            if (string.IsNullOrWhiteSpace(data))
                return false;

            string trimmed = data.Trim();
            return trimmed.StartsWith("{") || trimmed.StartsWith("[");
        }
    }
}

