using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;

public class UIManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private PopupManager popupManager;
    [SerializeField] private JSFunctCalls jsFunctCalls;
    // FF: Task 6 - SlotView reference for grid layout switch
    [SerializeField] private SlotView slotView;
    // FF: Task 2 - NudgeController reference for free-game mode switch
    [SerializeField] private NudgeController nudgeController;

    [Header("Loading & Intro")]
    [SerializeField] private GameObject gameScreen;
    [SerializeField] private GameObject gameLogoObject;



    [Header("Bet Controls")]
    [SerializeField] private TMP_Text betAmountText;
    [SerializeField] private Button betPlusButton;
    [SerializeField] private Button betMinusButton;
    [Header("Bet Controls - Portrait")]
    [SerializeField] private TMP_Text betAmountTextPortrait;
    [SerializeField] private Button betPlusButtonPortrait;
    [SerializeField] private Button betMinusButtonPortrait;

    [Header("Balance & Win")]
    [SerializeField] private TMP_Text balanceText;
    [SerializeField] private TMP_Text winAmountText;
    [SerializeField] private GameObject winTextObject;
    [SerializeField] private GameObject goodLuckObject;
    [Header("Balance & Win - Portrait")]
    [SerializeField] private TMP_Text balanceTextPortrait;
    [SerializeField] private TMP_Text winAmountTextPortrait;
    [SerializeField] private GameObject winTextObjectPortrait;
    [SerializeField] private GameObject goodLuckObjectPortrait;

    [Header("Transitions")]
    [SerializeField] private CanvasGroup transitionBackFilm;
    

    [Header("Universal Win Popup")]
    [SerializeField] private GameObject universalWinPopup;
    [SerializeField] private RectTransform universalWinPopupRect;
    [SerializeField] private GameObject uwpCongratulationsTitle;
    [SerializeField] private GameObject uwpYouWonSubtitle;
    [SerializeField] private GameObject uwpBigWinTitle;
    [SerializeField] private TMP_Text uwpWinAmountText;
    [SerializeField] private TMP_Text uwpFreeSpinCountText;
    [SerializeField] private GameObject uwpFreeSpinObject;
    [SerializeField] private Button uwpTakeButton;
    [Header("Universal Win Popup - Portrait")]
    [SerializeField] private Button uwpTakeButtonPortrait;
    [SerializeField] private Button freeSpinStartButton;          // FF: START button (begins free games, shown with the FREE GAMES popup) - landscape
    [SerializeField] private Button freeSpinStartButtonPortrait;  // FF: START button - portrait
    [SerializeField] private float freeSpinPopupAutoCloseDelay = 3f; // FF: FreeSpinPopup fades out by itself after this
    private System.Action pendingFreeSpinStart; // FF: begins free games when START is pressed

    // FF: Dedicated popups per win type
    [Header("FF: Dedicated Win Popups")]
    [SerializeField] private GameObject freeGamesAwardPopup;
    [SerializeField] private TMP_Text freeGamesAwardCountText;
    [SerializeField] private GameObject bigWinPopup;
    [SerializeField] private TMP_Text bigWinAmountText;
    [SerializeField] private bool useSpriteDigits = true;

    // FF: Track currently open popup panel
    private GameObject currentPopupGO;
    private RectTransform currentPopupRect;

    // FF: Task 4 - Retrigger popup
    [Header("FF: Retrigger Popup")]
    [SerializeField] private GameObject retriggerPopup;

    // FF: Task 8 - Jackpot win popup
    [Header("FF: Jackpot Win Popup")]
    [SerializeField] private GameObject jackpotPanel;
    [SerializeField] private TMP_Text jackpotTierText;
    [SerializeField] private TMP_Text jackpotAmountText;
    [SerializeField] private Button jackpotTakeButton;

    // FF: Task 2 - Free Game Mode single switch
    [Header("Free Game Mode")]
    [SerializeField] private GameObject[] hideInFreeGames;
    [SerializeField] private GameObject[] showInFreeGames;

    [Header("Spin Button")]
    [SerializeField] private Button spinButton;
    [SerializeField] private Button stopButton;
    [Header("Spin Button - Portrait")]
    [SerializeField] private Button spinButtonPortrait;
    [SerializeField] private Button stopButtonPortrait;

    [Header("Auto Play Stop Control")]
    [SerializeField] private Button autoSpinStopButton;
    [SerializeField] private TMP_Text autoSpinRemainingText;
    [Header("Auto Play Stop Control - Portrait")]
    [SerializeField] private Button autoSpinStopButtonPortrait;
    [SerializeField] private TMP_Text autoSpinRemainingTextPortrait;

    [Header("Auto Play Panel")]
    [SerializeField] private GameObject autoPlayPanel;
    [SerializeField] private RectTransform autoPlayPanelRect;
    [SerializeField] private Button autoPlayCloseButton;
    [Header("Auto Play Selection Buttons")]
    [SerializeField] private Button autoPlay10Button;
    [SerializeField] private Button autoPlay50Button;
    [SerializeField] private Button autoPlay100Button;
    [SerializeField] private Button autoPlay200Button;
    [SerializeField] private Button autoPlay500Button;
    [SerializeField] private Button autoPlayInfiniteButton;

    [Header("Auto Play Panel - Portrait")]
    [SerializeField] private GameObject autoPlayPanelPortrait;
    [SerializeField] private RectTransform autoPlayPanelRectPortrait;
    [SerializeField] private Button autoPlayCloseButtonPortrait;
    [SerializeField] private Button autoPlay10ButtonPortrait;
    [SerializeField] private Button autoPlay50ButtonPortrait;
    [SerializeField] private Button autoPlay100ButtonPortrait;
    [SerializeField] private Button autoPlay200ButtonPortrait;
    [SerializeField] private Button autoPlay500ButtonPortrait;
    [SerializeField] private Button autoPlayInfiniteButtonPortrait;

    [Header("Settings Panel")]
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private RectTransform settingsPanelRect;
    [SerializeField] private Button settingsOpenButton;
    [SerializeField] private Button settingsCloseButton;
    [SerializeField] private Button settingsBgCloseButton;
    [SerializeField] private Button gameQuitButton;
    [Header("Settings Panel - Portrait")]
    [SerializeField] private GameObject settingsPanelPortrait;
    [SerializeField] private RectTransform settingsPanelRectPortrait;
    [SerializeField] private Button settingsOpenButtonPortrait;
    [SerializeField] private Button settingsCloseButtonPortrait;
    [SerializeField] private Button settingsBgCloseButtonPortrait;
    [SerializeField] private Button gameQuitButtonPortrait;

    [Header("Speed Buttons (Three-Layer Toggle)")]
    [SerializeField] private Button normalSpeedButton;
    [SerializeField] private Button turboSpeedButton;
    [SerializeField] private Button quickSpeedButton;
    [Header("Speed Buttons - Portrait")]
    [SerializeField] private Button normalSpeedButtonPortrait;
    [SerializeField] private Button turboSpeedButtonPortrait;
    [SerializeField] private Button quickSpeedButtonPortrait;

    [Header("Sound Panel")]
    [SerializeField] private GameObject soundPanel;
    [SerializeField] private RectTransform soundPanelRect;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Button soundPanelCloseButton;
    [SerializeField] private Button soundPanelOpenButton;
    [SerializeField] private Button soundPanelOpenButtonPortrait;

    [Header("Game Rules Panel")]
    [SerializeField] private GameObject gameRulesPanel;
    [SerializeField] private RectTransform gameRulesPanelRect;
    [SerializeField] private RectTransform contentRectGameRulesPanel;
    [SerializeField] private Button gameRulesOpenButton;
    [SerializeField] private Button gameRulesBackButton;
    [Header("Game Rules Panel - Portrait")]
    [SerializeField] private Button gameRulesOpenButtonPortrait;

    [Header("Guide Panel")]
    [SerializeField] private GameObject guidePanel;
    [SerializeField] private RectTransform guidePanelRect;
    [SerializeField] private RectTransform contentRectGuidePanel;
    [SerializeField] private Button guideOpenButton;
    [SerializeField] private Button guideBackButton;
    [Header("Guide Panel - Portrait")]
    [SerializeField] private Button guideOpenButtonPortrait;

    [Header("Game Rules Dynamic Texts")]
    [SerializeField] private TMP_Text totalLineCountText;
    [SerializeField] private TMP_Text totalLineCountTextPortrait; // FF: portrait bottom bar (LIneCountTxt (1))
    [SerializeField] private TMP_Text ruleSymbol0Text;
    [SerializeField] private TMP_Text ruleSymbol1Text;
    [SerializeField] private TMP_Text ruleSymbol2Text;
    [SerializeField] private TMP_Text ruleSymbol3Text;
    [SerializeField] private TMP_Text ruleSymbol4Text;
    [SerializeField] private TMP_Text ruleSymbol5Text;
    [SerializeField] private TMP_Text ruleSymbol6Text;
    [SerializeField] private TMP_Text ruleSymbol7Text;
    [SerializeField] private TMP_Text ruleSymbol8Text;
    [SerializeField] private TMP_Text ruleSymbol9Text;
    [SerializeField] private TMP_Text ruleSymbol10Text;

    //[SerializeField] private TMP_Text ruleSymbol11Text;


    [Header("Free Spin Count Display - Game Screen")]
    [SerializeField] private GameObject freeSpinCountContainer;
    [SerializeField] private TMP_Text remainingFreeSpinsText;

    [Header("Ping Display")]
    [SerializeField] private TMP_Text pingText;
    [SerializeField] private TMP_Text pingTextPortrait;

    [Header("Platform Jackpot")]
    [SerializeField] private TMP_Text grandJackpotText;
    [SerializeField] private TMP_Text majorJackpotText;
    [SerializeField] private TMP_Text minorJackpotText;
    [SerializeField] private TMP_Text miniJackpotText;

    [Header("Platform Jackpot - Portrait")]
    [SerializeField] private TMP_Text grandJackpotTextPortrait;
    [SerializeField] private TMP_Text majorJackpotTextPortrait;
    [SerializeField] private TMP_Text minorJackpotTextPortrait;
    [SerializeField] private TMP_Text miniJackpotTextPortrait;

    [Header("Expand-Shrink Controls")]
    [SerializeField] private Button expandButton;
    [SerializeField] private Button shrinkButton;
    [Header("Expand-Shrink Controls - Portrait")]
    [SerializeField] private Button expandButtonPortrait;
    [SerializeField] private Button shrinkButtonPortrait;

    private bool isExpanded = false;
    private bool isSettingsPanelOpen = false;

    private Tween balanceTween;
    private Tween winTween;
    [SerializeField] private float bottomWinCountUpDuration = 0.8f;     // FF: bottom WinDisplay count-up time
    private double pendingBottomWin = -1; // FF: win held while a win popup is open (-1 = none)
    private double winTweenTarget = -1;
    private double autoPlayWinTotal = 0;      // FF: sum of all wins in the current autospin session
    private bool autoPlayEndPending = false;  // FF: autospin stopped mid-spin - show the total when that spin completes
    private WinPopupType currentUniversalWinPopupType; // FF: Track current open universal win popup type
    private int totalFreeSpinsAwarded = 0;

    // FF: Task 5 - Balance display hold during Free Games
    private bool isFreeSpinsBalanceFrozen = false;
    private double frozenFreeSpinsBalance = 0;

    private int initialFreeSpins = 0;

    // Optimistic balance: the locally-deducted balance shown while the spin is in flight

    [Header("Rapid Stop Cooldown")]
    [Tooltip("Seconds the player must wait before pressing Stop again after an immediate stop.")]
    [SerializeField] private float rapidStopCooldown = 1f;
    private float lastRapidStopTime = -99f;

    private bool isPageAnimating;
    [Header("UI State")]
    private double currentWinDisplayValue = 0;
    private bool isSpecialWinActive = false;
    public bool IsSpecialWinActive => isSpecialWinActive;
    public System.Action OnSpecialWinComplete;

    // Universal Win Popup state
    private System.Action universalWinPopupCallback;
    private Coroutine uwpAutoCloseCoroutine;
    private Tween uwpWinTween;
    [SerializeField] private float uwpAutoCloseDelay = 5f;

    private void Awake()
    {
        if (jsFunctCalls != null)
        {
            jsFunctCalls.RegisterVisibilityListener(gameObject.name);
        }
    }



    public void OnFocusChanged(string value)
    {
        bool focused = value == "1";
        Debug.Log("UNITY FOCUS CHANGED: " + value + " (focused: " + focused + ")");
        AudioManager.Instance?.SetMuteAll(!focused);
        if (gameManager != null && gameManager.socketManager != null)
        {
            gameManager.socketManager.HandleFocusChange(focused);
        }
    }

    private void Start()
    {
        SetupButtons();
        SetupAutoPlayPanel();
        SetupSettingsPanel();
        SetupGameRulesPanel();
        SetupGuidePanel();

        InitializeExpandShrink();

        if (gameScreen) gameScreen.SetActive(true);
        InitializeUI();
        // FF: Task 2 - Ensure game always initializes in base game look
        SetFreeGameMode(false);
        StartCoroutine(WaitForInitialization());
        RegisterFullscreenListener();
    }

    private void InitializeUI()
    {
        if (soundPanel) soundPanel.SetActive(false);
        SetGameObjectActive(autoPlayPanel, autoPlayPanelPortrait, false);
        if (autoPlayPanelRect) autoPlayPanelRect.anchoredPosition = new Vector2(autoPlayPanelRect.anchoredPosition.x, -600f);
        if (autoPlayPanelRectPortrait) autoPlayPanelRectPortrait.anchoredPosition = new Vector2(autoPlayPanelRectPortrait.anchoredPosition.x, -600f);
        SetButtonActive(autoSpinStopButton, autoSpinStopButtonPortrait, false);

        SetSpinStopButtonStates(isSpinningState: false, isInteractable: true);
        UpdateSpeedButtonsVisibility(gameManager.currentSpinSpeed);

        isSettingsPanelOpen = false;
        SetGameObjectActive(settingsPanel, settingsPanelPortrait, false);
        if (gameRulesPanel) gameRulesPanel.SetActive(false);
        if (guidePanel) guidePanel.SetActive(false);
        if (uwpWinTween != null) { uwpWinTween.Kill(); uwpWinTween = null; }
        if (universalWinPopup) universalWinPopup.SetActive(false);
        // FF: Hide all three panels at init
        if (freeGamesAwardPopup) freeGamesAwardPopup.SetActive(false);
        if (bigWinPopup) bigWinPopup.SetActive(false);
        SetPopupDim(false, true);
        SetButtonActive(uwpTakeButton, uwpTakeButtonPortrait, false); // FF: TAKE only while a win popup is open; SPIN shows at start
        SetButtonActive(freeSpinStartButton, freeSpinStartButtonPortrait, false); // FF: START only for free games
        currentPopupGO = null;
        currentPopupRect = null;

        if (freeSpinCountContainer) freeSpinCountContainer.SetActive(false);
        if (transitionBackFilm) transitionBackFilm.gameObject.SetActive(false);
        UpdatePingDisplay("-- ms");
        UpdateJackpotDisplay(new JackpotValues()); // FF: show $0.00 until the server sends jackpot values
    }

    #region Loading & Intro Sequence

    private IEnumerator WaitForInitialization()
    {
        float initializationTimeout = 20f;
        float timer = 0f;
        while (!gameManager.isInitialized && !gameManager.initializationFailed && timer < initializationTimeout)
        {
            timer += Time.deltaTime;
            yield return null;
        }

        if (gameManager.initializationFailed || !gameManager.isInitialized)
        {
            if (gameManager.socketManager != null)
            {
                gameManager.socketManager.SetRaycastBlocker(false);
            }

            if (popupManager != null)
            {
                string errorMsg = gameManager.initializationFailed ? "Game failed to initialize." : "Initialization timed out. Please check your connection.";
                popupManager.ShowErrorPopup("Connection Error", errorMsg, true);
            }
        }
        else
        {
            AudioManager.Instance?.PlayBgMusic();
        }
    }

    #endregion

    #region UI Synchronization Helpers

    private void SetTMPText(TMP_Text text1, TMP_Text text2, string content)
    {
        if (text1) text1.text = content;
        if (text2) text2.text = content;
    }

    private void SetGameObjectActive(GameObject obj1, GameObject obj2, bool active)
    {
        if (obj1) obj1.SetActive(active);
        if (obj2) obj2.SetActive(active);
    }

    private void SetButtonInteractable(Button btn1, Button btn2, bool interactable)
    {
        if (btn1) btn1.interactable = interactable;
        if (btn2) btn2.interactable = interactable;
    }

    private void SetButtonActive(Button btn1, Button btn2, bool active)
    {
        if (btn1) btn1.gameObject.SetActive(active);
        if (btn2) btn2.gameObject.SetActive(active);
    }

    #endregion

    #region Button Setup

    private void SetupButtons()
    {
        // Bet buttons
        if (betPlusButton)  betPlusButton.onClick.AddListener(() => gameManager.IncreaseBet());
        if (betMinusButton) betMinusButton.onClick.AddListener(() => gameManager.DecreaseBet());
        if (betPlusButtonPortrait)  betPlusButtonPortrait.onClick.AddListener(() => gameManager.IncreaseBet());
        if (betMinusButtonPortrait) betMinusButtonPortrait.onClick.AddListener(() => gameManager.DecreaseBet());

        // Spin button
        if (spinButton)
        {
            var holdHandler = spinButton.GetComponent<SpinButtonHoldHandler>();
            if (holdHandler != null)
            {
                holdHandler.OnClick.AddListener(OnSpinButtonPressed);
                holdHandler.OnHoldThreeSeconds.AddListener(OnSpinButtonHeld);
            }
            else
            {
                spinButton.onClick.AddListener(OnSpinButtonPressed);
            }
        }
        if (spinButtonPortrait)
        {
            var holdHandler = spinButtonPortrait.GetComponent<SpinButtonHoldHandler>();
            if (holdHandler != null)
            {
                holdHandler.OnClick.AddListener(OnSpinButtonPressed);
                holdHandler.OnHoldThreeSeconds.AddListener(OnSpinButtonHeld);
            }
            else
            {
                spinButtonPortrait.onClick.AddListener(OnSpinButtonPressed);
            }
        }

        // Stop button
        if (stopButton) stopButton.onClick.AddListener(OnStopButtonPressed);
        if (stopButtonPortrait) stopButtonPortrait.onClick.AddListener(OnStopButtonPressed);

        // Auto spin stop button
        if (autoSpinStopButton)
        {
            autoSpinStopButton.onClick.AddListener(() =>
            {
                AudioManager.Instance?.PlayAutoplayStop();
                gameManager.StopAutoPlay();
            });
        }
        if (autoSpinStopButtonPortrait)
        {
            autoSpinStopButtonPortrait.onClick.AddListener(() =>
            {
                AudioManager.Instance?.PlayAutoplayStop();
                gameManager.StopAutoPlay();
            });
        }

        if (autoPlayCloseButton) autoPlayCloseButton.onClick.AddListener(CloseAutoPlayPanel);
        if (autoPlayCloseButtonPortrait) autoPlayCloseButtonPortrait.onClick.AddListener(CloseAutoPlayPanel);

        if (gameQuitButton) gameQuitButton.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); OnExitButtonPressed(); });
        if (gameQuitButtonPortrait) gameQuitButtonPortrait.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); OnExitButtonPressed(); });

        if (expandButton) expandButton.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); OnExpand(); });
        if (shrinkButton) shrinkButton.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); OnShrink(); });
        if (expandButtonPortrait) expandButtonPortrait.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); OnExpand(); });
        if (shrinkButtonPortrait) shrinkButtonPortrait.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); OnShrink(); });


        // Take button for universal win popup
        if (uwpTakeButton) uwpTakeButton.onClick.AddListener(OnUniversalWinTakeButtonClicked);
        if (uwpTakeButtonPortrait) uwpTakeButtonPortrait.onClick.AddListener(OnUniversalWinTakeButtonClicked);
        if (freeSpinStartButton) freeSpinStartButton.onClick.AddListener(OnFreeSpinStartButtonClicked);
        if (freeSpinStartButtonPortrait) freeSpinStartButtonPortrait.onClick.AddListener(OnFreeSpinStartButtonClicked);

        // Speed buttons setup (Three-layer Toggle)
        if (normalSpeedButton) normalSpeedButton.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); SetSpeedMode(SpinSpeed.Turbo); });
        if (turboSpeedButton)  turboSpeedButton.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); SetSpeedMode(SpinSpeed.QuickSpin); });
        if (quickSpeedButton)  quickSpeedButton.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); SetSpeedMode(SpinSpeed.Normal); });
        if (normalSpeedButtonPortrait) normalSpeedButtonPortrait.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); SetSpeedMode(SpinSpeed.Turbo); });
        if (turboSpeedButtonPortrait)  turboSpeedButtonPortrait.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); SetSpeedMode(SpinSpeed.QuickSpin); });
        if (quickSpeedButtonPortrait)  quickSpeedButtonPortrait.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); SetSpeedMode(SpinSpeed.Normal); });
    }

    private void SetupAutoPlayPanel()
    {
        if (autoPlay10Button)       autoPlay10Button.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); StartAutoplayWithRounds(10); });
        if (autoPlay50Button)       autoPlay50Button.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); StartAutoplayWithRounds(50); });
        if (autoPlay100Button)      autoPlay100Button.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); StartAutoplayWithRounds(100); });
        if (autoPlay200Button)      autoPlay200Button.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); StartAutoplayWithRounds(200); });
        if (autoPlay500Button)      autoPlay500Button.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); StartAutoplayWithRounds(500); });
        if (autoPlayInfiniteButton) autoPlayInfiniteButton.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); StartAutoplayWithRounds(-1); });

        if (autoPlay10ButtonPortrait)       autoPlay10ButtonPortrait.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); StartAutoplayWithRounds(10); });
        if (autoPlay50ButtonPortrait)       autoPlay50ButtonPortrait.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); StartAutoplayWithRounds(50); });
        if (autoPlay100ButtonPortrait)      autoPlay100ButtonPortrait.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); StartAutoplayWithRounds(100); });
        if (autoPlay200ButtonPortrait)      autoPlay200ButtonPortrait.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); StartAutoplayWithRounds(200); });
        if (autoPlay500ButtonPortrait)      autoPlay500ButtonPortrait.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); StartAutoplayWithRounds(500); });
        if (autoPlayInfiniteButtonPortrait) autoPlayInfiniteButtonPortrait.onClick.AddListener(() => { AudioManager.Instance?.PlayButton(); StartAutoplayWithRounds(-1); });
    }

    private void SetupSettingsPanel()
    {
        if (settingsOpenButton) settingsOpenButton.onClick.AddListener(() => { 
            AudioManager.Instance?.PlayButton(); 
            if (isSettingsPanelOpen)
                CloseSettingsPanel();
            else
                OpenSettingsPanel();
        });
        if (settingsOpenButtonPortrait) settingsOpenButtonPortrait.onClick.AddListener(() => { 
            AudioManager.Instance?.PlayButton(); 
            if (isSettingsPanelOpen)
                CloseSettingsPanel();
            else
                OpenSettingsPanel();
        });

        if (settingsCloseButton) settingsCloseButton.onClick.AddListener(() => { 
            AudioManager.Instance?.PlayButton(); 
            CloseSettingsPanel(); 
        });
        if (settingsCloseButtonPortrait) settingsCloseButtonPortrait.onClick.AddListener(() => { 
            AudioManager.Instance?.PlayButton(); 
            CloseSettingsPanel(); 
        });
        if (settingsBgCloseButton) settingsBgCloseButton.onClick.AddListener(() => { 
            AudioManager.Instance?.PlayButton(); 
            CloseSettingsPanel(); 
        });
        if (settingsBgCloseButtonPortrait) settingsBgCloseButtonPortrait.onClick.AddListener(() => { 
            AudioManager.Instance?.PlayButton(); 
            CloseSettingsPanel(); 
        });

        SetButtonActive(settingsOpenButton, settingsOpenButtonPortrait, true);
        SetButtonActive(settingsCloseButton, settingsCloseButtonPortrait, false);
        SetButtonActive(settingsBgCloseButton, settingsBgCloseButtonPortrait, false);

        // Sound panel buttons & sliders
        if (soundPanelOpenButton) soundPanelOpenButton.onClick.AddListener(OpenSoundPanel);
        if (soundPanelOpenButtonPortrait) soundPanelOpenButtonPortrait.onClick.AddListener(OpenSoundPanel);
        if (soundPanelCloseButton) soundPanelCloseButton.onClick.AddListener(CloseSoundPanel);

        if (musicSlider)
        {
            if (AudioManager.Instance != null) musicSlider.value = AudioManager.Instance.MusicVolume;
            musicSlider.onValueChanged.AddListener(OnMusicSliderChanged);
        }
        if (sfxSlider)
        {
            if (AudioManager.Instance != null) sfxSlider.value = AudioManager.Instance.SfxVolume;
            sfxSlider.onValueChanged.AddListener(OnSfxSliderChanged);
        }
    }

    private void SetupGameRulesPanel()
    {
        if (gameRulesOpenButton) gameRulesOpenButton.onClick.AddListener(OpenGameRulesPanel);
        if (gameRulesOpenButtonPortrait) gameRulesOpenButtonPortrait.onClick.AddListener(OpenGameRulesPanel);

        if (gameRulesBackButton) gameRulesBackButton.onClick.AddListener(() => { AudioManager.Instance?.PlayPopupClose(); CloseGameRulesPanel(); });
    }

    private void SetupGuidePanel()
    {
        if (guideOpenButton) guideOpenButton.onClick.AddListener(OpenGuidePanel);
        if (guideOpenButtonPortrait) guideOpenButtonPortrait.onClick.AddListener(OpenGuidePanel);

        if (guideBackButton) guideBackButton.onClick.AddListener(() => { AudioManager.Instance?.PlayPopupClose(); CloseGuidePanel(); });
    }

    #endregion

    #region Game Events

    internal void OnGameInitialized()
    {
        currentWinDisplayValue = 0;
        UpdateBetDisplay();
        UpdateBalanceDisplay();
        ResetWinDisplay();
    }

    internal void OnSpinStarted()
    {
        // FF: PlayFFSpinStart is invoked from GameManager.StartSpin

        if (gameManager.isInFreeSpins)
        {
            SetSpinStopButtonStates(isSpinningState: false, isInteractable: false); // FF: dark (disabled) SPIN during free games
        }
        else
        {
            SetSpinStopButtonStates(isSpinningState: true, isInteractable: true);
            SetBetControlsEnabled(false);
            SetButtonInteractable(settingsOpenButton, settingsOpenButtonPortrait, true);
            ResetWinDisplay();
        }

        UpdateBalanceDisplay();

        CloseAutoPlayPanelImmediate();
    }

    internal void OnSpinResultReceived()
    {
        if (gameManager.isAutoPlaying)
        {
            SetSpinStopButtonStates(isSpinningState: true, isInteractable: true);
        }
        else if (gameManager.isInFreeSpins)
        {
            SetSpinStopButtonStates(isSpinningState: false, isInteractable: false); // FF: dark (disabled) SPIN during free games
        }
        else
        {
            SetSpinStopButtonStates(isSpinningState: true, isInteractable: true);
        }
    }

    internal void OnSpinStopping(SpinResult result = null)
    {
        UpdateBalanceDisplay();
        if (result != null)
        {
            // FF: Task 4 - During free games round total from totalFreeSpinsWin
            double displayWin = (gameManager != null && gameManager.isInFreeSpins)
                ? (result.totalFreeSpinsWin > 0 ? result.totalFreeSpinsWin : result.serverTotalRoundWin)
                : result.winAmount;
            ShowBottomWin(displayWin);
        }
    }

    internal void OnSpinCompleted(SpinResult result = null)
    {
        if (result != null)
        {
            // FF: Task 4 - During free games round total from totalFreeSpinsWin
            double displayWin = (gameManager != null && gameManager.isInFreeSpins)
                ? (result.totalFreeSpinsWin > 0 ? result.totalFreeSpinsWin : result.serverTotalRoundWin)
                : result.winAmount;

            // FF: Autospin - add up every spin's win, show it once when all rounds are done
            bool inFree = gameManager != null && gameManager.isInFreeSpins;
            if (!inFree && ((gameManager != null && gameManager.isAutoPlaying) || autoPlayEndPending))
                autoPlayWinTotal += result.winAmount;

            if (autoPlayEndPending) { autoPlayEndPending = false; ShowAutoPlayTotal(); }
            else ShowBottomWin(displayWin);
        }
        UpdateBalanceDisplay();

        if (gameManager.isAutoPlaying)
        {
            SetSpinStopButtonStates(isSpinningState: true, isInteractable: true);
        }
        else if (gameManager.isInFreeSpins)
        {
            SetSpinStopButtonStates(isSpinningState: false, isInteractable: false); // FF: dark (disabled) SPIN during free games
        }
        else
        {
            SetSpinStopButtonStates(isSpinningState: false, isInteractable: true);

            SetBetControlsEnabled(true);
            SetButtonInteractable(settingsOpenButton, settingsOpenButtonPortrait, true);
        }
    }

    internal void TriggerBigWinPopup(SpinResult result, System.Action onComplete = null)
    {
        double winAmount = (result != null) ? result.winAmount : 0;
        ShowUniversalWinPopup(WinPopupType.BigWin, winAmount, 0, onComplete);
    }

    // FF: BIG WIN keeps the bottom button as after any normal win (as in the reference):
    // autospin -> STOP with count, free games -> dark SPIN, base game -> normal SPIN (presses are ignored while the popup is busy)
    internal void KeepSpinButtonDuringBigWin()
    {
        if (gameManager.isAutoPlaying)
        {
            SetSpinStopButtonStates(isSpinningState: true, isInteractable: true);
        }
        else if (gameManager.isInFreeSpins)
        {
            SetSpinStopButtonStates(isSpinningState: false, isInteractable: false);
        }
        else
        {
            SetSpinStopButtonStates(isSpinningState: false, isInteractable: true);
            SetBetControlsEnabled(false);
        }
    }

    internal void DisableControlsDuringWinAnimation()
    {
        SetBetControlsEnabled(false);
        SetSpinStopButtonStates(isSpinningState: false, isInteractable: false);
    }

    // FF: Task 5 - Lock input while nudging (spin, bet +/-, autoplay, settings)
    internal void DisableControlsForNudge(bool isAutoPlaying)
    {
        SetBetControlsEnabled(false);
        SetButtonInteractable(settingsOpenButton, settingsOpenButtonPortrait, false);
        CloseSettingsPanelImmediate();
        CloseAutoPlayPanelImmediate();

        if (isAutoPlaying)
        {
            // Allow stopping autoplay during the 0.7s wait
            SetButtonActive(autoSpinStopButton, autoSpinStopButtonPortrait, true);
            SetButtonInteractable(autoSpinStopButton, autoSpinStopButtonPortrait, true);
        }
        else
        {
            SetSpinStopButtonStates(isSpinningState: false, isInteractable: false);
        }
    }

    // FF: Task 5 - Lock all controls completely during nudge execution
    internal void LockAllControlsForNudgeExecution()
    {
        SetBetControlsEnabled(false);
        SetButtonInteractable(settingsOpenButton, settingsOpenButtonPortrait, false);
        SetSpinStopButtonStates(isSpinningState: false, isInteractable: false);
        SetButtonInteractable(autoSpinStopButton, autoSpinStopButtonPortrait, false);
    }

    internal void EnableControlsAfterWinAnimation()
    {
        if (isSpecialWinActive) return;

        if (gameManager.isAutoPlaying)
        {
            SetSpinStopButtonStates(isSpinningState: true, isInteractable: true);
        }
        else if (gameManager.isInFreeSpins)
        {
            SetSpinStopButtonStates(isSpinningState: false, isInteractable: false); // FF: dark (disabled) SPIN during free games
        }
        else
        {
            SetBetControlsEnabled(true);
            SetButtonInteractable(settingsOpenButton, settingsOpenButtonPortrait, true);
            SetSpinStopButtonStates(isSpinningState: false, isInteractable: true);
        }
    }

    #endregion

    #region Spin Button

    public void OnSpinButtonPressed()
    {
        if (gameManager.isAutoPlaying)
        {
            AudioManager.Instance?.PlayAutoplayStop();
            gameManager.StopAutoPlay();
            return;
        }

        if (!gameManager.IsSpinning())
        {
            gameManager.RequestSpin();
        }
    }

    private void OnStopButtonPressed()
    {
        if (gameManager.isAutoPlaying)
        {
            AudioManager.Instance?.PlayAutoplayStop();
            gameManager.StopAutoPlay();
            return;
        }

        if (gameManager.IsSpinning())
        {
            // Rapid-stop cooldown: prevent the player from spamming the stop button
            if (Time.unscaledTime - lastRapidStopTime < rapidStopCooldown)
                return;

            lastRapidStopTime = Time.unscaledTime;
            AudioManager.Instance?.PlaySpinStop();
            gameManager.RequestStop();
        }
    }

    internal void DisableSpinButtonDuringStop()
    {
        if (gameManager.isAutoPlaying)
        {
            SetButtonActive(spinButton, spinButtonPortrait, false);
            SetButtonActive(stopButton, stopButtonPortrait, false);
            SetButtonActive(autoSpinStopButton, autoSpinStopButtonPortrait, true);
            SetButtonInteractable(autoSpinStopButton, autoSpinStopButtonPortrait, false);
        }
        else
        {
            SetButtonActive(autoSpinStopButton, autoSpinStopButtonPortrait, false);
            SetButtonActive(spinButton, spinButtonPortrait, false);
            SetButtonActive(stopButton, stopButtonPortrait, true);
            SetButtonInteractable(stopButton, stopButtonPortrait, false);
        }
    }

    internal void SetSpinStopButtonStates(bool isSpinningState, bool isInteractable)
    {
        if (gameManager.isAutoPlaying)
        {
            SetButtonActive(spinButton, spinButtonPortrait, false);
            SetButtonActive(stopButton, stopButtonPortrait, false);
            SetButtonActive(autoSpinStopButton, autoSpinStopButtonPortrait, true);
            SetButtonInteractable(autoSpinStopButton, autoSpinStopButtonPortrait, isInteractable);
        }
        else
        {
            SetButtonActive(autoSpinStopButton, autoSpinStopButtonPortrait, false);
            
            if (isSpinningState)
            {
                SetButtonActive(spinButton, spinButtonPortrait, false);
                SetButtonActive(stopButton, stopButtonPortrait, true);
                SetButtonInteractable(stopButton, stopButtonPortrait, isInteractable);
            }
            else
            {
                SetButtonActive(stopButton, stopButtonPortrait, false);
                SetButtonActive(spinButton, spinButtonPortrait, true);
                SetButtonInteractable(spinButton, spinButtonPortrait, isInteractable);
            }
        }
    }

    #endregion

    #region Bet Controls

    internal void UpdateBetDisplay()
    {
        if (gameManager.gameConfig == null) return;

        double totalPay = gameManager.GetTotalPay();

        if (betAmountText) betAmountText.text = FormatAmount(totalPay);
        if (betAmountTextPortrait) betAmountTextPortrait.text = "TOTAL PAY : " + FormatAmount(totalPay);

        UpdateBetButtonStates();
        UpdateGameRulesDynamicTexts();
    }

    private void UpdateBetButtonStates()
    {
        SetButtonInteractable(betMinusButton, betMinusButtonPortrait, true);
        SetButtonInteractable(betPlusButton, betPlusButtonPortrait, true);
    }

    #endregion

    #region Auto Play Panel

    public void OnSpinButtonHeld()
    {
        if (gameManager.currentState == GameState.Idle && !gameManager.isAutoPlaying)
        {
            AudioManager.Instance?.PlayButton();
            OpenAutoPlayPanel();
        }
    }

    private void OpenAutoPlayPanel()
    {
        AudioManager.Instance?.PlayAutoplayPanelOpen();
        if (isSettingsPanelOpen)
            CloseSettingsPanelImmediate();

        SetGameObjectActive(autoPlayPanel, autoPlayPanelPortrait, true);
        if (autoPlayPanelRect)
        {
            autoPlayPanelRect.anchoredPosition = new Vector2(autoPlayPanelRect.anchoredPosition.x, -600f);
            autoPlayPanelRect.DOAnchorPosY(0f, 0.35f).SetEase(Ease.OutCubic);
        }
        if (autoPlayPanelRectPortrait)
        {
            autoPlayPanelRectPortrait.anchoredPosition = new Vector2(autoPlayPanelRectPortrait.anchoredPosition.x, -600f);
            autoPlayPanelRectPortrait.DOAnchorPosY(0f, 0.35f).SetEase(Ease.OutCubic);
        }
    }

    private void CloseAutoPlayPanel()
    {
        AudioManager.Instance?.PlayPopupClose();

        if (autoPlayPanelRect)
        {
            autoPlayPanelRect.DOAnchorPosY(-600f, 0.35f).SetEase(Ease.InCubic).OnComplete(() =>
            {
                if (autoPlayPanel) autoPlayPanel.SetActive(false);
            });
        }
        else
        {
            if (autoPlayPanel) autoPlayPanel.SetActive(false);
        }

        if (autoPlayPanelRectPortrait)
        {
            autoPlayPanelRectPortrait.DOAnchorPosY(-600f, 0.35f).SetEase(Ease.InCubic).OnComplete(() =>
            {
                if (autoPlayPanelPortrait) autoPlayPanelPortrait.SetActive(false);
            });
        }
        else
        {
            if (autoPlayPanelPortrait) autoPlayPanelPortrait.SetActive(false);
        }
    }

    private void StartAutoplayWithRounds(int rounds)
    {
        CloseAutoPlayPanel();
        gameManager.StartAutoPlay(rounds);
    }

    internal void OnAutoPlayStarted()
    {
        UpdateAutoPlayCount();
        SetSpinStopButtonStates(isSpinningState: true, isInteractable: true);
        SetBetControlsEnabled(false);
    }

    internal void OnAutoPlayStopped()
    {
        SetButtonActive(autoSpinStopButton, autoSpinStopButtonPortrait, false);

        bool isRoundActive = gameManager.IsSpinning() || gameManager.lastResult != null;

        // FF: All autospin rounds done -> count up the session total.
        // Ended by free games -> count up the total now (autospin does not resume after free games).
        // Stopped mid-spin -> show it when that spin completes.
        if (gameManager.isInFreeSpins) ShowAutoPlayTotal(); // ended by free games
        else if (isRoundActive) autoPlayEndPending = true;
        else ShowAutoPlayTotal();

        if (!isRoundActive && !gameManager.isInFreeSpins)
        {
            SetSpinStopButtonStates(isSpinningState: false, isInteractable: true);
            SetBetControlsEnabled(true);
            SetButtonInteractable(settingsOpenButton, settingsOpenButtonPortrait, true);
        }
        else if (isRoundActive)
        {
            SetButtonActive(spinButton, spinButtonPortrait, false);
            SetButtonActive(stopButton, stopButtonPortrait, false);
            SetButtonActive(autoSpinStopButton, autoSpinStopButtonPortrait, true);
            SetButtonInteractable(autoSpinStopButton, autoSpinStopButtonPortrait, false);
        }
    }

    internal void UpdateAutoPlayCount()
    {
        string displayStr = "";
        if (gameManager.autoPlayTotalRounds == -1 || gameManager.autoPlayRemainingRounds < 0)
        {
            displayStr = "∞";
        }
        else
        {
            displayStr = $"{gameManager.autoPlayRemainingRounds}";
        }

        SetTMPText(autoSpinRemainingText, autoSpinRemainingTextPortrait, displayStr);
    }

    #endregion

    #region Spin Speed Universal Toggle Logic

    public void SetSpeedMode(SpinSpeed speed)
    {
        gameManager.SetSpinSpeed(speed);
        UpdateSpeedButtonsVisibility(speed);
    }

    private void UpdateSpeedButtonsVisibility(SpinSpeed speed)
    {
        SetButtonActive(normalSpeedButton, normalSpeedButtonPortrait, speed == SpinSpeed.Normal);
        SetButtonActive(turboSpeedButton, turboSpeedButtonPortrait, speed == SpinSpeed.Turbo);
        SetButtonActive(quickSpeedButton, quickSpeedButtonPortrait, speed == SpinSpeed.QuickSpin);
    }

    #endregion

    #region Sound Panel

    private void OpenSoundPanel()
    {
        AudioManager.Instance?.PlayButton();
        if (soundPanel == null) return;
        soundPanel.SetActive(true);
        if (soundPanelRect != null)
        {
            AnimatePopupOpen(soundPanelRect);
        }
        if (musicSlider && AudioManager.Instance != null)
        {
            musicSlider.value = AudioManager.Instance.MusicVolume;
        }
        if (sfxSlider && AudioManager.Instance != null)
        {
            sfxSlider.value = AudioManager.Instance.SfxVolume;
        }
    }

    private void CloseSoundPanel()
    {
        if (soundPanel == null || !soundPanel.activeSelf) return;
        if (soundPanelRect != null)
        {
            AnimatePopupClose(soundPanelRect, () =>
            {
                soundPanel.SetActive(false);
            });
        }
        else
        {
            soundPanel.SetActive(false);
        }
    }

    private void OnMusicSliderChanged(float val)
    {
        AudioManager.Instance?.SetMusicVolume(val);
    }

    private void OnSfxSliderChanged(float val)
    {
        AudioManager.Instance?.SetSfxVolume(val);
    }

    #endregion

    #region Settings Panel

    private void OpenSettingsPanel()
    {
        if ((autoPlayPanel && autoPlayPanel.activeSelf) || (autoPlayPanelPortrait && autoPlayPanelPortrait.activeSelf))
            CloseAutoPlayPanelImmediate();

        isSettingsPanelOpen = true;

        SetButtonActive(settingsOpenButton, settingsOpenButtonPortrait, false);
        SetButtonActive(settingsCloseButton, settingsCloseButtonPortrait, true);
        SetButtonActive(settingsBgCloseButton, settingsBgCloseButtonPortrait, true);

        if (settingsPanel)
        {
            settingsPanel.SetActive(true);
            CanvasGroup cg = settingsPanel.GetComponent<CanvasGroup>();
            if (cg == null) cg = settingsPanel.AddComponent<CanvasGroup>();
            cg.DOKill();
            cg.DOFade(1f, 0.35f);
        }

        if (settingsPanelPortrait)
        {
            settingsPanelPortrait.SetActive(true);
            CanvasGroup cg = settingsPanelPortrait.GetComponent<CanvasGroup>();
            if (cg == null) cg = settingsPanelPortrait.AddComponent<CanvasGroup>();
            cg.DOKill();
            cg.DOFade(1f, 0.35f);
        }
    }

    private void CloseSettingsPanel()
    {
        isSettingsPanelOpen = false;

        SetButtonActive(settingsOpenButton, settingsOpenButtonPortrait, true);
        SetButtonActive(settingsCloseButton, settingsCloseButtonPortrait, false);
        SetButtonActive(settingsBgCloseButton, settingsBgCloseButtonPortrait, false);

        if (settingsPanel)
        {
            CanvasGroup cg = settingsPanel.GetComponent<CanvasGroup>();
            if (cg == null) cg = settingsPanel.AddComponent<CanvasGroup>();
            cg.DOKill();
            cg.DOFade(0f, 0.35f).OnComplete(() =>
            {
                settingsPanel.SetActive(false);
            });
        }

        if (settingsPanelPortrait)
        {
            CanvasGroup cg = settingsPanelPortrait.GetComponent<CanvasGroup>();
            if (cg == null) cg = settingsPanelPortrait.AddComponent<CanvasGroup>();
            cg.DOKill();
            cg.DOFade(0f, 0.35f).OnComplete(() =>
            {
                settingsPanelPortrait.SetActive(false);
            });
        }
    }

    private void CloseSettingsPanelImmediate()
    {
        isSettingsPanelOpen = false;

        SetButtonActive(settingsOpenButton, settingsOpenButtonPortrait, true);
        SetButtonActive(settingsCloseButton, settingsCloseButtonPortrait, false);
        SetButtonActive(settingsBgCloseButton, settingsBgCloseButtonPortrait, false);

        if (settingsPanel)
        {
            CanvasGroup cg = settingsPanel.GetComponent<CanvasGroup>();
            if (cg != null)
            {
                cg.DOKill();
                cg.alpha = 0f;
            }
            settingsPanel.SetActive(false);
        }

        if (settingsPanelPortrait)
        {
            CanvasGroup cg = settingsPanelPortrait.GetComponent<CanvasGroup>();
            if (cg != null)
            {
                cg.DOKill();
                cg.alpha = 0f;
            }
            settingsPanelPortrait.SetActive(false);
        }
    }

    private void CloseAutoPlayPanelImmediate()
    {
        if (autoPlayPanelRect) autoPlayPanelRect.localScale = Vector3.one;
        if (autoPlayPanelRectPortrait) autoPlayPanelRectPortrait.localScale = Vector3.one;
        SetGameObjectActive(autoPlayPanel, autoPlayPanelPortrait, false);
    }

    #endregion

    #region Game Rules Panel

    private void OpenGameRulesPanel()
    {
        if (isSettingsPanelOpen)
        {
            CloseSettingsPanelImmediate();
        }
        ShowGameRulesPanel();
    }

    private void ShowGameRulesPanel()
    {
        if (gameRulesPanel == null) return;
        Vector2 pos = contentRectGameRulesPanel.anchoredPosition;
        pos.y = 0f;
        contentRectGameRulesPanel.anchoredPosition = pos;
        gameRulesPanel.SetActive(true);
    }

    private void CloseGameRulesPanel()
    {
        if (gameRulesPanel == null) return;
        gameRulesPanel.SetActive(false);
    }

    #endregion

    #region Guide Panel

    private void OpenGuidePanel()
    {
        if (isSettingsPanelOpen)
        {
            CloseSettingsPanelImmediate();
        }
        ShowGuidePanel();
    }

    private void ShowGuidePanel()
    {
        if (guidePanel == null) return;
        Vector2 pos = contentRectGuidePanel.anchoredPosition;
        pos.y = 0f;
        contentRectGuidePanel.anchoredPosition = pos;
        guidePanel.SetActive(true);
    }

    private void CloseGuidePanel()
    {
        if (guidePanel == null) return;
        guidePanel.SetActive(false);
    }

    #endregion

    #region Free Spins Flow

    internal void OnFreeSpinsStarted(int spins)
    {
        OnFreeSpinsTriggered(spins);
    }

    internal void OnFreeSpinsTriggered(int spinsAwarded)
    {
        if (freeSpinStartButton == null)
        {
            // Fallback (no START button assigned): old behaviour - free games start when the popup closes
            ShowUniversalWinPopup(WinPopupType.FreeSpinTrigger, 0, spinsAwarded, () => StartFreeSpinsSequence(spinsAwarded));
            return;
        }

        // FF: Free games begin only when the player presses START (popup closes by itself after 3 s)
        pendingFreeSpinStart = () => StartFreeSpinsSequence(spinsAwarded);
        ShowUniversalWinPopup(WinPopupType.FreeSpinTrigger, 0, spinsAwarded, null);
    }

    private SlotView GetSlotView()
    {
        if (slotView != null) return slotView;
        if (gameManager != null) return gameManager.SlotView;
        return null;
    }

    // FF: Track current free game mode state for idempotency
    private bool isFreeGameMode;
    private bool freeGameModeInitializedOnce;

    // FF: Task 2 - One switch for free-game mode (idempotent)
    public void SetFreeGameMode(bool on)
    {
        if (freeGameModeInitializedOnce && on == isFreeGameMode) return;
        freeGameModeInitializedOnce = true;
        isFreeGameMode = on;

        if (hideInFreeGames != null)
        {
            for (int i = 0; i < hideInFreeGames.Length; i++)
            {
                if (hideInFreeGames[i] != null) hideInFreeGames[i].SetActive(!on);
            }
        }

        if (showInFreeGames != null)
        {
            for (int i = 0; i < showInFreeGames.Length; i++)
            {
                if (showInFreeGames[i] != null) showInFreeGames[i].SetActive(on);
            }
        }

        SetBetControlsEnabled(!on);
        GetSlotView()?.SetFreeGameLayout(on);
        GetSlotView()?.SetAllSideCellsVisible(on);

        var nc = nudgeController != null ? nudgeController : (gameManager != null ? gameManager.nudgeController : null);
        if (nc != null)
        {
            nc.DisableAllButtons();
        }

        if (on)
        {
            AudioManager.Instance?.PlayGridOpen();
            AudioManager.Instance?.PlayFreeSpinBg();
        }
        else
        {
            AudioManager.Instance?.PlayGridClose();
            AudioManager.Instance?.PlayMainBg();
        }
    }

    private void StartFreeSpinsSequence(int spinsAwarded)
    {
        // FF: START pressed - the bonus win frames turn off now
        SlotView sv = GetSlotView();
        if (sv != null) sv.StopAllWinAnimations();

        initialFreeSpins = spinsAwarded;
        totalFreeSpinsAwarded = spinsAwarded;

        // FF: Task 5 - Freeze balance display for the whole free spins round
        isFreeSpinsBalanceFrozen = true;
        frozenFreeSpinsBalance = (gameManager != null && gameManager.playerData != null) ? gameManager.playerData.balance : 0;
        UpdateBalanceDisplay();

        // FF: Task 6 - Grid layout switch to full 5x3 for Free Games
        GetSlotView()?.SetFreeGameLayout(true);
        
        if (gameLogoObject) gameLogoObject.SetActive(false);
        // FF: Task 2 - One switch for free-game mode
        SetFreeGameMode(true);

        UpdateFreeSpinCount(0, spinsAwarded);
        ResetWinDisplay();
        gameManager.StartFirstFreeSpin();
    }

    // FF: Task 4 - Retrigger popup
    internal void ShowRetrigger(int spins, System.Action onDone)
    {
        if (retriggerPopup == null)
        {
            onDone?.Invoke();
            return;
        }

        retriggerPopup.SetActive(true);
        // FF: Play retrigger sound
        AudioManager.Instance?.PlayRetrigger();
        var btn = retriggerPopup.GetComponentInChildren<Button>();
        bool completed = false;

        System.Action finish = () =>
        {
            if (completed) return;
            completed = true;
            if (retriggerPopup != null) retriggerPopup.SetActive(false);
            onDone?.Invoke();
        };

        if (btn != null)
        {
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() => finish());
        }

        StartCoroutine(AutoDismissRetrigger(2.0f, finish));
    }

    private IEnumerator AutoDismissRetrigger(float delay, System.Action onDismiss)
    {
        yield return new WaitForSeconds(delay);
        onDismiss?.Invoke();
    }

    // FF: Task 8 - Jackpot win hook
    internal void ShowJackpotWin(string tier, double amount, System.Action onClose)
    {
        if (jackpotPanel == null)
        {
            onClose?.Invoke();
            return;
        }

        jackpotPanel.SetActive(true);
        // FF: Play jackpot win sound
        AudioManager.Instance?.PlayJackpotWin();

        if (jackpotTierText != null)
        {
            jackpotTierText.text = tier ?? "JACKPOT";
        }

        if (jackpotAmountText != null)
        {
            jackpotAmountText.text = "0.00";
            // FF: Count-up loop while jackpot value climbs
            AudioManager.Instance?.StartCountUpLoop();
            DOTween.To(() => 0.0, x => jackpotAmountText.text = FormatAmount(x), amount, 2.0f)
                .SetEase(Ease.Linear)
                .OnComplete(() =>
                {
                    if (jackpotAmountText != null) jackpotAmountText.text = FormatAmount(amount);
                    AudioManager.Instance?.StopCountUpLoop();
                    AudioManager.Instance?.PlayCountUpEnd();
                })
                .OnKill(() =>
                {
                    AudioManager.Instance?.StopCountUpLoop();
                });
        }

        if (jackpotTakeButton != null)
        {
            jackpotTakeButton.onClick.RemoveAllListeners();
            jackpotTakeButton.onClick.AddListener(() =>
            {
                AudioManager.Instance?.StopCountUpLoop();
                if (jackpotPanel != null) jackpotPanel.SetActive(false);
                onClose?.Invoke();
            });
        }
        else
        {
            StartCoroutine(AutoDismissJackpot(3.0f, () =>
            {
                AudioManager.Instance?.StopCountUpLoop();
                if (jackpotPanel != null) jackpotPanel.SetActive(false);
                onClose?.Invoke();
            }));
        }
    }

    private IEnumerator AutoDismissJackpot(float delay, System.Action onDismiss)
    {
        yield return new WaitForSeconds(delay);
        onDismiss?.Invoke();
    }

    internal void OnFreeSpinsEnded(double serverTotalRoundWin, int serverTotalSpinsUsed)
    {
        initialFreeSpins = 0;
        totalFreeSpinsAwarded = 0;

        ShowUniversalWinPopup(WinPopupType.FreeSpinComplete, serverTotalRoundWin, 0, () =>
        {
            // FF: Task 5 - Unfreeze balance display after outcome panel TAKE
            isFreeSpinsBalanceFrozen = false;
            UpdateBalanceDisplay();

            // FF: Task 6 - Switch grid layout back to base game
            GetSlotView()?.SetFreeGameLayout(false);
            // FF: Task 2 - One switch for free-game mode
            SetFreeGameMode(false);

            StartCoroutine(EndFreeSpinsTransitionSequence(serverTotalRoundWin));
        });
    }

    private IEnumerator EndFreeSpinsTransitionSequence(double freeGamesTotalWin = 0)
    {
        // FF: No black-film fade here (CNY leftover). The switch back to the base game is instant,
        // the same as the start of free games.
        if (transitionBackFilm != null) transitionBackFilm.gameObject.SetActive(false);

        // Setup main slot UI state
        if (freeSpinCountContainer) freeSpinCountContainer.SetActive(false);
        if (gameLogoObject) gameLogoObject.SetActive(true);

        // FF: After free games, count the bottom win up 0 -> free-games total (stays until the next spin resets it)
        ResetWinDisplay();
        if (freeGamesTotalWin > 0) AnimateWinUpdate(freeGamesTotalWin, bottomWinCountUpDuration);

        SetSpinStopButtonStates(isSpinningState: false, isInteractable: true);
        SetButtonInteractable(settingsOpenButton, settingsOpenButtonPortrait, true);
        SetBetControlsEnabled(true);

        yield return null;
    }

    // FF: Free spins header - only the remaining number (sprite digits); "FREE" and "SPINS" are images
    internal void UpdateFreeSpinCount(int playedSpins, int totalSpins = -1)
    {
        if (totalSpins > 0)
        {
            totalFreeSpinsAwarded = totalSpins;
        }

        int remaining = (totalFreeSpinsAwarded >= playedSpins && totalSpins > 0)
            ? (totalFreeSpinsAwarded - playedSpins)
            : playedSpins;

        if (freeSpinCountContainer) freeSpinCountContainer.SetActive(true);
        if (remainingFreeSpinsText) remainingFreeSpinsText.text = ToSpriteDigits(remaining.ToString()); // FF: number only, sprite digits (FREE / SPINS are images)
        // FF: Play free spin tick sound on counter update
        AudioManager.Instance?.PlayFreeSpinTick();
    }

    public void UpdateFreeSpinRemainingCount(int remaining)
    {
        if (freeSpinCountContainer) freeSpinCountContainer.SetActive(true);
        if (remainingFreeSpinsText) remainingFreeSpinsText.text = ToSpriteDigits(remaining.ToString()); // FF: number only, sprite digits (FREE / SPINS are images)
        // FF: Play free spin tick sound on counter update
        AudioManager.Instance?.PlayFreeSpinTick();
    }

    #endregion

    #region Expand / Shrink

    private void InitializeExpandShrink()
    {
        SetExpandShrinkButtons(isExpanded: false);
    }

    private void OnExpand()
    {
        isExpanded = true;
        jsFunctCalls?.RequestExpandGame();
        SetExpandShrinkButtons(isExpanded: true);
    }

    private void OnShrink()
    {
        isExpanded = false;
        jsFunctCalls?.RequestShrinkGame();
        SetExpandShrinkButtons(isExpanded: false);
    }

    private void SetExpandShrinkButtons(bool isExpanded)
    {
        SetButtonActive(expandButton, expandButtonPortrait, !isExpanded);
        SetButtonActive(shrinkButton, shrinkButtonPortrait, isExpanded);
    }

    private void RegisterFullscreenListener()
    {
        jsFunctCalls?.RegisterFullscreenListener(gameObject.name);
    }

    internal void OnFullscreenChanged(string isFullscreen)
    {
        bool newExpandedState = isFullscreen == "1";
        Debug.Log($"[UI] OnFullscreenChanged callback: isFullscreen={isFullscreen}, newState={newExpandedState}");

        if (isExpanded != newExpandedState)
        {
            isExpanded = newExpandedState;
            SetExpandShrinkButtons(isExpanded);
            Debug.Log($"[UI] Button states synced to fullscreen: {(isExpanded ? "EXPANDED" : "SHRINK")}");
        }
    }
    
    #endregion

    #region Popup Animations (Generic)

    private void AnimatePopupOpen(RectTransform popupRect)
    {
        if (!popupRect) return;
        popupRect.localScale = Vector3.zero;
        popupRect.DOScale(1.4f, 0.3f).SetEase(Ease.OutBack);
    }

    private void AnimatePopupClose(RectTransform popupRect, System.Action onComplete)
    {
        if (!popupRect) return;

        AudioManager.Instance?.PlayPopupClose();

        Sequence closeSeq = DOTween.Sequence();
        closeSeq.Append(popupRect.DOScale(1.1f, 0.1f));
        closeSeq.Append(popupRect.DOScale(0f, 0.2f).SetEase(Ease.InBack));
        closeSeq.OnComplete(() =>
        {
            popupRect.localScale = new Vector3(1.4f, 1.4f, 1.4f);
            onComplete?.Invoke();
        });
    }

    #endregion

    #region Display Updates

    internal void UpdatePingDisplay(int pingMs)
    {
        SetTMPText(pingText, pingTextPortrait, $"{pingMs} ms");
    }

    internal void UpdatePingDisplay(string content)
    {
        SetTMPText(pingText, pingTextPortrait, content);
    }

    internal void UpdateJackpotDisplay(JackpotValues values)
    {
        if (values == null) return;

        SetTMPText(grandJackpotText, grandJackpotTextPortrait, FormatJackpotValue(values.grandJackpot));
        SetTMPText(majorJackpotText, majorJackpotTextPortrait, FormatJackpotValue(values.majorJackpot));
        SetTMPText(minorJackpotText, minorJackpotTextPortrait, FormatJackpotValue(values.minorJackpot));
        SetTMPText(miniJackpotText, miniJackpotTextPortrait, FormatJackpotValue(values.miniJackpot));
    }

    private string FormatJackpotValue(string val)
    {
        if (string.IsNullOrEmpty(val)) return "$0.00";
        return val.StartsWith("$") ? val : "$" + val;
    }

    internal void UpdateBalanceDisplay()
    {
        // FF: Task 5 - Free games: display frozen for the whole round
        double displayBalance;
        if (isFreeSpinsBalanceFrozen || (gameManager != null && gameManager.isInFreeSpins))
        {
            displayBalance = frozenFreeSpinsBalance;
        }
        else
        {
            displayBalance = (gameManager != null && gameManager.playerData != null) ? gameManager.playerData.balance : 0;
        }
        SetTMPText(balanceText, balanceTextPortrait, "BALANCE : " + FormatAmount(displayBalance));
    }

    // FF: Task 5 - Helper methods to freeze/unfreeze balance display
    internal void FreezeBalanceDisplay(double balance)
    {
        isFreeSpinsBalanceFrozen = true;
        frozenFreeSpinsBalance = balance;
        UpdateBalanceDisplay();
    }

    internal void UnfreezeBalanceDisplay()
    {
        isFreeSpinsBalanceFrozen = false;
        UpdateBalanceDisplay();
    }

    internal void UpdateWinDisplay(double amount)
    {
        currentWinDisplayValue = amount;
        if (winAmountText) winAmountText.text = FormatAmount(amount);
        if (winAmountTextPortrait) winAmountTextPortrait.text = "WIN " + FormatAmount(amount);

        bool showWinText = amount > 0; // FF: Good Luck while 0 (also during free spins / autospin rounds)

        if (showWinText)
        {
            SetGameObjectActive(goodLuckObject, goodLuckObjectPortrait, false);
            SetGameObjectActive(winTextObject, winTextObjectPortrait, true);
        }
        else
        {
            SetGameObjectActive(goodLuckObject, goodLuckObjectPortrait, true);
            SetGameObjectActive(winTextObject, winTextObjectPortrait, false);
        }
    }

    private void AnimateBalanceUpdate(double newBalance, double startBalance = -1f, float durationOverride = -1f)
    {
        if (balanceTween != null) balanceTween.Kill();
        SetTMPText(balanceText, balanceTextPortrait, "BALANCE : " + FormatAmount(newBalance));
    }

    // FF: Bottom bar win - hold while a win popup is open, otherwise count up
    private void ShowBottomWin(double target)
    {
        // FF: Free spins / autospin - no per-spin count; the total counts up once when all rounds are done
        if (autoPlayEndPending || (gameManager != null && (gameManager.isInFreeSpins || gameManager.isAutoPlaying))) return;

        bool popupBusy = isSpecialWinActive || (gameManager != null && gameManager.IsWaitingForSpecialWin);
        if (popupBusy) { pendingBottomWin = target; return; }
        StartBottomCountUp(target);
    }

    // FF: Autospin finished - count 0 -> session total (after the popup closes if one is open)
    private void ShowAutoPlayTotal()
    {
        double total = autoPlayWinTotal;
        autoPlayWinTotal = 0;
        if (total <= 0) return;

        ResetWinDisplay();
        bool popupBusy = isSpecialWinActive || (gameManager != null && gameManager.IsWaitingForSpecialWin);
        if (popupBusy) pendingBottomWin = total;
        else AnimateWinUpdate(total, bottomWinCountUpDuration);
    }

    internal void ResetAutoPlayWinTotal()
    {
        autoPlayWinTotal = 0;
        autoPlayEndPending = false;
    }

    private void StartBottomCountUp(double target)
    {
        if (winTween != null && winTween.IsActive() && System.Math.Abs(winTweenTarget - target) < 0.001) return; // already counting to it
        AnimateWinUpdate(target, bottomWinCountUpDuration);
    }

    // FF: Called when the win popup closes - start the held count-up
    private void FlushPendingBottomWin()
    {
        if (pendingBottomWin < 0) return;
        double t = pendingBottomWin;
        pendingBottomWin = -1;
        StartBottomCountUp(t);
    }

    // FF: Stop any count-up and set the bottom win to 0
    internal void ResetWinDisplay()
    {
        pendingBottomWin = -1;
        if (winTween != null) { winTween.Kill(); winTween = null; }
        UpdateWinDisplay(0);
    }

    private void AnimateWinUpdate(double targetWin, float duration = 0.8f)
    {
        winTweenTarget = targetWin;
        if (winTween != null)
        {
            winTween.Kill();
            AudioManager.Instance?.StopCountUpLoop();
        }

        if (targetWin <= currentWinDisplayValue || duration <= 0)
        {
            UpdateWinDisplay(targetWin);
            return;
        }

        double startVal = currentWinDisplayValue;
        AudioManager.Instance?.StartCountUpLoop();
        winTween = DOVirtual.Float((float)startVal, (float)targetWin, duration, (val) =>
        {
            UpdateWinDisplay(val);
        }).OnComplete(() =>
        {
            UpdateWinDisplay(targetWin);
            AudioManager.Instance?.StopCountUpLoop();
            AudioManager.Instance?.PlayCountUpEnd();
            winTween = null;
        }).OnKill(() =>
        {
            AudioManager.Instance?.StopCountUpLoop();
        });
    }

    #endregion

    #region Helper Methods

    private string FormatAmount(double amount)
    {
        return amount.ToString("0.00"); // FF: always 2 decimals (0.20, 12.40)
    }

    private void SetBetControlsEnabled(bool enabled)
    {
        SetButtonInteractable(betPlusButton, betPlusButtonPortrait, enabled);
        SetButtonInteractable(betMinusButton, betMinusButtonPortrait, enabled);
    }

    #endregion

    #region Dynamic Game Rules Updates

    private void UpdateGameRulesDynamicTexts()
    {
        if (gameManager.gameConfig == null) return;

        if (totalLineCountText != null)
        {
            totalLineCountText.text = gameManager.gameConfig.paylineCount.ToString();
        }
        if (totalLineCountTextPortrait != null && gameManager != null && gameManager.gameConfig != null)
        {
            totalLineCountTextPortrait.text = gameManager.gameConfig.paylineCount.ToString();
        }

        TMP_Text[] symbolTexts = {
            ruleSymbol0Text, ruleSymbol1Text, ruleSymbol2Text, ruleSymbol3Text,
            ruleSymbol4Text, ruleSymbol5Text, ruleSymbol6Text, ruleSymbol7Text,
            ruleSymbol8Text, ruleSymbol9Text, ruleSymbol10Text
        };

        if (gameManager.gameConfig.symbols != null)
        {
            for (int i = 0; i < symbolTexts.Length; i++)
            {
                if (symbolTexts[i] == null) continue;

                var symbol = gameManager.gameConfig.symbols.Find(s => s.id == i);
                if (symbol != null && symbol.multipliers != null && symbol.multipliers.Count > 0)
                {
                    double originalBetAmount = gameManager.currentBetAmount;
                    string fullText = "";
                    
                    int currentMatch = 5;
                    for (int m = 0; m < symbol.multipliers.Count; m++)
                    {
                        double win = symbol.multipliers[m];
                        string line = $"{currentMatch}   {win.ToString("0.###")}"; // FF: 3 spaces = paytable column gap (BIZ UD Mincho, monospace digits)
                        if (m == 0) fullText = line;
                        else fullText += $"\n{line}";
                        
                        currentMatch--;
                    }
                    
                    symbolTexts[i].text = fullText;
                }
            }
        }
    }

    #endregion

    #region Cleanup

    private void OnDestroy()
    {
        if (balanceTween != null) balanceTween.Kill();
        if (winTween != null) winTween.Kill();
        DOTween.KillAll();
    }

    #endregion

    #region Connection Popup Management

    private void OnExitButtonPressed()
    {
        if (popupManager != null)
        {
            popupManager.ShowExitGamePopup();
        }
        else if (gameManager != null)
        {
            gameManager.ExitGame();
        }
    }

    #endregion

    #region Universal Win Popup

    // FF: Helper to convert numbers/amounts into TMP sprite tags (<sprite=N>)
    public string ToSpriteDigits(string s)
    {
        if (!useSpriteDigits || string.IsNullOrEmpty(s)) return s;
        if (s.Contains("<sprite=")) return s;

        System.Text.StringBuilder sb = new System.Text.StringBuilder(s.Length * 10);
        for (int i = 0; i < s.Length; i++)
        {
            char c = s[i];
            if (c >= '0' && c <= '9')
            {
                sb.Append("<sprite=").Append(c - '0').Append('>');
            }
            else if (c == '.' || c == ',')
            {
                sb.Append("<sprite=10>");
            }
            else
            {
                sb.Append(c);
            }
        }
        return sb.ToString();
    }

    internal void ShowUniversalWinPopup(WinPopupType type, double winAmount, int freeSpinCount = 0, System.Action onTakePressed = null)
    {
        // FF: If a popup is still fading out, finish that close now (runs its callback) before opening a new one
        CompletePopupFades();

        // FF: Deactivate any currently active popup panels first
        if (universalWinPopup) universalWinPopup.SetActive(false);
        if (freeGamesAwardPopup) freeGamesAwardPopup.SetActive(false);
        if (bigWinPopup) bigWinPopup.SetActive(false);

        // FF: Choose panel and text based on win type
        GameObject chosenPopup = null;
        TMP_Text targetAmountText = null;

        switch (type)
        {
            case WinPopupType.FreeSpinTrigger:
                chosenPopup = freeGamesAwardPopup != null ? freeGamesAwardPopup : universalWinPopup;
                break;

            case WinPopupType.BigWin:
                if (bigWinPopup != null)
                {
                    chosenPopup = bigWinPopup;
                    targetAmountText = bigWinAmountText != null ? bigWinAmountText : uwpWinAmountText;
                }
                else
                {
                    chosenPopup = universalWinPopup;
                    targetAmountText = uwpWinAmountText;
                }
                break;

            case WinPopupType.FreeSpinComplete:
            case WinPopupType.RegularWin:
            case WinPopupType.MoneyBagCollect:
            default:
                chosenPopup = universalWinPopup;
                targetAmountText = uwpWinAmountText;
                break;
        }

        if (chosenPopup == null) return;
        currentPopupGO = chosenPopup;
        currentPopupRect = chosenPopup.GetComponent<RectTransform>();
        if (currentPopupRect == null && chosenPopup == universalWinPopup)
        {
            currentPopupRect = universalWinPopupRect;
        }

        currentUniversalWinPopupType = type;
        if (type == WinPopupType.FreeSpinTrigger)
        {
            AudioManager.Instance?.PlayFreeGamesAward();
        }
        else if (type == WinPopupType.FreeSpinComplete)
        {
            AudioManager.Instance?.PlayOutcomeOpen();
        }
        else
        {
            AudioManager.Instance?.PlayWinObjectBg();
        }

        isSpecialWinActive = true;
        universalWinPopupCallback = onTakePressed;

        if (uwpWinTween != null)
        {
            uwpWinTween.Kill();
            uwpWinTween = null;
        }

        if (chosenPopup == universalWinPopup)
        {
            if (uwpCongratulationsTitle) uwpCongratulationsTitle.SetActive(false);
            if (uwpYouWonSubtitle) uwpYouWonSubtitle.SetActive(false);
            if (uwpBigWinTitle) uwpBigWinTitle.SetActive(false);
            if (uwpWinAmountText) uwpWinAmountText.gameObject.SetActive(false);
            if (uwpFreeSpinCountText) uwpFreeSpinCountText.gameObject.SetActive(false);
            if (uwpFreeSpinObject) uwpFreeSpinObject.SetActive(false);

            switch (type)
            {
                case WinPopupType.FreeSpinTrigger:
                    if (uwpCongratulationsTitle) uwpCongratulationsTitle.SetActive(true);
                    if (uwpYouWonSubtitle) uwpYouWonSubtitle.SetActive(true);
                    if (uwpFreeSpinCountText)
                    {
                        uwpFreeSpinCountText.gameObject.SetActive(true);
                        uwpFreeSpinCountText.text = ToSpriteDigits(freeSpinCount.ToString());
                    }
                    if (uwpFreeSpinObject) uwpFreeSpinObject.SetActive(true);
                    break;

                case WinPopupType.RegularWin:
                case WinPopupType.MoneyBagCollect:
                case WinPopupType.FreeSpinComplete:
                    if (uwpCongratulationsTitle) uwpCongratulationsTitle.SetActive(true);
                    if (uwpYouWonSubtitle) uwpYouWonSubtitle.SetActive(true);
                    if (uwpWinAmountText)
                    {
                        uwpWinAmountText.gameObject.SetActive(true);
                        uwpWinAmountText.text = ToSpriteDigits(FormatAmount(winAmount));
                    }
                    break;

                case WinPopupType.BigWin:
                    if (uwpBigWinTitle) uwpBigWinTitle.SetActive(true);
                    if (uwpWinAmountText)
                    {
                        uwpWinAmountText.gameObject.SetActive(true);
                        uwpWinAmountText.text = ToSpriteDigits(FormatAmount(winAmount));
                    }
                    break;
            }
        }
        else if (type == WinPopupType.FreeSpinTrigger)
        {
            // FF: Dedicated FreeSpinPopup
            TMP_Text countText = freeGamesAwardCountText != null ? freeGamesAwardCountText : uwpFreeSpinCountText;
            if (countText != null)
            {
                countText.gameObject.SetActive(true);
                countText.text = ToSpriteDigits(freeSpinCount.ToString());
            }
        }
        else if (type == WinPopupType.BigWin && bigWinPopup != null)
        {
            // FF: Dedicated BigWinPopup
            if (targetAmountText != null)
            {
                targetAmountText.gameObject.SetActive(true);
                targetAmountText.text = ToSpriteDigits(FormatAmount(winAmount));
            }
        }

        // FF: BIG WIN leaves the bottom button as it is (SPIN / autospin STOP) - no TAKE; it closes by itself
        bool isBigWin = type == WinPopupType.BigWin;
        if (!isBigWin) SetSpinStopButtonStates(isSpinningState: false, isInteractable: false);

        // FF: Free games award popup uses START, YOU WIN uses TAKE, BIG WIN uses none
        bool useStart = freeSpinStartButton != null && type == WinPopupType.FreeSpinTrigger;
        bool useTake = !useStart && !isBigWin;
        // FF: TAKE stays locked (dark) while the amount counts up, active when the count finishes (as in the reference)
        bool willCountUp = targetAmountText != null && targetAmountText.gameObject.activeSelf && winAmount > 0;
        SetButtonActive(uwpTakeButton, uwpTakeButtonPortrait, useTake);
        SetButtonInteractable(uwpTakeButton, uwpTakeButtonPortrait, useTake && !willCountUp);
        SetButtonActive(freeSpinStartButton, freeSpinStartButtonPortrait, useStart);
        SetButtonInteractable(freeSpinStartButton, freeSpinStartButtonPortrait, useStart);

        currentPopupGO.SetActive(true);
        RectTransform animRect = currentPopupRect != null ? currentPopupRect : currentPopupGO.GetComponent<RectTransform>();
        if (animRect != null)
        {
            // FF: Fade in (0 -> 1). BIG WIN / YOU WIN also bounce in and keep breathing (measured from the reference)
            animRect.DOKill();
            bool youWin = type == WinPopupType.RegularWin || type == WinPopupType.FreeSpinComplete;
            if (youWin || type == WinPopupType.BigWin) PlayPanelOpenAndBreathe(animRect, youWin);
            else { ResetPanelPos(animRect); animRect.localScale = Vector3.one; }
            CanvasGroup openCg = GetPopupCanvasGroup(currentPopupGO);
            openCg.DOKill();
            openCg.alpha = 0f;
            openCg.DOFade(1f, popupFadeDuration).SetEase(Ease.OutQuad);
            SetPopupDim(true, false); // FF: dim the game behind the panel
        }


        if (targetAmountText != null && targetAmountText.gameObject.activeSelf && winAmount > 0)
        {
            string formatStr = "0.00"; // FF: always 2 decimals

            targetAmountText.text = ToSpriteDigits((0.0).ToString(formatStr));

            float countUpDuration = (type == WinPopupType.BigWin) ? countUpDurationBigWin : countUpDurationNormal;

            // FF: Start win count-up loop
            AudioManager.Instance?.StartCountUpLoop();
            uwpWinTween = DOVirtual.Float(0f, (float)winAmount, countUpDuration, (val) =>
            {
                if (targetAmountText != null)
                {
                    targetAmountText.text = ToSpriteDigits(val.ToString(formatStr));
                }
            }).OnComplete(() =>
            {
                if (targetAmountText != null)
                {
                    targetAmountText.text = ToSpriteDigits(FormatAmount(winAmount));
                }
                AudioManager.Instance?.StopCountUpLoop();
                AudioManager.Instance?.PlayCountUpEnd();
                uwpWinTween = null;
                SetButtonInteractable(uwpTakeButton, uwpTakeButtonPortrait, true); // FF: count finished - TAKE active
            }).OnKill(() =>
            {
                AudioManager.Instance?.StopCountUpLoop();
            });
        }

        if (uwpAutoCloseCoroutine != null) { StopCoroutine(uwpAutoCloseCoroutine); uwpAutoCloseCoroutine = null; }
        // FF: YOU WIN stays until TAKE is pressed; BIG WIN (5 s) and the FREE GAMES popup (3 s) still close by themselves
        bool waitForTake = type == WinPopupType.RegularWin || type == WinPopupType.FreeSpinComplete;
        if (!waitForTake) uwpAutoCloseCoroutine = StartCoroutine(AutoCloseUniversalWinPopup());
    }

    private int GetDecimalPlaces(double amount)
    {
        double rounded = System.Math.Round(amount, 4);
        string str = rounded.ToString(System.Globalization.CultureInfo.InvariantCulture);
        int dotIndex = str.IndexOf('.');
        if (dotIndex < 0) return 0;
        return str.Length - dotIndex - 1;
    }

    [Header("FF: Popup Fade")]
    [SerializeField] private float popupFadeDuration = 0.3f;
    [SerializeField] private CanvasGroup popupDim; // FF: black dim behind the 3 win panels (SlotBG/PopupDim)

    // FF: show/hide the dim behind the panels. instant = no fade (used when the panel is closed at once)
    private void SetPopupDim(bool on, bool instant)
    {
        if (popupDim == null) return;
        popupDim.DOKill();
        if (on)
        {
            popupDim.gameObject.SetActive(true);
            popupDim.alpha = 0f;
            popupDim.DOFade(1f, popupFadeDuration).SetEase(Ease.OutQuad);
        }
        else if (instant)
        {
            popupDim.alpha = 0f;
            popupDim.gameObject.SetActive(false);
        }
        else
        {
            popupDim.DOFade(0f, popupFadeDuration).SetEase(Ease.InQuad)
                .OnComplete(() => { if (popupDim != null) popupDim.gameObject.SetActive(false); });
        }
    }
    [SerializeField] private float countUpDurationNormal = 2.0f; // win amount count-up in YOU WIN
    [SerializeField] private float countUpDurationBigWin = 2.5f; // win amount count-up in BIG WIN
    [Header("FF: Win panel animation (measured from the reference video)")]
    [SerializeField] private float bigWinStartScale = 1.03f;     // BIG WIN opens slightly big...
    [SerializeField] private float bigWinDipScale = 0.955f;      // ...dips below normal...
    [SerializeField] private float bigWinOvershootScale = 1.01f; // ...small bump above normal...
    [SerializeField] private float bigWinOpenTime = 0.6f;        // ...and settles at 1 in this time
    [SerializeField] private float bigWinBreatheCycle = 2f;      // BIG WIN breathing: one full up+down cycle (s)
    [SerializeField] private float youWinStartScale = 1.16f;     // YOU WIN opens at this scale...
    [SerializeField] private float youWinDipScale = 0.94f;       // ...dips below normal...
    [SerializeField] private float youWinOvershootScale = 1.016f;// ...small bump above normal...
    [SerializeField] private float youWinOpenTime = 0.7f;        // ...and settles at 1 in this time
    [SerializeField] private float youWinBreatheCycle = 1.35f;   // YOU WIN breathing + float: one full cycle (s)
    [SerializeField] private float youWinFloatAmount = 25f;      // YOU WIN float: moves this far up and down (panel units)
    [SerializeField] private float panelBreatheScale = 1.04f;    // breathing top scale (1 -> this -> 1)
    [SerializeField] private float panelClosePopScale = 1.07f;   // close: small grow...
    [SerializeField] private float panelClosePopTime = 0.2f;
    [SerializeField] private float panelCloseShrinkTime = 0.35f; // ...then shrink to nothing
    [SerializeField] private RectTransform youWinTitle;            // FF: WinPopup/BGImage/YouWinImage
    [SerializeField] private RectTransform youWinCongrats;         // FF: WinPopup/BGImage/Congra tulationImage
    [SerializeField] private float youWinTitlePulseScale = 1.055f; // YOU WIN text pulses to this (on top of the panel breathing)
    [SerializeField] private float youWinTitleLift = 28f;          // YOU WIN text lifts this far (panel units) at the top of each breath
    [SerializeField] private float youWinCongratsPulseScale = 1.03f; // CONGRATULATIONS small pulse, a quarter cycle behind
    private readonly Dictionary<RectTransform, Vector2> panelBasePos = new Dictionary<RectTransform, Vector2>();

    // FF: Bounce in (start -> dip -> 1), then breathe 1 <-> panelBreatheScale until closed (YOU WIN also floats up/down)
    private void PlayPanelOpenAndBreathe(RectTransform rt, bool youWin)
    {
        ResetPanelPos(rt);
        if (youWin) ResetYouWinTitles();
        Vector2 basePos = rt.anchoredPosition;
        float openTime = youWin ? youWinOpenTime : bigWinOpenTime;
        float cycle = youWin ? youWinBreatheCycle : bigWinBreatheCycle;
        rt.localScale = Vector3.one * (youWin ? youWinStartScale : bigWinStartScale);

        // start -> dip -> small bump -> 1 (YOU WIN holds big for a moment, then drops: InCubic)
        DOTween.Sequence().SetTarget(rt)
            .Append(rt.DOScale(youWin ? youWinDipScale : bigWinDipScale, openTime * 0.3f).SetEase(youWin ? Ease.InCubic : Ease.OutQuad))
            .Append(rt.DOScale(youWin ? youWinOvershootScale : bigWinOvershootScale, openTime * 0.4f).SetEase(Ease.OutSine))
            .Append(rt.DOScale(1f, openTime * 0.3f).SetEase(Ease.InOutSine))
            .OnComplete(() =>
            {
                rt.DOScale(panelBreatheScale, cycle * 0.5f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetTarget(rt);
                if (youWin)
                {
                    StartYouWinTitleAnim(cycle);
                    // Float runs a quarter cycle ahead of the scale (as in the reference): up first, then down to -amount, looping
                    rt.DOAnchorPosY(basePos.y + youWinFloatAmount, cycle * 0.25f).SetEase(Ease.OutSine).SetTarget(rt)
                        .OnComplete(() => rt.DOAnchorPosY(basePos.y - youWinFloatAmount, cycle * 0.5f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetTarget(rt));
                }
            });
    }

    // FF: YOU WIN text pulses and lifts with the breathing; CONGRATULATIONS pulses a quarter cycle later (measured from the reference)
    private void StartYouWinTitleAnim(float cycle)
    {
        float half = cycle * 0.5f;
        if (youWinTitle != null)
        {
            float baseY = youWinTitle.anchoredPosition.y;
            youWinTitle.DOAnchorPosY(baseY + youWinTitleLift, half).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
            youWinTitle.DOScale(youWinTitlePulseScale, half).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetDelay(0.1f);
        }
        if (youWinCongrats != null)
            youWinCongrats.DOScale(youWinCongratsPulseScale, half).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetDelay(cycle * 0.25f);
    }

    // FF: Stop the YOU WIN text animations and put both texts back to their scene position and size
    private void ResetYouWinTitles()
    {
        RectTransform[] titles = { youWinTitle, youWinCongrats };
        foreach (var t in titles)
        {
            if (t == null) continue;
            t.DOKill();
            ResetPanelPos(t);
            t.localScale = Vector3.one;
        }
    }

    // FF: Panel back to its scene position (the YOU WIN float moves it)
    private void ResetPanelPos(RectTransform rt)
    {
        if (rt == null) return;
        if (panelBasePos.TryGetValue(rt, out Vector2 p)) rt.anchoredPosition = p;
        else panelBasePos[rt] = rt.anchoredPosition;
    }

    private CanvasGroup GetPopupCanvasGroup(GameObject popup)
    {
        CanvasGroup cg = popup.GetComponent<CanvasGroup>();
        if (cg == null) cg = popup.AddComponent<CanvasGroup>();
        return cg;
    }

    private void CompletePopupFades()
    {
        GameObject[] popups = { universalWinPopup, freeGamesAwardPopup, bigWinPopup };
        for (int i = 0; i < popups.Length; i++)
        {
            if (popups[i] == null) continue;
            CanvasGroup cg = popups[i].GetComponent<CanvasGroup>();
            if (cg != null) cg.DOKill(true); // complete = true -> runs the close OnComplete
        }
    }

    private IEnumerator AutoCloseUniversalWinPopup()
    {
        yield return new WaitForSeconds(currentUniversalWinPopupType == WinPopupType.FreeSpinTrigger ? freeSpinPopupAutoCloseDelay : uwpAutoCloseDelay);
        uwpAutoCloseCoroutine = null;
        CloseUniversalWinPopup();
    }

    private void OnUniversalWinTakeButtonClicked()
    {
        AudioManager.Instance?.StopWinObjectBg();
        AudioManager.Instance?.StopCountUpLoop();

        // FF: If this was the Free Spins award popup, play Start button SFX; otherwise play Take SFX
        if (currentUniversalWinPopupType == WinPopupType.FreeSpinTrigger)
        {
            AudioManager.Instance?.PlayStartButton();
        }
        else
        {
            AudioManager.Instance?.PlayFFTake();
        }

        CloseUniversalWinPopup();
    }

    // FF: Drop a waiting START (used on disconnect; a resume from the server shows the award popup again)
    internal void ClearFreeSpinStart()
    {
        pendingFreeSpinStart = null;
        SetButtonActive(freeSpinStartButton, freeSpinStartButtonPortrait, false);
    }

    // FF: START button - closes the FREE GAMES popup (if still open) and begins free games
    private void OnFreeSpinStartButtonClicked()
    {
        AudioManager.Instance?.StopWinObjectBg();
        AudioManager.Instance?.StopCountUpLoop();
        AudioManager.Instance?.PlayStartButton();

        System.Action start = pendingFreeSpinStart;
        pendingFreeSpinStart = null;
        SetButtonActive(freeSpinStartButton, freeSpinStartButtonPortrait, false);

        CloseUniversalWinPopup(); // no-op if the award popup already faded out

        if (start != null)
        {
            SetSpinStopButtonStates(isSpinningState: false, isInteractable: false); // SPIN look, interaction off during free games
            start();
        }
    }

    private void CloseUniversalWinPopup()
    {
        GameObject closingGO = (currentPopupGO != null && currentPopupGO.activeSelf) ? currentPopupGO : universalWinPopup;
        if (closingGO == null || !closingGO.activeSelf) return;

        AudioManager.Instance?.StopWinObjectBg();
        AudioManager.Instance?.StopCountUpLoop();

        if (uwpWinTween != null)
        {
            uwpWinTween.Kill();
            uwpWinTween = null;
        }


        if (uwpAutoCloseCoroutine != null)
        {
            StopCoroutine(uwpAutoCloseCoroutine);
            uwpAutoCloseCoroutine = null;
        }

        System.Action callback = universalWinPopupCallback;
        universalWinPopupCallback = null;

        SetButtonInteractable(uwpTakeButton, uwpTakeButtonPortrait, false);

        RectTransform animRect = currentPopupRect != null ? currentPopupRect : (closingGO != null ? closingGO.GetComponent<RectTransform>() : universalWinPopupRect);
        if (animRect != null)
        {
            // FF: Fade out (1 -> 0), then hide. BIG WIN / YOU WIN pop out (small grow, then shrink to nothing) as in the reference
            animRect.DOKill();
            bool popOut = currentUniversalWinPopupType == WinPopupType.BigWin || currentUniversalWinPopupType == WinPopupType.RegularWin || currentUniversalWinPopupType == WinPopupType.FreeSpinComplete;
            float fadeDelay = 0f, fadeTime = popupFadeDuration;
            if (popOut)
            {
                DOTween.Sequence().SetTarget(animRect)
                    .Append(animRect.DOScale(panelClosePopScale, panelClosePopTime).SetEase(Ease.OutQuad))
                    .Append(animRect.DOScale(0f, panelCloseShrinkTime).SetEase(Ease.InQuad));
                fadeDelay = panelClosePopTime;
                fadeTime = panelCloseShrinkTime;
            }
            else animRect.localScale = Vector3.one;
            if (youWinTitle != null) youWinTitle.DOKill();
            if (youWinCongrats != null) youWinCongrats.DOKill();
            CanvasGroup closeCg = GetPopupCanvasGroup(closingGO);
            closeCg.DOKill();
            SetPopupDim(false, false); // FF: fade the dim out together with the panel
            closeCg.DOFade(0f, fadeTime).SetDelay(fadeDelay).SetEase(Ease.InQuad).OnComplete(() =>
            {
                animRect.DOKill();
                animRect.localScale = Vector3.one;
                ResetPanelPos(animRect);
                ResetYouWinTitles();
                if (universalWinPopup) universalWinPopup.SetActive(false);
                if (freeGamesAwardPopup) freeGamesAwardPopup.SetActive(false);
                if (bigWinPopup) bigWinPopup.SetActive(false);
                SetPopupDim(false, true);
                currentPopupGO = null;
                currentPopupRect = null;

                SetButtonActive(uwpTakeButton, uwpTakeButtonPortrait, false);
                if (pendingFreeSpinStart == null) SetButtonActive(freeSpinStartButton, freeSpinStartButtonPortrait, false); // FF: START stays while free games wait for it
                isSpecialWinActive = false;
                EnableControlsAfterWinAnimation();
                FlushPendingBottomWin(); // FF: bottom win counts up after the popup closes

                callback?.Invoke();
            });
        }
        else
        {
            if (universalWinPopup) universalWinPopup.SetActive(false);
            if (freeGamesAwardPopup) freeGamesAwardPopup.SetActive(false);
            if (bigWinPopup) bigWinPopup.SetActive(false);
            SetPopupDim(false, true);
            currentPopupGO = null;
            currentPopupRect = null;

            SetButtonActive(uwpTakeButton, uwpTakeButtonPortrait, false);
            if (pendingFreeSpinStart == null) SetButtonActive(freeSpinStartButton, freeSpinStartButtonPortrait, false); // FF: START stays while free games wait for it
            isSpecialWinActive = false;
            EnableControlsAfterWinAnimation();
            FlushPendingBottomWin(); // FF: bottom win counts up after the popup closes

            callback?.Invoke();
        }
    }

    #endregion

}