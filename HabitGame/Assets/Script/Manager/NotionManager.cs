using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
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

        var query = GetMonthlyPlanRequestJson(DateTime.Today);
        RequestNotionPageID(query).Forget();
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
            LogMissingNotionToken();
            return;
        }

        LogNotionTokenFound();
    }

    #endregion

    #region 4. EventHandlers

    //

    #endregion

    #region 5. Methods

    // WARNING
    // 반드시 한 개의 페이지가 나와야한다.
    // 하지만 알맞은 query의 페이지를 찾아도. 하위 페이지까지 가져온다.
    // 그러므로 내부에서 추가적인 검증 호출을 통해 한 개만 페이지를 가져오도록 해야 한다.
    private async UniTask<string> RequestNotionPageID(string query)
    {
        var responseJson = await RequestNotionSearchJson(query);
        if (responseJson == null)
        {
            return null;
        }

        return ParseNotionPageID(responseJson, query);
    }

    private async UniTask<string> RequestNotionSearchJson(string query)
    {
        using (var request = UnityWebRequest.Post(NOTION_SEARCH_URL, query, "application/json"))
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
            return request.downloadHandler.text;
        }
    }

    private string ParseNotionPageID(string responseJson, string query)
    {
        var pageIds = new List<string>();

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

            if (pageIds.Count == 1)
            {
                var pageId = pageIds[0];
                
                LogTestPageID(pageIds.Count, pageId);
                
                return pageId;
            }

            if (pageIds.Count > 1)
            {
                var expectedTitle = JObject.Parse(query).Value<string>("query")?.Trim('"');
                var pageId = GetExactNotionPageID(results, expectedTitle);
                
                LogTestPageID(pageIds.Count, pageId);
                
                return pageId;
            }
        }

        return null;
    }

    // TODO
    // 한 번 검토.
    private string GetExactNotionPageID(JArray results, string expectedTitle)
    {
        if (string.IsNullOrEmpty(expectedTitle))
        {
            return null;
        }

        string matchedPageId = null;
        foreach (var page in results)
        {
            var pageId = page["id"]?.Value<string>();
            if (page["object"]?.Value<string>() != "page" || string.IsNullOrEmpty(pageId) || page["properties"] is not JObject properties)
            {
                continue;
            }

            var titleProperty = properties.Properties().FirstOrDefault(property => property.Value["type"]?.Value<string>() == "title");
            if (titleProperty?.Value["title"] is not JArray titleParts)
            {
                continue;
            }

            var title = string.Concat(titleParts.Select(part => part["plain_text"]?.Value<string>()));
            if (string.Equals(title, expectedTitle, StringComparison.Ordinal))
            {
                if (matchedPageId != null)
                {
                    return null;
                }

                matchedPageId = pageId;
            }
        }

        return matchedPageId;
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

    #region 7. Test Methods

    [System.Diagnostics.Conditional("GLOBAL_TEST_MODE")]
    private static void LogMissingNotionToken()
    {
        Debug.LogWarning("[Notion] Windows 사용자 환경 변수 NotionToken이 비어 있습니다.");
    }

    [System.Diagnostics.Conditional("GLOBAL_TEST_MODE")]
    private static void LogNotionTokenFound()
    {
        Debug.Log("[Notion] Windows 사용자 환경 변수 NotionToken을 확인했습니다.");
    }

    [System.Diagnostics.Conditional("GLOBAL_TEST_MODE")]
    private static void LogTestPageID(int candidateCount, string pageId)
    {
        Debug.Log($"[Notion Test] 후보 {candidateCount}개, 최종 페이지 ID: {pageId ?? "null (일치하는 페이지를 하나로 확정할 수 없음)"}");
    }

    [System.Diagnostics.Conditional("GLOBAL_TEST_MODE")]
    private static void LogTestPageIDs(List<string> PageList)
    {
        if (PageList == null)
        {
            Debug.LogWarning("[Notion Test] 페이지 ID 요청에 실패했습니다.");
            return;
        }

        Debug.Log(string.Join("\n", PageList));
    }

    #endregion
}
