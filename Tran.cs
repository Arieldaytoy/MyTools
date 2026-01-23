using MyApps.Properties;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using OpenapiDemo;
using System.Data.SQLite;
using System.Text;
using TencentCloud.Common;
using TencentCloud.Tmt.V20180321;
using TencentCloud.Tmt.V20180321.Models;

using AlibabaCloud.TeaUtil.Models;

using Task = System.Threading.Tasks.Task;

namespace MyApps
{
    public partial class Tran : Form
    {
        // 声明一个只读字段，用于存储父窗体的引用，可以为null
        private readonly CollectionOfSmallTools? parentForm;
        public string app_Id = "";
        public string api_Id = "";
        public string api_Key = "";

        /// <summary>
        /// 百度翻译引擎（支持通用版和词典版）
        /// </summary>
        /// <param name="appId">百度APIID</param>
        /// <param name="apiKey">百度APIKey</param>
        internal class BaiduTranslator(string appId, string apiKey)
        {
            private readonly string _appId = appId;
            private readonly string _apiKey = apiKey;

            /// <summary>
            /// 获取百度AI开放平台AccessToken
            /// </summary>
            private async Task<string> GetBaiduAccessToken(string apiKey, string secretKey)
            {
                // 百度AI开放平台认证地址
                string authUrl = $"https://aip.baidubce.com/oauth/2.0/token?grant_type=client_credentials&client_id={apiKey}&client_secret={secretKey}";

                using HttpClient httpClient = new();
                try
                {
                    HttpResponseMessage response = await httpClient.GetAsync(authUrl);
                    response.EnsureSuccessStatusCode();

                    string responseContent = await response.Content.ReadAsStringAsync();
                    var json = JObject.Parse(responseContent);

                    // 检查是否有错误
                    if (json.TryGetValue("error", out var error))
                    {
                        string errorDesc = json["error_description"]?.ToString() ?? "未知错误";
                        throw new Exception($"获取AccessToken失败: {error} - {errorDesc}");
                    }

                    // 提取access_token
                    string? accessToken = json["access_token"]?.ToString();

                    if (string.IsNullOrEmpty(accessToken))
                    {
                        throw new Exception("API响应中未找到access_token");
                    }

                    return accessToken;
                }
                catch (HttpRequestException ex)
                {
                    throw new Exception($"请求AccessToken接口失败: {ex.Message}", ex);
                }
                catch (JsonException ex)
                {
                    throw new Exception($"解析AccessToken响应失败: {ex.Message}", ex);
                }
            }

            /// <summary>
            /// 百度翻译（通用版）
            /// </summary>
            public async Task<string?> BaiDuTranslate(string mergedText, string sourceLang, string targetLang)
            {
                return await BaiDuTranslateInternal(mergedText, sourceLang, targetLang, false);
            }


            /// <summary>
            /// 内部翻译方法
            /// </summary>
            /// <param name="useDict">是否使用词典版API</param>
            private async Task<string?> BaiDuTranslateInternal(string mergedText, string sourceLang, string targetLang, bool useDict)
            {
                try
                {
                    string accessToken = await GetBaiduAccessToken(_appId, _apiKey);

                    // 选择API端点
                    string url = useDict
                        ? "https://aip.baidubce.com/rpc/2.0/mt/texttrans-with-dict/v1"
                        : "https://aip.baidubce.com/rpc/2.0/mt/texttrans/v1";

                    url += $"?access_token={accessToken}";

                    using HttpClient httpClient = new();

                    // 构建请求体
                    var requestData = new
                    {
                        q = mergedText,
                        from = sourceLang,
                        to = targetLang,
                        // 词典版特有的参数（可选）
                        needIntervene = useDict ? 1 : 0  // 是否需要术语库干预
                    };

                    string jsonContent = JsonConvert.SerializeObject(requestData);
                    var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                    HttpResponseMessage response = await httpClient.PostAsync(url, content);
                    response.EnsureSuccessStatusCode();

                    string responseContent = await response.Content.ReadAsStringAsync();
                    return BaiduParseTranslationResult(responseContent, useDict);
                }
                catch (HttpRequestException e)
                {
                    return $"请求异常: {e.Message}";
                }
                catch (Exception ex)
                {
                    return $"翻译异常: {ex.Message}";
                }
            }

