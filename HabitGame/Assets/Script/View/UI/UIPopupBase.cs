using UniRx;

public abstract class UIPopupBase : UIScreenBase
{
    #region 1. Fields

    protected EPopupKey _ePopupKey;

    protected readonly CompositeDisposable _disposables = new();

    #endregion

    #region 2. Properties

    public EPopupKey EPopupKey => _ePopupKey;

    #endregion

    #region 3. Constructor

    protected override void Initialize()
    {
        base.Initialize();

        InitializeEPopupKey();
    }


    protected abstract void InitializeEPopupKey();

    #endregion

    #region 4. EventHandlers

    public override void CloseScreen()
    {
        _disposables?.Dispose();

        base.CloseScreen();
        
        _uiManager.RemoveOpenedPopup(EPopupKey);
    }

    #endregion

    #region 5. Methods

    //

    #endregion
}
