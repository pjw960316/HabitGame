using System;
using UniRx;

public abstract class UIPopupBase : UIScreenBase
{
    #region 1. Fields

    protected EPopupKey _ePopupKey;

    protected readonly CompositeDisposable _disposables = new();
    private readonly Subject<Unit> _onCloseRequest = new();

    #endregion

    #region 2. Properties

    public IObservable<Unit> OnCloseRequest => _onCloseRequest;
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

    public void ClosePopup()
    {
        _disposables?.Dispose();

        Destroy(gameObject);
    }

    #endregion

    #region 5. Methods

    //

    #endregion
}