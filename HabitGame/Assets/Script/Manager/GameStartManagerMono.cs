using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Cysharp.Threading.Tasks;
using UnityEngine;


// NOTE
// 너의 책임은 Bootstrap이다.
// 이 녀석이 GameManager 역할을 하면 안 된다. 
public class GameStartManagerMono : MonoBehaviour
{
    #region 1. Fields

    private const string MAIN_ASSEMBLY = "Assembly-CSharp";
    private const string MAIN_SCENE_NAME = "MainScene";

#if UNITY_EDITOR
    private const int LOAD_SCENE_BACKGROUND_CHANGE_COUNT = 1;
#else
    private const int LOAD_SCENE_BACKGROUND_CHANGE_COUNT = 7;
#endif

    [SerializeField] private LoadBackgroundImageMono _loadBackgroundImageMono;
    [SerializeField] private Canvas _canvas;
    [SerializeField] private List<ScriptableObject> _scriptableObjectModels;
    [SerializeField] private GameManagerMono _gameManager;
    
    private Assembly _cSharpAssembly;

    private List<Type> _managerTypeList = new();
    private List<IManager> _managerList = new();

    #endregion

    #region 2. Properties

    //

    #endregion

    #region 3. Constructor

    private void Awake()
    {
        Initialize();

        PreLoadAudioDataAsync().Forget();

        DoNotDestroyUntilLoadBackgroundComplete();
        
        ShowGameLoadSceneBackgroundAsync().Forget();
    }

    private void Initialize()
    {
        InitializeManagerTypesByReflection();

        CreateManagers();
        
        // NOTE
        // 이 시점 이후에는 싱글턴이 null이 되지 않음이 보장된다.

        InitializeManagers();

        InjectManagers();
    }

    #endregion

    #region 3-1. InitializeManagers

    private void InitializeManagerTypesByReflection()
    {
        _cSharpAssembly = AppDomain.CurrentDomain.GetAssemblies()
            .FirstOrDefault(asm => asm.GetName().Name == MAIN_ASSEMBLY);
        if (_cSharpAssembly == null)
        {
            throw new NullReferenceException("_cSharpAssembly is null");
        }

        // NOTE
        // ManagerBase<T>를 제외해야 한다. -> !type.IsAbstract
        _managerTypeList = _cSharpAssembly.GetTypes()
            .Where(type => typeof(IManager).IsAssignableFrom(type) && type.IsClass && !type.IsAbstract)
            .ToList();

        if (_managerTypeList == null)
        {
            throw new NullReferenceException("_managerTypeList is null");
        }

        if (_managerTypeList.Count == 0)
        {
            throw new ArgumentOutOfRangeException();
        }
    }

    private void CreateManagers()
    {
        _managerList = new List<IManager>();

        foreach (var type in _managerTypeList)
        {
            var objectTypeInstance = Activator.CreateInstance(type);

            if (objectTypeInstance is IManager manager)
            {
                manager.ConnectInstanceByActivator(manager);
                _managerList.Add(manager);
            }
        }
    }

    private void InitializeManagers()
    {
        foreach (var manager in _managerList)
        {
            manager.PreInitialize();
        }

        InitializeModels();

        InjectModelsInManagers();

        foreach (var manager in _managerList)
        {
            manager.Initialize();
        }

        foreach (var manager in _managerList)
        {
            manager.BindEvent();
        }
    }

    #endregion

    #region 3-2. InitializeModels (ScriptableObject & XML)

    private void InitializeModels()
    {
        InitializeScriptableObjects();
        
        InitializeXmlData();
    }

    private void InjectModelsInManagers()
    {
        foreach (var manager in _managerList)
        {
            manager.SetData();
        }
    }

    private void InitializeScriptableObjects()
    {
        var scriptableObjectList = new List<ScriptableObject>();
        
        foreach (var scriptableObject in _scriptableObjectModels)
        {
            scriptableObjectList.Add(scriptableObject);
        }

        var scriptableObjectManager = ScriptableObjectManager.Instance;
        ExceptionHelper.CheckNullException(scriptableObjectManager, "scriptableObjectManager");
        
        ScriptableObjectManager.Instance.RegisterAllScriptableObjects(scriptableObjectList);

        LogScriptableObjectsRegistered(scriptableObjectList.Count);
    }

