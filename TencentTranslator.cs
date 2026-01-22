using TencentCloud.Common;
using TencentCloud.Tmt.V20180321;
using TencentCloud.Tmt.V20180321.Models;

namespace MyApps
{
    internal class TencentTranslator
    {
        private readonly TmtClient _client; 
        public TencentTranslator(string secretId, string secretKey)
        {
            Credential cred = new()
            {
                SecretId = secretId,
                SecretKey = secretKey
            };
            _client = new TmtClient(cred, "ap-beijing");
        }   
        // 添加 async 修饰符并返回 Task
        public async Task<string?> TranslateAsync(string text, string sourceLang, string targetLang)
        {
            try
            {
                TextTranslateRequest req = new()
                {
                    SourceText = text,
                    Source = sourceLang,
                    Target = targetLang,
                    ProjectId = 0
                };
                // 使用异步方法并添加 await
                TextTranslateResponse resp = await _client.TextTranslate(req);
                return resp.TargetText;
            }
            catch (Exception ex)
            {
                return $"翻译失败: {ex.Message}";
            }
        }
    }
}