            /// <summary>
            /// 解析百度翻译结果（支持通用版和词典版）
            /// </summary>
            public static string BaiduParseTranslationResult(string jsonResponse, bool isDictVersion = false)
            {
                try
                {
                    var json = JObject.Parse(jsonResponse);

                    // 检查错误
                    if (json.TryGetValue("error_code", out var errorCode))
                    {
                        var errorMsg = json["error_msg"]?.ToString() ?? "未知错误";
                        return $"API错误：{errorCode} - {errorMsg}";
                    }

                    var result = json["result"];
                    if (result == null)
                        return "无有效翻译结果";

                    // 提取翻译结果
                    var translations = result["trans_result"]?
                        .Where(t => t["dst"]?.Type == JTokenType.String)
                        .Select(t => t["dst"]!.ToString())
                        .ToArray() ?? [];

                    string translationText = translations.Length > 0
                        ? string.Join(Environment.NewLine, translations)
                        : "无有效翻译结果";

                    // 如果是词典版，尝试提取词典信息
                    if (isDictVersion && result["dict"] != null)
                    {
                        var dictEntries = result["dict"]?
                            .Select(d => FormatDictEntry(d))
                            .Where(s => !string.IsNullOrEmpty(s))
                            .ToArray() ?? [];

                        if (dictEntries.Length > 0)
                        {
                            translationText = "📚 词典释义：" + Environment.NewLine +
                                            string.Join(Environment.NewLine + Environment.NewLine, dictEntries) +
                                            Environment.NewLine + Environment.NewLine +
                                            "📖 翻译结果：" + Environment.NewLine + translationText;
                        }
                    }

                    return translationText;
                }
                catch (JsonException ex)
                {
                    return $"JSON解析异常：{ex.Message}";
                }
                catch (Exception ex)
                {
                    return $"系统错误：{ex.GetType().Name} - {ex.Message}";
                }
            }

            /// <summary>
            /// 格式化词典条目
            /// </summary>
            private static string FormatDictEntry(JToken dictEntry)
            {
                try
                {
                    string word = dictEntry["word"]?.ToString() ?? "";
                    var means = dictEntry["means"]?.ToObject<List<string>>() ?? new List<string>();

                    if (string.IsNullOrEmpty(word) || means.Count == 0)
                        return "";

                    return $"{word}: {string.Join("; ", means)}";
                }
                catch
                {
                    return "";
                }
            }
        }

