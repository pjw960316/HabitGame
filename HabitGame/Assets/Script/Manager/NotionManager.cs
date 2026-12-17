using System;
using System.Collections.Generic;
using System.Globalization;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.Networking;

// NOTE : 책임
// 1. 쿼리를 만든다. -> 쿼리에 맞는 노션 페이지에 접근한다.
// 2. 접근한 노션 페이지에서 필요한 정보를 읽는다 (string)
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
        CheckNotionAuth();
        
        if (string.IsNullOrWhiteSpace(_notionToken))
        {
            return;
        }

        var requestJson = GetMonthlyPlanRequestJson(DateTime.Today);
        RequestNotionPageID(requestJson).Forget();
#endif
    }

    // NOTE
    // Windows면 시스템 환경변수에 등록해야 합니다.
    // 발급 받은 노션 토큰을 환경 변수로 저장하기 때문에 이 과정이 Auth가 된다.
    private void CheckNotionAuth()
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

    private async UniTask<List<string>> RequestNotionPageID(string requestJson)
    {
        var pageIds = new List<string>();

        using (var request = UnityWebRequest.Post(
                   NOTION_SEARCH_URL, requestJson, "application/json"))
        {
            request.timeout = 30;
            
            request.SetRequestHeader("Authorization", $"Bearer {_notionToken}");
            request.SetRequestHeader("Notion-Version", "2026-03-11");
            request.SetRequestHeader("Content-Type", "application/json");

            var operation = request.SendWebRequest();

            await UniTask.WaitUntil(() => operation.isDone, 
                cancellationToken: Application.exitCancellationToken);

            if (request.result != UnityWebRequest.Result.Success)
            {
                return null;
            }

            // NOTE
            // request.downloadHandler.text`는 노션이 보내준 답변 본문
            var responseJson = request.downloadHandler.text;
            
            if (JObject.Parse(responseJson)["results"] is JArray results)
            {
                foreach (var page in results)
                {
                    var pageId = page["id"]?.Value<string>();
                    if (page["object"]?.Value<string>() == "page" && !string.IsNullOrEmpty(pageId))
                    {
                        pageIds.Add(pageId);
                    }
                }
            }

            return pageIds;
        }
    }
    #endregion

    #region 6. Query Methods

    private string GetMonthlyPlanRequestJson(DateTime date)
    {
        var title = date.ToString("yyyy'년' M'월'", CultureInfo.InvariantCulture);
        var request = new JObject
        {
            ["query"] = $"\"{title}\""
        };
        return request.ToString(Formatting.None);
    }

    private string GetDailyPlanRequestJson(DateTime date)
    {
        var query = date.ToString("M'/'d (ddd)", CultureInfo.GetCultureInfo("ko-KR"));
        return CreatePageSearchRequestJson(query);
    }

    private string CreatePageSearchRequestJson(string query)
    {
        return JsonConvert.SerializeObject(new
        {
            query = $"\"{query}\""
        });
    }

    #endregion
}
