using UnityEngine;

public abstract class UIScreenBase : MonoBehaviour, IView
{
    #region 1. Fields

    protected UIManager _uiManager;
    protected UIToastManager _uiToastManager;
    protected PresenterManager _presenterManager;

    #endregion

    #region 2. Properties
    //
    #endregion

    #region 3. Constructor

    private void Awake()
    {
        Initialize();
        
        CreatePresenterByManager();

        BindEvent();
    }
    
    protected virtual void Initialize()
    {
        _uiManager = UIManager.Instance;
        _presenterManager = PresenterManager.Instance;
        _uiToastManager = UIToastManager.Instance;
    }

    #endregion

    #region 4. EventHandlers

    //
    
    #endregion

    #region 5. Methods

    protected abstract void CreatePresenterByManager();
    
    protected abstract void BindEvent();

    public virtual void CloseScreen()
    {
        PrepareCloseScreen();
        
        Destroy(gameObject);
    }

    // NOTE
    // Destroy 예약이 걸리기 전 안전하게 
    // 정리합시다
    
    // NOTE : 뭘 넣으면 좋을까?
    // 바인딩 끊기?
    protected abstract void PrepareCloseScreen();

    #endregion
}