        /// <summary>
        /// 腾讯翻译引擎
        /// </summary>
        internal class TencentTranslator
        {
            private readonly TmtClient _client;
            /// <summary>
            /// 腾讯翻译API
            /// </summary>
            /// <param name="secretId">腾讯APIID</param>
            /// <param name="secretKey">腾讯APIKey</param>
            public TencentTranslator(string secretId, string secretKey)
            {
                Credential cred = new() { SecretId = secretId, SecretKey = secretKey };
                _client = new TmtClient(cred, "ap-beijing");
            }
            /// <summary>
            /// 腾讯翻译
            /// </summary>
            /// <param name="mergedText">翻译内容</param>
            /// <param name="sourceLang">源语言</param>
            /// <param name="targetLang">目标语言</param>
            /// <returns></returns>
            public async Task<string?> TXTranslate(string mergedText, string sourceLang, string targetLang)
            {
                try
                {
                    TextTranslateRequest req = new()
                    {
                        SourceText = mergedText,
                        Source = sourceLang,
                        Target = targetLang,
                        ProjectId = 0
                    };
                    TextTranslateResponse resp = await _client.TextTranslate(req);
                    return resp.TargetText;
                }
                catch (Exception ex) { return $"腾讯翻译失败: {ex.Message}"; }
            }
        }
        /// <summary>
        /// 有道翻译引擎
        /// </summary>
        /// <param name="appId"></param>
        /// <param name="apiKey"></param>
        internal class YouDaoTranslator(string appId, string apiKey)
        {
            readonly string yd_AppID = appId;
            readonly string yd_APIKey = apiKey;
            private static readonly HttpClient httpClient = new();
            private static readonly string[] value = ["application/x-www-form-urlencoded"];
            public class YoudaoTranslationResult
            {
                [JsonProperty("translation")]
                public List<string>? Translation { get; set; }
                [JsonProperty("errorCode")]
                public string? ErrorCode { get; set; }
            }
            private Dictionary<String, String[]> CreateRequestParams(string mergedText, string sourceLang, string targetLang)
            {
                // note: 将下列变量替换为需要请求的参数
                string q = mergedText;
                string from = sourceLang;
                string to = targetLang;
                string vocabId = yd_AppID;
                return new Dictionary<string, string[]>()
                {
                    { "q", new string[]{q}},
                    {"from", new string[]{from}},
                    {"to", new string[]{to}},
                    {"vocabId", new string[]{vocabId}}
                };
            }
            public string YDTranslate(string mergedText, string sourceLang, string targetLang)
            {
                // 添加请求参数
                Dictionary<String, String[]> paramsMap = CreateRequestParams(mergedText, sourceLang, targetLang);
                // 添加鉴权相关参数
                AuthV3Util.addAuthParams(yd_AppID, yd_APIKey, paramsMap);
                Dictionary<String, String[]> header = new() { { "Content-Type", value } };
                // 请求api服务
                byte[] result = HttpUtil.doPost("https://openapi.youdao.com/api", header, paramsMap, "application/json");
                string resStr = Encoding.UTF8.GetString(result);
                resStr=ParseYoudaoTranslationResult(resStr);
                return resStr;
            }
            public static string ParseYoudaoTranslationResult(string jsonResult)
            {
                try
                {
                    var result = JsonConvert.DeserializeObject<YoudaoTranslationResult>(jsonResult);
                    if (result != null && result.ErrorCode == "0")
                    {
                        // 这里只返回第一个翻译结果，可以根据需要调整
                        return result.Translation?.FirstOrDefault() ?? "No translation available.";
                    }
                    else
                    {
                        // 处理错误情况
                        return "Error occurred: " + result?.ErrorCode;
                    }
                }
                catch (JsonException jsonEx)
                {
                    // 处理JSON解析异常
                    return "JSON parsing error: " + jsonEx.Message;
                }
                catch (Exception ex)
                {
                    // 处理其他异常
                    return "An error occurred: " + ex.Message;
                }
            }
        }

        /// <summary>
        /// 阿里云翻译引擎
        /// </summary>
        internal class AlibabaTranslator
        {
            private readonly string _accessKeyId;
            private readonly string _accessKeySecret;
            private readonly string _regionId;

            /// <summary>
            /// 阿里云翻译API
            /// </summary>
            /// <param name="accessKeyId">阿里云AccessKey ID</param>
            /// <param name="accessKeySecret">阿里云AccessKey Secret</param>
            /// <param name="regionId">地域ID，如：cn-hangzhou</param>
            public AlibabaTranslator(string accessKeyId, string accessKeySecret, string regionId = "cn-hangzhou")
            {
                _accessKeyId = accessKeyId;
                _accessKeySecret = accessKeySecret;
                _regionId = regionId;
            }

            /// <summary>
            /// 阿里云翻译
            /// </summary>
            /// <param name="text">翻译内容</param>
            /// <param name="sourceLang">源语言代码</param>
            /// <param name="targetLang">目标语言代码</param>
            /// <returns>翻译结果</returns>
            public async Task<string?> AliyunTranslate(string text, string sourceLang, string targetLang)
            {
                try
                {
                    // 创建配置
                    AlibabaCloud.OpenApiClient.Models.Config config = new()
                    {
                        AccessKeyId = _accessKeyId,
                        AccessKeySecret = _accessKeySecret,
                        RegionId = _regionId,
                        Endpoint = "mt.cn-hangzhou.aliyuncs.com"
                    };

                    // 创建客户端
                    var client = new AlibabaCloud.SDK.Alimt20190107.Client(config);

                    // 创建请求
                    var translateRequest = new AlibabaCloud.SDK.Alimt20190107.Models.TranslateGeneralRequest
                    {
                        FormatType = "text",  // 文本格式
                        SourceLanguage = ConvertLanguageCode(sourceLang, true),  // 转换为阿里云语言代码
                        TargetLanguage = ConvertLanguageCode(targetLang, false), // 转换为阿里云语言代码
                        SourceText = text,
                        Scene = "general"  // 通用场景
                    };

                    // 执行翻译请求
                    var response = await client.TranslateGeneralAsync(translateRequest);

                    // 检查响应
                    if (response?.Body?.Data?.Translated != null)
                    {
                        return response.Body.Data.Translated;
                    }
                    else
                    {
                        return "翻译结果为空";
                    }
                }
                //catch (AlibabaCloud.TeaUtil..TeaException.TeaException teaEx)
                //{
                //    return $"阿里云翻译失败 (TeaException): {teaEx.Message}";
                //}
                catch (Exception ex)
                {
                    return $"阿里云翻译失败: {ex.Message}";
                }
            }

