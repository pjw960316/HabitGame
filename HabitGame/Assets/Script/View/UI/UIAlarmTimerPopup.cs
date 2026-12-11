using System;
using UniRx;
using UnityEngine;

public class UIAlarmTimerPopup : UIPopupBase
{
    #region 1. Fields

    [SerializeField] private UIImageWidget _titleWidget;
    [SerializeField] private UIImageWidget _alarmTimerWidget;
    [SerializeField] private UIButtonBase _quitAlarmButton;

    private readonly Subject<Unit> _onQuitAlarm = new();

    #endregion

    #region 2. Properties

    public IObservable<Unit> OnQuitAlarm => _onQuitAlarm;

    #endregion

    #region 3. Constructor

    protected sealed override void Initialize()
    {
        base.Initialize();
    }

    protected override void CreatePresenterByManager()
    {
        _presenterManager.CreatePresenter<AlarmTimerPresenter>(this);
    }

    protected override void InitializeEPopupKey()
    {
        _ePopupKey = EPopupKey.AlarmTimerPopup;
    }

    protected sealed override void BindEvent()
    {
        _quitAlarmButton.OnClick.AddListener(OnClickQuitAlarmButton);
    }

    protected override void PrepareCloseScreen()
    {
        //
    }

    #endregion

    #region 4. EventHandlers

    private void OnClickQuitAlarmButton()
    {
        _onQuitAlarm.OnNext(default);

        _uiToastManager.ShowToast(EToastStringKey.EAlarmQuit, DateTime.Now.ToString("MM월 dd일"),
            MyCharacterManager.Instance.GetTodaySiestaMoney().ToString("N0"));
    }

    #endregion

    #region 5. Methods

    // 


    public void SetAlarmHeaderText(string text)
    {
        _titleWidget.SetText(text);
    }

    public void UpdateAlarmTimerText(string text)
    {
        var timeText = StringManager.Instance.GetUIString(EStringKey.EAlarmTimerPopupTime, text);
        _alarmTimerWidget.SetText(timeText);
    }

    #endregion
}
