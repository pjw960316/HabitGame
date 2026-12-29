using System;
using System.Collections.Generic;
using UnityEngine;

// NOTE : 책임
// 1. 모든 매니저를 들고 있는다.
// 2. MonoBehaviour 보유  ->  유니티 이벤트 콜 처리를 받아서 다른 매니저에게 수행시킴

// WARNING 
// 기존의 ManagerBase를 상속 받지 않는다.
// ManagerBase 상속은  ->  비모노로 책임 부여?
public class GameManagerMono : MonoBehaviour
{
    #region 1. Fields

    private readonly Dictionary<Type, IManager> _managerDict = new();
    
    #endregion

    #region 2. Properties

    //
    
    #endregion
    

    #region 3. Constructor

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);

        Initialize();
    }

    private void Start()
    {
        TurnOnScreenAlways();
    }

    private void Initialize()
    {
        
    }

    #endregion

    #region 4. EventHandlers

    // TODO
    // 앱이 HOME으로 내려가면 모든 manager들에게 시킬 동작
    
    // WARNING
    // 현재는 임식 코드임.
    private void OnApplicationPause(bool pauseStatus)
    {
        LogApplicationPause(pauseStatus, this);
        MyCharacterManager.Instance.UpdateXmlData();
    }

    #endregion

    #region 5. Methods

    private void TurnOnScreenAlways()
    {
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
    }
    
    public void SetManagers(List<IManager> managerList)
    {
        foreach (var runTimeManager in managerList)
        {
            _managerDict[runTimeManager.GetType()] = runTimeManager;
        }
    }

    public TManager GetManagerByType<TManager>() 
        where TManager : class, IManager
    {
        if (_managerDict.TryGetValue(typeof(TManager), out var manager))
        {
            return manager as TManager;
        }
        throw new KeyNotFoundException($"Manager not found: {typeof(TManager)}");
    }
    
    #endregion

    #region 6. Test Methods

    [System.Diagnostics.Conditional("GLOBAL_TEST_MODE")]
    private static void LogApplicationPause(bool pauseStatus, UnityEngine.Object context)
    {
        Debug.Log($"[{nameof(GameManagerMono)}] OnApplicationPause({pauseStatus})", context);
    }

    #endregion
}