            /// <summary>
            /// 将通用语言代码转换为阿里云特定的语言代码
            /// </summary>
            /// <param name="commonLangCode">通用语言代码</param>
            /// <param name="isSource">是否为源语言</param>
            /// <returns>阿里云语言代码</returns>
            private string ConvertLanguageCode(string commonLangCode, bool isSource)
            {
                // 自动检测
                if (commonLangCode == "auto")
                {
                    return "auto";
                }

                // 阿里云语言代码映射
                var languageMap = new Dictionary<string, string>
        {
            // 中文相关
            { "zh", "zh" },         // 简体中文
            { "cht", "zh-tw" },     // 繁体中文
            { "yue", "yue" },       // 粤语（阿里云可能不支持，需确认）
            { "wyw", "zh" },        // 文言文（用简体中文代替）
            
            // 主要语言
            { "en", "en" },         // 英语
            { "jp", "ja" },         // 日语（阿里云使用ja）
            { "ja", "ja" },         // 日语
            { "kor", "ko" },        // 韩语
            { "ko", "ko" },         // 韩语
            
            // 欧洲语言
            { "fra", "fr" },        // 法语
            { "fr", "fr" },         // 法语
            { "spa", "es" },        // 西班牙语
            { "es", "es" },         // 西班牙语
            { "de", "de" },         // 德语
            { "it", "it" },         // 意大利语
            { "ru", "ru" },         // 俄语
            { "pt", "pt" },         // 葡萄牙语
            { "nl", "nl" },         // 荷兰语
            { "pl", "pl" },         // 波兰语
            
            // 其他语言
            { "th", "th" },         // 泰语
            { "ara", "ar" },        // 阿拉伯语
            { "ar", "ar" },         // 阿拉伯语
            { "el", "el" },         // 希腊语
            { "hu", "hu" },         // 匈牙利语
            { "cs", "cs" },         // 捷克语
            { "sv", "sv" },         // 瑞典语
            { "da", "da" },         // 丹麦语
            { "fi", "fi" },         // 芬兰语
            { "ro", "ro" },         // 罗马尼亚语
            { "sk", "sk" },         // 斯洛伐克语
            { "bg", "bg" },         // 保加利亚语
            { "sl", "sl" },         // 斯洛文尼亚语
            { "et", "et" },         // 爱沙尼亚语
            { "lv", "lv" },         // 拉脱维亚语
            { "lt", "lt" },         // 立陶宛语
            { "ms", "ms" },         // 马来语
            { "vi", "vi" },         // 越南语
            { "id", "id" },         // 印尼语
            { "hi", "hi" },         // 印地语
            { "tr", "tr" },         // 土耳其语
            { "he", "he" },         // 希伯来语
            { "fa", "fa" }          // 波斯语
        };

                // 如果找到映射，返回映射值，否则返回原值
                if (languageMap.TryGetValue(commonLangCode.ToLower(), out var aliCode))
                {
                    return aliCode;
                }

                // 如果没有找到映射，尝试使用前两位字符
                if (commonLangCode.Length >= 2)
                {
                    var shortCode = commonLangCode.Substring(0, 2).ToLower();
                    if (languageMap.TryGetValue(shortCode, out aliCode))
                    {
                        return aliCode;
                    }
                }

                // 如果仍然没有找到，返回原值
                return commonLangCode;
            }

