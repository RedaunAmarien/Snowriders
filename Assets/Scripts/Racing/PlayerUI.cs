using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using Unity.Cinemachine;
using UnityEngine.UIElements;

[RequireComponent(typeof(UIDocument))]
public class PlayerUI : MonoBehaviour
{
    // UI Section
    //public int playerNum;
    public float camRotSpeed;
    public Vector3 camAngle, camOffset, revCamOffset;
    public float camSmoothTime;
    public Canvas canvas;
    //public TextMeshProUGUI lapText, coinText, shotsText, trickText, timeText, lapTimeDisplay, placementText;
    //public GameObject reverseView;
    //public RenderTexture[] reverseViews;
    public Color[] placementColor;
    public System.TimeSpan[] lapTime;
    public System.TimeSpan lapStartTime;
    public bool timerOn, paused;
    VisualElement blueItem, redItem;
    public GameObject pauseMenu, pauseResume, finishGraphic;
    public EventSystem events;
    public StandaloneInputModule inputMod;
    VisualElement itemDisplay;
    public bool isReversed;
    public Camera playerCamera;
    public CinemachineCamera forwardVCam;
    public CinemachineCamera reverseVCam;
    public Sprite[] itemSprite, weaponSprite, placeSprite;
    public bool finished;
    RacerCore racerCore;
    // CourseControl corCon;
    //public Camera reverseCam;

    // UI Toolkit Upgrade
    UIDocument uiDoc;
    VisualElement root;
    Label lapText;
    Label coinText;
    Label shotsText;
    Label trickText;
    Label timeText;
    Label lapTimeDisplay;
    Label placementText;

    void Start()
    {
        uiDoc = GetComponent<UIDocument>();
        root = uiDoc.rootVisualElement;
        lapText = root.Q<Label>("Lap");
        coinText = root.Q<Label>("Coins");
        timeText = root.Q<Label>("Timer");
        placementText = root.Q<Label>("Placement");
        itemDisplay = root.Q<VisualElement>("ItemGroup");
        blueItem = root.Q<VisualElement>("BlueItem");
        redItem = root.Q<VisualElement>("RedItem");
        shotsText = root.Q<Label>("RedItemCount");

        // Find objects.
        racerCore = GetComponent<RacerCore>();
        playerCamera = GameObject.Find("PlayerCam" + racerCore.playerNum).GetComponent<Camera>();
        forwardVCam = GameObject.Find("ForwardVCam" + racerCore.playerNum).GetComponent<CinemachineCamera>();
        forwardVCam.Target.TrackingTarget = transform;
        forwardVCam.Target.LookAtTarget = transform;
        reverseVCam = GameObject.Find("ReverseVCam" + racerCore.playerNum).GetComponent<CinemachineCamera>();
        reverseVCam.Target.TrackingTarget = transform;
        reverseVCam.Target.LookAtTarget = transform;
        events = GameObject.Find("EventSystem").GetComponent<EventSystem>();
        inputMod = GameObject.Find("EventSystem").GetComponent<StandaloneInputModule>();
        lapTime = new System.TimeSpan[racerCore.totalLaps];

        if (GameRam.gameMode == GameMode.Challenge)
            placementText.text = string.Empty;
        if (!GameRam.itemsOn)
            itemDisplay.AddToClassList("hidden");

        //Are these canvas assignments correct??
        canvas.worldCamera = playerCamera.GetComponent<Camera>();
        canvas.planeDistance = .5f;

        switch (racerCore.playerNum)
        {
            case 0:
                playerCamera.cullingMask = ~(1 << LayerMask.NameToLayer("P2Cam") | 1 << LayerMask.NameToLayer("P3Cam") | 1 << LayerMask.NameToLayer("P4Cam"));
                switch (GameRam.playerCount)
                {
                    case 1:
                        playerCamera.rect = new Rect(Vector2.zero, Vector2.one);
                        break;
                    case 2:
                        playerCamera.rect = new Rect(Vector2.zero, new Vector2(.5f, 1));
                        root.style.right = new(new Length(0.5f, LengthUnit.Percent));
                        break;
                    default:
                        playerCamera.rect = new Rect(new Vector2(0, .5f), new Vector2(.5f, .5f));
                        root.style.right = new(new Length(0.5f, LengthUnit.Percent));
                        root.style.bottom = new(new Length(0.5f, LengthUnit.Percent));
                        break;
                }
                break;
            case 1:
                playerCamera.cullingMask = ~(1 << LayerMask.NameToLayer("P1Cam") | 1 << LayerMask.NameToLayer("P3Cam") | 1 << LayerMask.NameToLayer("P4Cam"));
                if (GameRam.playerCount == 2)
                {
                    playerCamera.rect = new Rect(new Vector2(.5f, 0), new Vector2(.5f, 1));
                    root.style.left = new(new Length(0.5f, LengthUnit.Percent));
                }
                else
                {
                    playerCamera.rect = new Rect(new Vector2(.5f, .5f), new Vector2(.5f, .5f));
                    root.style.left = new(new Length(0.5f, LengthUnit.Percent));
                    root.style.bottom = new(new Length(0.5f, LengthUnit.Percent));
                }
                break;
            case 2:
                playerCamera.cullingMask = ~(1 << LayerMask.NameToLayer("P1Cam") | 1 << LayerMask.NameToLayer("P2Cam") | 1 << LayerMask.NameToLayer("P4Cam"));
                playerCamera.rect = new Rect(Vector2.zero, new Vector2(.5f, .5f));
                root.style.right = new(new Length(0.5f, LengthUnit.Percent));
                root.style.top = new(new Length(0.5f, LengthUnit.Percent));
                break;
            case 3:
                playerCamera.cullingMask = ~(1 << LayerMask.NameToLayer("P1Cam") | 1 << LayerMask.NameToLayer("P2Cam") | 1 << LayerMask.NameToLayer("P3Cam"));
                playerCamera.rect = new Rect(new Vector2(.5f, 0), new Vector2(.5f, .5f));
                root.style.left = new(new Length(0.5f, LengthUnit.Percent));
                root.style.top = new(new Length(0.5f, LengthUnit.Percent));
                break;
        }

        // Fix Audio Listeners at some point.
        TrackManager track = GameObject.Find("TrackManager").GetComponent<TrackManager>();
        if (!track.demoMode || racerCore.playerNum == 0)
            playerCamera.GetComponent<AudioListener>().enabled = true;
        finishGraphic.SetActive(false);
        pauseMenu.SetActive(false);
    }