    private void InitializeXmlData()
    {
        var xmlDataManager = XmlDataManager.Instance;
        ExceptionHelper.CheckNullException(xmlDataManager, "xmlDataManager");

        xmlDataManager.RegisterDeserializedXmlData();

        LogXmlRegistered(xmlDataManager.GetDeserializedXmlListCount());
    }

    #endregion

    #region 4. EventHandlers

    //

    #endregion

    #region 5. Methods

    private void DoNotDestroyUntilLoadBackgroundComplete()
    {
        DontDestroyOnLoad(this);
        
        // NOTE
        // ShowGameLoadSceneBackgroundAsync -> 비동기로 돌고 끝나면 메모리에서 내려간다.
    }
    private void ChangeScene()
    {
        //log
        LogSceneChange();
        
        SceneChangeManager.Instance.LoadScene(MAIN_SCENE_NAME);
    }

    private void InjectManagers()
    {
        _gameManager.SetManagers(_managerList);

        // WARNING
        // 이런 특수 setting은 이렇게 하자 일단.
        ControllerConnectionManager.Instance.SetGameManager(_gameManager);
    }

    #endregion

    #region 6. Async Methods

    private async UniTaskVoid PreLoadAudioDataAsync()
    {
        var alarmData = ScriptableObjectManager.Instance.GetScriptableObject<AlarmData>();
        if (alarmData == null)
        {
            throw new NullReferenceException("alarmData is null");
        }

        alarmData.Initialize();
        
        var sleepingAudioClipPathDictionary = alarmData.SleepingAudioClipPathDictionary;

        foreach (var element in sleepingAudioClipPathDictionary)
        {
            var key = element.Key;
            var relativePath = element.Value;

            var loadData = await Resources.LoadAsync<AudioClip>(relativePath);
            var memoryLoadedAudioClip = loadData as AudioClip;

            alarmData.SetSleepingAudioClipDictionary(key, memoryLoadedAudioClip);

            //log
            LogAudioClipLoaded(relativePath, memoryLoadedAudioClip);
        }

        ChangeScene();
    }

    private async UniTaskVoid ShowGameLoadSceneBackgroundAsync()
    {
        var loadSceneBackgroundPlayTime =
            LOAD_SCENE_BACKGROUND_CHANGE_COUNT * _loadBackgroundImageMono.GetChangeBackgroundTime();

        await UniTask.Delay(TimeSpan.FromSeconds(loadSceneBackgroundPlayTime));

        Destroy(gameObject);
    }

    #endregion

    #region 7. Test Methods

    [System.Diagnostics.Conditional("GLOBAL_TEST_MODE")]
    private static void LogScriptableObjectsRegistered(int scriptableObjectCount)
    {
        Debug.Log($"{scriptableObjectCount}개의 ScriptableObject가 Model로 _modelList에 추가되었습니다.");
    }

    [System.Diagnostics.Conditional("GLOBAL_TEST_MODE")]
    private static void LogXmlRegistered(int count)
    {
        Debug.Log($"{count}개의 xml이 Model로 _modelList에 추가되었습니다.");
    }

    [System.Diagnostics.Conditional("GLOBAL_TEST_MODE")]
    private static void LogSceneChange()
    {
        Debug.Log("Scene Change");
    }

    [System.Diagnostics.Conditional("GLOBAL_TEST_MODE")]
    private static void LogAudioClipLoaded(string relativePath, AudioClip memoryLoadedAudioClip)
    {
        Debug.Log($"{relativePath}의 음원 파일 {memoryLoadedAudioClip?.name}이 비동기로 로드 되었습니다");
    }

    [System.Diagnostics.Conditional("GLOBAL_TEST_MODE")]
    private static void PrintManagers(List<IManager> managers)
    {
        foreach (var manager in managers)
        {
            Debug.Log(manager);
        }
    }

    #endregion
}
