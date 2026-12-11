// NOTE : 히스토리
// UIPresenterBase는 기존에는 popup관련 presenter만 관리했다.
// 하지만, presenter를 갖는 view가 점차 다양해진다.
// 그것들은 모두 presenter를 갖게 된다.
// 그 모든 것의 최상단이 바로 UIScreenPresenterBase이다.

// NOTE : 책임
// 1. Close()의 책임 -> view도 닫고 presenter도 닫고 

// TODO
// 추후에 Popup이 다른 Screen 들과 독특하게 다르다면 하위 타입을 만들어주자.
public abstract class UIScreenPresenterBase : PresenterBase
{
    #region 1. Fields

    private UIScreenBase _screenBase;

    #endregion

    #region 2. Properties

    // default

    #endregion

    #region 3. Constructor

    public override void Initialize(IView view)
    {
        base.Initialize(view);
    }

    protected override void InitializeView()
    {
        _screenBase = _view as UIScreenBase;
        ExceptionHelper.CheckNullException(_screenBase, nameof(_screenBase));
    }

    #endregion

    #region 4. EventHandlers

    //

    #endregion

    #region 5. Methods

    protected void Close()
    {
        _screenBase.CloseScreen();

        var popupKey = (_screenBase as UIPopupBase)?.EPopupKey;
        if (popupKey.HasValue)
        {
            UpdateLivedPopup(popupKey.Value);
        }

        TerminatePresenter();
    }
    
    private void UpdateLivedPopup(EPopupKey ePopupKey)
    {
        _uiManager.RemoveOpenedPopup(ePopupKey);
    }

    #endregion
}