    void Update()
    {
        if (!finished)
        {
            // Update UI texts.
            lapText.text = "Lap " + racerCore.currentLap + "/" + racerCore.totalLaps;
            coinText.text = "<mspace=0.36em>" + racerCore.coins.ToString("N0");
            if (racerCore.place == 1)
            {
                placementText.text = "1<sup>st</sup>";
                placementText.style.fontSize = 200;
                placementText.style.color = placementColor[0];
            }
            if (racerCore.place == 2)
            {
                placementText.text = "2<sup>nd</sup>";
                placementText.style.fontSize = 175;
                placementText.style.color = placementColor[1];
            }
            if (racerCore.place == 3)
            {
                placementText.text = "3<sup>rd</sup>";
                placementText.style.fontSize = 150;
                placementText.style.color = placementColor[2];
            }
            if (racerCore.place == 4)
            {
                placementText.text = "4<sup>th</sup>";
                placementText.style.fontSize = 130;
                placementText.style.color = placementColor[3];
            }
            if (racerCore.weaponAmmo <= 0)
                shotsText.text = string.Empty;
            else
                shotsText.text = racerCore.weaponAmmo.ToString("N0");
            timeText.text = "<mspace=0.36em>" + racerCore.trackManager.printTimer;
        }

        else finishGraphic.SetActive(true);

        // Update collectItem and weapon displays.
        blueItem.style.backgroundImage = new(itemSprite[(int)racerCore.currentItem]);
        redItem.style.backgroundImage = new(weaponSprite[(int)racerCore.currentWeapon]);
    }

    public void ReverseCams()
    {
        isReversed = !isReversed;
        //forwardVCam.GetCinemachineComponent<CinemachineFollow>().m_FollowOffset.z = -forwardVCam.GetCinemachineComponent<CinemachineFollow>().m_FollowOffset.z;
        //reverseVCam.GetCinemachineComponent<CinemachineFollow>().m_FollowOffset.z = -reverseVCam.GetCinemachineComponent<CinemachineFollow>().m_FollowOffset.z;
        //reverseVCam.GetCinemachineComponent<CinemachineRotationComposer>().m_TrackedObjectOffset.z = -reverseVCam.GetCinemachineComponent<CinemachineRotationComposer>().m_TrackedObjectOffset.z;
    }

    public void Pause(int option)
    {
        if (option == 0)
        {
            Time.timeScale = 0;
            // corCon.timerOn = false;
            racerCore.trackManager.timerOn = false;
            paused = true;
            // inputMod.horizontalAxis = (playerNum-1) + " Axis 1";
            // inputMod.verticalAxis = (playerNum-1) + " Axis 2";
            // inputMod.submitButton = (playerNum-1) + " Button 0";
            // inputMod.cancelButton = (playerNum-1) + " Button 1";
            // events.SetSelectedGameObject(pauseResume);
            pauseMenu.SetActive(true);
        }
        else if (option == 1)
        {
            // corCon.timerOn = true;
            racerCore.trackManager.timerOn = true;
            Time.timeScale = 1;
            paused = false;
            pauseMenu.SetActive(false);
        }
        else if (option == 2)
        {
            Time.timeScale = 1;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        else if (option == 3)
        {
            Time.timeScale = 1;
            SceneManager.LoadScene("HubTown");
        }
    }

    //public IEnumerator TrickComplete(int total)
    //{
    //    //TextMeshProUGUI textBox = Instantiate(trickText, new Vector2(0, 0), Quaternion.Euler(0, 0, 0), canvas.gameObject.transform);
    //    //textBox.rectTransform.localPosition = new Vector3(0, 0, 0);
    //    //textBox.rectTransform.localEulerAngles = new Vector3(0, 0, 0);
    //    //textBox.text = string.Format("Trick! +{0}", total);
    //    //yield return new WaitForSeconds(1.5f);
    //    //Destroy(textBox.gameObject);
    //}

    //public void LapTime(int lap)
    //{
    //    //TextMeshProUGUI textBox = Instantiate(lapTimeDisplay, new Vector3(0, 0, 0), Quaternion.Euler(0, 0, 0), timeText.gameObject.transform);
    //    textBox.rectTransform.anchoredPosition3D = new Vector3(0, -50 * lap, 0);
    //    textBox.rectTransform.localEulerAngles = new Vector3(0, 0, 0);
    //    System.TimeSpan newLapTime = racerCore.trackManager.totalTime;
    //    if (lap == 1)
    //    {
    //        lapTime[lap - 1] = newLapTime;
    //    }
    //    else
    //    {
    //        lapTime[lap - 1] = newLapTime - lapStartTime;
    //    }
    //    textBox.text = string.Format("{0:d2}:{1:d2}.{2:d2} Lap {3}", lapTime[lap - 1].Minutes, lapTime[lap - 1].Seconds, lapTime[lap - 1].Milliseconds / 10, lap);
    //    lapStartTime = newLapTime;
    //}
}
