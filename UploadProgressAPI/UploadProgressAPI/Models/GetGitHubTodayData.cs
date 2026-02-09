using System.Diagnostics;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Xml.Linq;

namespace UploadProgressAPI.Models
{
    public class GetGitHubTodayData:IGetTodayResult
    {
        async public Task GetTodayProcessResultAsync(string userName, string token)
        {
            // HTTP通信開始
            using var client = new HttpClient();

            // UserAgentヘッダー設定（アプリ名）
            client.DefaultRequestHeaders.UserAgent.ParseAdd("UploadProgressAPI");
            // Authorizationヘッダー設定（トークン認証）
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);

            // GitHub の Commit API
            var commitsUrl = $"https://api.github.com/repos/{userName}/UploadProgressAPI/commits";

            var eventsUrl = $"https://api.github.com/users/{userName}/events";

            // GET リクエスト送信
            var commitsJson = await client.GetStringAsync(commitsUrl);
            var eventsJson = await client.GetStringAsync(eventsUrl);

            // Jsonデータ解析
            using var commitsDoc = JsonDocument.Parse(commitsJson);
            using var eventsDoc = JsonDocument.Parse(eventsJson);

            // UTC基準で現在の時刻を取得
            var today = DateTime.UtcNow.Date;

            Console.WriteLine("プッシュ");
            foreach (var element in eventsDoc.RootElement.EnumerateArray())
            {
                // タイプ
                var type = element.GetProperty("type").GetString();

                // プッシュ以外はスキップ
                if (type != "PushEvent")
                {
                    continue;
                }

                //プッシュした日付を取得
                var createdAt = element.GetProperty("created_at").GetDateTime();

                //今日以外はスキップ
                //if (createdAt.Date != today)
                //{
                //    continue;
                //}
                Console.WriteLine($"プッシュ日時：{createdAt}");
                //リポジトリ名を取得
                var repoName = element.GetProperty("repo").GetProperty("name").GetString();

                Console.WriteLine($"プロジェクト名：{repoName}");
            }

            Console.WriteLine("コミット");

            foreach (var element in commitsDoc.RootElement.EnumerateArray())
            {

                var commitObj = element.GetProperty("commit");

                var dateStr = commitObj
                    .GetProperty("author")
                    .GetProperty("date")
                    .GetString();

                var commitDate = DateTime.Parse(dateStr).ToUniversalTime();

                //if (commitDate.Date != today)
                //{
                //    continue;
                //}

                var message = commitObj.GetProperty("message").GetString();
                
                Console.WriteLine($"{commitDate}:{message?.Trim()}");
            }

        }
    }
}