            /// <summary>
            /// 测试阿里云API连接
            /// </summary>
            /// <returns>测试结果</returns>
            public async Task<string> TestConnection()
            {
                try
                {
                    AlibabaCloud.OpenApiClient.Models.Config config = new()
                    {
                        AccessKeyId = _accessKeyId,
                        AccessKeySecret = _accessKeySecret,
                        RegionId = _regionId,
                        Endpoint = "mt.cn-hangzhou.aliyuncs.com"
                    };

                    var client = new AlibabaCloud.SDK.Alimt20190107.Client(config);

                    // 发送一个简单的测试请求
                    var testRequest = new AlibabaCloud.SDK.Alimt20190107.Models.TranslateGeneralRequest
                    {
                        FormatType = "text",
                        SourceLanguage = "en",
                        TargetLanguage = "zh",
                        SourceText = "test",
                        Scene = "general"
                    };

                    var response = await client.TranslateGeneralAsync(testRequest);

                    if (response?.StatusCode == 200)
                    {
                        return "✅ 阿里云翻译API连接成功";
                    }
                    else
                    {
                        return $"⚠️ 阿里云翻译API响应异常: {response?.StatusCode}";
                    }
                }
                catch (Exception ex)
                {
                    return $"❌ 阿里云翻译API连接失败: {ex.Message}";
                }
            }
        }



        /// <summary>
        /// 本地SQLite词典翻译引擎
        /// </summary>
        internal class LocalDictionaryTranslator
        {
            // 假设你的 ecdict.db 文件已设置为“复制到输出目录”
            // 因此它会在应用程序的启动目录（如 bin\Debug）中
            private static readonly string DbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "stardict.db");
            private static readonly string ConnectionString = $"Data Source={DbPath};Version=3;";

            /// <summary>
            /// 查询本地SQLite词典（主要针对单词或简单短语）
            /// </summary>
            /// <param name="englishWord">要查询的英文单词</param>
            /// <returns>中文释义，若未找到则返回null</returns>
            public static string? QueryLocalDict(string englishWord)
            {
                if (string.IsNullOrWhiteSpace(englishWord)) return null;

                string cleanWord = englishWord.Trim().ToLower();

                try
                {
                    using var connection = new SQLiteConnection($"Data Source={DbPath};Version=3;");
                    connection.Open();

                    // 查询音标和翻译两个字段
                    string sql = "SELECT phonetic, translation FROM stardict WHERE word = @word LIMIT 1";
                    using var command = new SQLiteCommand(sql, connection);
                    command.Parameters.AddWithValue("@word", cleanWord);

                    using var reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        // 从读取器中获取两个字段的值
                        var phonetic = reader["phonetic"]?.ToString();
                        var translation = reader["translation"]?.ToString();

                        // 按照你想要的格式组织结果
                        var result = new StringBuilder();
                        if (!string.IsNullOrEmpty(phonetic))
                        {
                            result.AppendLine($"音标: {phonetic}");
                        }
                        if (!string.IsNullOrEmpty(translation))
                        {
                            result.AppendLine($"常见释义:");
                            // 将翻译结果中的 \n 替换为环境换行符，并添加适当的格式
                            var formattedTranslation = translation.Replace("\\n", "\n");
                            result.AppendLine(formattedTranslation);
                        }

                        return result.ToString();
                    }
                    else
                    {
                        return null; // 未找到单词
                    }
                }
                catch (SQLiteException ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[SQLite Error] {ex.Message}");
                    return null;
                }
            }

            /// <summary>
            /// 尝试使用本地词典翻译。如果是单词则查询，如果是段落则返回null。
            /// </summary>
            public string? TryTranslateLocally(string inputText, string sourceLang, string targetLang)
            {
                // *** 核心逻辑：决定什么情况使用本地词典 ***
                // 这里是一个简单策略：仅当源语言是英语且目标语言是中文，且输入是单个单词（不含空格、标点）时查询
                if (sourceLang.Equals("en", StringComparison.OrdinalIgnoreCase) &&
                    targetLang.Equals("zh", StringComparison.OrdinalIgnoreCase))
                {
                    // 简单判断是否为单个英文单词（可根据需要调整逻辑）
                    if (IsSingleEnglishWord(inputText))
                    {
                        return QueryLocalDict(inputText);
                    }
                }
                // 可以在这里扩展其他语言对的支持，例如日->中、韩->中等
                // else if (sourceLang.Equals("jp") && targetLang.Equals("zh")) ...

                return null; // 不符合本地查询条件，返回null以使用API
            }

