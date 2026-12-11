using System;
using UniRx;
using UnityEngine;


public class UIHorizontalPanel : UIScreenBase
{
    #region 1. Fields

    [SerializeField] private UIImageWidget _siestaPointWidget;
    [SerializeField] private UIImageWidget _waterPointWidget;
    [SerializeField] private UIImageWidget _monthlyHarvestMoneyWidget;
    [SerializeField] private UIOpenPopupButtonBase _withdrawButton;

    private readonly Subject<Unit> _onDestroyPanel = new();

    #endregion

    #region 2. Properties

    public IObservable<Unit> OnDestroyPanel => _onDestroyPanel;

    #endregion

    #region 3. Constructor
    
    protected override void Initialize()
    {
        base.Initialize();
    }
    
    protected sealed override void CreatePresenterByManager()
    {
        _presenterManager.CreatePresenter<HorizontalPanelPresenter>(this);
    }

    protected sealed override void BindEvent()
    {
        //
    }

    #endregion

    #region 4. EventHandlers
    
    private void OnDestroy()
    {
        //
    }

    #endregion

    #region 5. Methods
    
    protected override void PrepareCloseScreen()
    {
        // TODO
        // 이 RX가 필요한가?
        
        // _onDestroyPanel.OnNext(Unit.Default);
        // _onDestroyPanel.OnCompleted();
        // _onDestroyPanel.Dispose();
    }

    public override void CloseScreen()
    {
        base.CloseScreen();
    }

    public void UpdateSiestaPoint(int point)
    {
        _siestaPointWidget.SetText(point.ToString("N0"));
    }

    public void UpdateWaterPoint(int point)
    {
        _waterPointWidget.SetText(point.ToString("N0"));
    }
    
    #endregion
}
