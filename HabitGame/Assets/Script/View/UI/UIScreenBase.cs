using UnityEngine;

public abstract class UIScreenBase : MonoBehaviour, IView
{
    #region 1. Fields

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
        Destroy(gameObject);
    }

    #endregion
}