            /// <summary>
            /// 简单判断字符串是否为单个英文单词
            /// </summary>
            private bool IsSingleEnglishWord(string text)
            {
                string trimmed = text.Trim();
                // 检查：非空、不含空格、不含常见句子标点、主要由字母组成
                return !string.IsNullOrEmpty(trimmed) &&
                       !trimmed.Contains(' ') &&
                       !trimmed.Contains('.') &&
                       !trimmed.Contains('?') &&
                       !trimmed.Contains('!') &&
                       System.Text.RegularExpressions.Regex.IsMatch(trimmed, @"^[a-zA-Z-']+$");
            }
        }


        // 语言名称与代码的映射字典
        private readonly Dictionary<string, string> langCodeMap = new()
        {
                // 自动检测语言（适用于源语言）
                { "自动检测", "auto" }, 
                // 主要语言
                { "中文", "zh" },         // 简体中文
                { "英语", "en" },         // 英语
                { "粤语", "yue" },        // 粤语
                { "文言文", "wyw" },      // 文言文
                { "日语", "jp" },         // 日语
                { "韩语", "kor" },        // 韩语
                { "法语", "fra" },        // 法语
                { "西班牙语", "spa" },    // 西班牙语
                { "泰语", "th" },         // 泰语
                { "阿拉伯语", "ara" },    // 阿拉伯语
                { "俄语", "ru" },         // 俄语
                { "葡萄牙语", "pt" },     // 葡萄牙语
                { "德语", "de" },         // 德语
                { "意大利语", "it" },     // 意大利语
                { "希腊语", "el" },       // 希腊语
                { "荷兰语", "nl" },       // 荷兰语
                { "波兰语", "pl" },       // 波兰语
                // 小语种扩展
                { "保加利亚语", "bul" },  // 保加利亚语
                { "爱沙尼亚语", "est" },  // 爱沙尼亚语
                { "丹麦语", "dan" },      // 丹麦语
                { "芬兰语", "fin" },      // 芬兰语
                { "捷克语", "cs" },       // 捷克语
                { "罗马尼亚语", "rom" }, // 罗马尼亚语
                { "斯洛文尼亚语", "slo" },// 斯洛文尼亚语
                { "瑞典语", "swe" },      // 瑞典语
                { "匈牙利语", "hu" },     // 匈牙利语    
                // 中文变体
                { "繁体中文", "cht" },    // 繁体中文    
                // 东南亚语言
                { "越南语", "vie" }       // 越南语
            };
        private static readonly char[] separator = ['_'];

        public Tran(CollectionOfSmallTools parentForm)
        {
            InitializeComponent();
            this.parentForm = parentForm;// 将传递的父窗体实例赋值给字段，以便在类中使用
        }

        private void Tools_Tran_Load(object sender, EventArgs e)
        {
            // 初始化翻译引擎下拉框
            InitializeTranEngineComboBox();

            if (Properties.Settings.Default.tranEngine=="")
            {
                Properties.Settings.Default.tranEngine="字典-中英";
            }

            // 初始化 CurLang 和 TarLang
            var allLanguages = langCodeMap.Keys.ToList();
            CurLang.DataSource = allLanguages;
            CurLang.SelectedItem = "英语";
            var targetLanguages = allLanguages.Where(lang => lang != "自动检测").ToList();
            TagLang.DataSource = targetLanguages;
            TagLang.SelectedItem = "中文";
        }

        /// <summary>
        /// 初始化翻译引擎下拉框
        /// </summary>
        private void InitializeTranEngineComboBox()
        {
            // 添加引擎选项
            TranEngine.Items.Clear();
            TranEngine.Items.AddRange(
                [
                    "字典-中英",
                    "百度",
                    "阿里",
                    "腾讯",
                    "有道",
                    "讯飞"
                ]);

            // 设置默认值
            if (!string.IsNullOrEmpty(Settings.Default.tranEngine))
            {
                TranEngine.SelectedItem = Settings.Default.tranEngine;
            }
            else
            {
                TranEngine.SelectedIndex = 0; // 默认选择第一个
            }
        }

        private CancellationTokenSource _cts = new(); // 用于取消延迟任务
        /// <summary>
        /// 翻译内容变更时，翻译--设置了1S的延迟
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void CurText_TextChanged(object sender, EventArgs e)
        {
            string mergedText = CurText.Text.Trim();
            string curlang = CurLang.Text.Trim();
            string taglang = TagLang.Text.Trim();
            // 自动转换语言名称到代码
            if (langCodeMap.TryGetValue(curlang, out var mappedFromLang)) { curlang = mappedFromLang; } else { curlang="zh"; }
            if (langCodeMap.TryGetValue(taglang, out var mappedToLang)) { taglang = mappedToLang; } else { taglang="en"; }
            // 1️⃣ 立即取消之前的延迟任务（如果存在）
            _cts.Cancel();
            _cts.Dispose();
            _cts = new CancellationTokenSource();
            try
            {
                // 2️⃣ 等待1秒（用户停止输入后触发）
                await Task.Delay(1000, _cts.Token);
                // 3️⃣ 检查输入是否为空
                if (string.IsNullOrEmpty(mergedText))
                {
                    TranText.Text = ""; // 清空翻译结果
                    return;
                }
                // 4️⃣ 调用翻译接口
                string translatedText = await TranslateText(mergedText, curlang, taglang);
                TranText.Text = translatedText;
            }
            catch (TaskCanceledException)
            {
                // 任务被取消（用户继续输入），无需处理
            }
        }

        /// <summary>
        /// 调用API进行翻译
        /// </summary>
        /// <param name="mergedText">要翻译的文本</param>
        /// <param name="sourceLang">源语言代码</param>
        /// <param name="targetLang">目标语言代码</param>
        /// <returns>翻译结果</returns>
        public async Task<string> TranslateText(string mergedText, string sourceLang, string targetLang)
        {
            // ===== 优先尝试本地词典查询 =====
            if (Settings.Default.tranEngine == "字典-中英")
            {
                var localTranslator = new LocalDictionaryTranslator();
                string? localResult = localTranslator.TryTranslateLocally(mergedText, sourceLang, targetLang);
                if (localResult != null) return $"📚 本地词典释义：\n{localResult}";
                else return "[本地词典未收录该词]"; // 暂时不调用API
            }
            // ===== API查询 =====
            else if (Settings.Default.tranEngine == "百度")
            {
                var bdtranslator = new BaiduTranslator(api_Id, api_Key);
                string? result = await bdtranslator.BaiDuTranslate(mergedText, sourceLang, targetLang);
                return result ?? "";
            }
            else if (Settings.Default.tranEngine == "阿里")
            {
                // 阿里云需要三个参数：AccessKeyId, AccessKeySecret, RegionId                
                // - api_Id 存储 AccessKeyId
                // - api_Key 存储 AccessKeySecret
                // - app_Id 存储 RegionId（如 cn-hangzhou）
                var aliyunTranslator = new AlibabaTranslator(api_Id, api_Key, app_Id);
                string? result = await aliyunTranslator.AliyunTranslate(mergedText, sourceLang, targetLang);
                return result ?? "";
            }
            else if (Settings.Default.tranEngine == "腾讯")
            {
                var txtranslator = new TencentTranslator(api_Id, api_Key);
                string? result = await txtranslator.TXTranslate(mergedText, sourceLang, targetLang);
                return result ?? "";
            }
            else if (Settings.Default.tranEngine == "有道")
            {
                var ydtranslator = new YouDaoTranslator(app_Id, api_Key);
                string? result = ydtranslator.YDTranslate(mergedText, sourceLang, targetLang);
                return result ?? "";
            }
            else
            {
                return "暂不支持该翻译引擎";
            }
        }

        /// <summary>
        /// 翻译语言互换
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void LangChg_Click(object sender, EventArgs e)
        {
            string curlang = CurLang.Text;
            string taglang = TagLang.Text;
            CurLang.Text=taglang;
            TagLang.Text=curlang;
        }
        /// <summary>
        /// 选择翻译引擎
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void TranEngine_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (TranEngine.SelectedItem == null) return;

            // 保存设置
            string selectedEngine = TranEngine.SelectedItem.ToString() ?? "百度";
            Settings.Default.tranEngine = selectedEngine;

            // 从Settings加载配置
            var config = selectedEngine switch
            {
                "百度" => MapConfig("bd"),
                "阿里" => MapConfig("ali"),
                "腾讯" => MapConfig("tx"),
                "讯飞" => MapConfig("xf"),
                "有道" => MapConfig("yd"),
                _ => ["", "", ""]
            };

            // 统一更新控件和字段变量
            API_AppID.Text = config[0];
            API_SecretID.Text = config[1];
            API_SecretKey.Text = config[2];

            // 统一字段赋值
            app_Id = config[0];
            api_Id = config[1];
            api_Key = config[2];
        }

        // 通用配置映射方法
        private static string[] MapConfig(string prefix) =>
        [
            Settings.Default[$"{prefix}_AppID"]?.ToString() ?? "",
            Settings.Default[$"{prefix}_APIID"]?.ToString() ?? "",
            Settings.Default[$"{prefix}_APIKey"]?.ToString() ?? ""
        ];

        /// <summary>
        /// 保存翻译引擎API
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>        
        private void SaveAPI_Click(object sender, EventArgs e)
        {
            var engineMap = new Dictionary<string, string>
            {
                ["百度"] = "bd",
                ["阿里"] = "ali",
                ["腾讯"] = "tx",
                ["有道"] = "yd",
                ["讯飞"] = "xf"
            };

            if (!engineMap.TryGetValue(TranEngine.Text, out var prefix)) return;

            // 统一保存到Settings
            Settings.Default[$"{prefix}_AppID"] = API_AppID.Text;
            Settings.Default[$"{prefix}_APIID"] = API_SecretID.Text;
            Settings.Default[$"{prefix}_APIKey"] = API_SecretKey.Text;

            Settings.Default.Save();

            // 统一更新字段变量
            app_Id = API_AppID.Text;
            api_Id = API_SecretID.Text;
            api_Key = API_SecretKey.Text;

            MessageBox.Show("配置保存成功");
        }

        private void TranEngine_Click(object sender, EventArgs e)
        {
            // 可以留空或添加其他逻辑
        }

        private async void toolStripLabel1_Click(object sender, EventArgs e)
        {
            if (Settings.Default.tranEngine=="百度")
            {
                // 统一使用：api_Id = 百度API Key (AK)，api_Key = 百度Secret Key (SK)
                string ak = api_Id;  // 百度API Key (AK)
                string sk = api_Key; // 百度Secret Key (SK)

                // 如果内存变量为空，尝试从界面读取
                if (string.IsNullOrEmpty(ak) || string.IsNullOrEmpty(sk))
                {
                    ak = API_SecretID.Text;
                    sk = API_SecretKey.Text;
                }

                if (string.IsNullOrEmpty(ak) || string.IsNullOrEmpty(sk))
                {
                    MessageBox.Show("请先填写百度API配置", "错误");
                    return;
                }

                string url = $"https://aip.baidubce.com/oauth/2.0/token?grant_type=client_credentials&client_id={ak}&client_secret={sk}";

                using HttpClient client = new();
                try
                {
                    var response = await client.GetAsync(url);
                    var result = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show($"✅ 成功获取Token!\n状态码: {(int)response.StatusCode}", "测试通过");
                    }
                    else
                    {
                        MessageBox.Show($"❌ 失败: {(int)response.StatusCode}\n{result}", "测试失败");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"❌ 异常: {ex.Message}", "测试错误");
                }
            }
            else if (Settings.Default.tranEngine=="阿里")
            {
                // 获取配置
                string accessKeyId = API_SecretID.Text;       // AccessKey ID
                string accessKeySecret = API_SecretKey.Text;  // AccessKey Secret
                string regionId = API_AppID.Text;            // Region ID（如 cn-hangzhou）

                if (string.IsNullOrEmpty(accessKeyId) || string.IsNullOrEmpty(accessKeySecret))
                {
                    MessageBox.Show("请先填写阿里云AccessKey配置", "错误");
                    return;
                }

                if (string.IsNullOrEmpty(regionId))
                {
                    regionId = "cn-hangzhou"; // 默认地域
                }

                var aliyunTranslator = new AlibabaTranslator(accessKeyId, accessKeySecret, regionId);
                var result = await aliyunTranslator.TestConnection();
                MessageBox.Show(result, "阿里云API测试");
            }
        }
    }
}