using System;
using System.Globalization;
using System.Text;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.Networking;

public sealed class NotionManager : ManagerBase<NotionManager>
{
    #region 1. Fields

    private string _notionToken;

    #endregion

    #region 1-1. Notion API
    
    private const string NOTION_CURRENT_USER_URL = "https://api.notion.com/v1/users/me";
    private const string NOTION_SEARCH_URL = "https://api.notion.com/v1/search";
    
    #endregion
    
    #region 2. Properties

    //

    #endregion

    #region 3. Constructor

    public override void Initialize()
    {
#if UNITY_EDITOR_WIN
        CheckNotionTokenEnvironmentVariable();
        
        if (string.IsNullOrWhiteSpace(_notionToken))
        {
            return;
        }

        var dateQuery = DateTime.Today.ToString("M'/'d", CultureInfo.InvariantCulture);
        RequestNotionPage(dateQuery).Forget();
#endif
    }

    // NOTE
    // Windows면 시스템 환경변수에 등록해야 합니다.
    // 발급 받은 노션 토큰을 환경 변수로 저장하기 때문에 이 과정이 Auth가 된다.
    private void CheckNotionTokenEnvironmentVariable()
    {
        _notionToken = Environment.GetEnvironmentVariable("NotionToken", EnvironmentVariableTarget.User);

        if (string.IsNullOrWhiteSpace(_notionToken))
        {
            Debug.LogWarning("[Notion] Windows 사용자 환경 변수 NotionToken이 비어 있습니다.");
            return;
        }

        Debug.Log("[Notion] Windows 사용자 환경 변수 NotionToken을 확인했습니다.");
    }

    #endregion

    #region 4. EventHandlers

    //

    #endregion

    #region 5. Methods

    private async UniTask<string> RequestNotionPage(string requestQuery)
    {
        var requestJson = JsonConvert.SerializeObject(new
        {
            query = requestQuery,
            filter = new { property = "object", value = "page" }
        });

        using (var request = UnityWebRequest.Post(NOTION_SEARCH_URL, requestJson, "application/json"))
        {
            request.timeout = 30;

            // var byteData = Encoding.UTF8.GetBytes(requestJson);
            // request.uploadHandler = new UploadHandlerRaw(byteData);
            // request.downloadHandler = new DownloadHandlerBuffer();
            //
            // Debug.Log($"Original JSON: {requestJson}");
            // Debug.Log($"Upload Bytes: {byteData.Length}");
            // Debug.Log($"Upload JSON: {Encoding.UTF8.GetString(request.uploadHandler.data)}");
            
            request.SetRequestHeader("Authorization", $"Bearer {_notionToken}");
            request.SetRequestHeader("Notion-Version", "2026-03-11");
            request.SetRequestHeader("Content-Type", "application/json");

            var operation = request.SendWebRequest();

            await UniTask.WaitUntil(() => operation.isDone, cancellationToken: Application.exitCancellationToken);

            var responseJson = request.downloadHandler.text;
            if (request.result == UnityWebRequest.Result.Success && JObject.Parse(responseJson)["results"] is JArray results)
            {
                var searchLog = new StringBuilder();
                searchLog.AppendLine($"[Notion] 이번 검색 응답 {results.Count}개");
                foreach (var page in results)
                {
                    searchLog.AppendLine($"페이지 ID {page["id"]?.Value<string>()}");
                }

                Debug.Log(searchLog.ToString());
            }

            return responseJson;
        }
    }

    #endregion
}
