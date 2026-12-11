using UniRx;

public class HorizontalPanelPresenter : UIScreenPresenterBase
{
    #region 1. Fields

    private UIHorizontalPanel _uiHorizontalPanel;
    private HorizontalPanelData _horizontalPanelData;

    #endregion

    #region 2. Properties

    //

    #endregion

    #region 3. Constructor

    public sealed override void Initialize(IView view)
    {
        base.Initialize(view);
    }

    protected sealed override void InitializeView()
    {
        base.InitializeView();

        _uiHorizontalPanel = _view as UIHorizontalPanel;

        ExceptionHelper.CheckNullException(_uiHorizontalPanel, "_uiHorizontalPanel");
    }

    protected sealed override void InitializeModel()
    {
        _horizontalPanelData = new HorizontalPanelData();
        _model = _horizontalPanelData;
    }

    public sealed override void SetView()
    {
        _uiHorizontalPanel.UpdateSiestaPoint(_myCharacterManager.GetMonthlySiestaMoney());

        UpdateWaterPoint();
    }

    public sealed override void BindEvent()
    {
        _myCharacterManager.OnUpdateSiestaRecord
            .Subscribe(OnUpdateSiestaRecord)
            .AddTo(_disposable);


        // TODO 
        // Terminate는 내 시스템에서 다시 구성
        //_uiHorizontalPanel.OnDestroyPanel.Subscribe(_ => OnDestroyPanel()).AddTo(_disposable);
    }

    #endregion

    #region 4. EventHandlers

    private void OnUpdateSiestaRecord(int monthlySiestaMoney)
    {
        _uiHorizontalPanel.UpdateSiestaPoint(monthlySiestaMoney);
    }
    
    public override void OnPopupOpened(UIPopupBase popup)
    {
        var confirmPopup = popup as UIConfirmPopup;
        if (confirmPopup != null)
        {
            confirmPopup.OnConfirmed
                .Subscribe(OnWithdrawConfirmed).AddTo(_disposable);
        }
    }
    
    private void OnWithdrawConfirmed(Unit _)
    {
        _myCharacterManager.WithdrawAllPoints();
        
        // NOTE
        // 0으로 갱신!
        UpdateWaterPoint();
    }

    /* private void OnDestroyPanel()
     {
         _model?.Terminate();
         TerminatePresenter();
     }*/

    #endregion

    #region 5. Methods

    private void UpdateWaterPoint()
    {
        var pointsPerDay = _myCharacterManager.GetWaterPointsPerDay();
        var checkCount = _myCharacterManager.GetWaterCheckCount();
        
        var points = pointsPerDay * checkCount;

        _uiHorizontalPanel.UpdateWaterPoint(points);
    }

    #endregion
}
