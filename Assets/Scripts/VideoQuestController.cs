using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;
using TMPro;

public class VideoQuestController : MonoBehaviour
{
    [Header("Videos (Archivos en Assets/StreamingAssets)")]
    public VideoPlayer videoPlayer;
    public string[] videoFileNames = new string[] { "VideoEnero.mp4" };
    public bool allowSkipWithSpace = true;
    public bool muteInWebGL = false;

    [Header("Start Prompt UI")]
    public GameObject startPromptPanel;
    public TMP_Text startPromptText;

    [Header("Reward UI")]
    public GameObject rewardPanel;
    public TMP_Text rewardMessageText;
    public Button returnToMapButton;

    [Header("Map Scene Transition")]
    public string mapSceneName = "mapa";
    public string pieceId = "Piece_InformativeVideos";

    private int currentVideoIndex = 0;
    private bool videoStarted = false;
    private bool questCompleted = false;

    private void Start()
    {
        if (rewardPanel != null)
        {
            rewardPanel.SetActive(false);
        }

        if (returnToMapButton != null)
        {
            returnToMapButton.onClick.AddListener(ReturnToMap);
        }

        if (startPromptText != null)
        {
            startPromptText.text = "Presiona ENTER para iniciar el video";
        }

        if (startPromptPanel != null)
        {
            startPromptPanel.SetActive(true);
        }

        if (videoPlayer != null)
        {
            videoPlayer.source = VideoSource.Url;
            videoPlayer.playOnAwake = false;
            videoPlayer.isLooping = false;
            videoPlayer.SetDirectAudioMute(0, muteInWebGL);
            videoPlayer.loopPointReached += OnVideoFinished;
            videoPlayer.prepareCompleted += OnVideoPrepared;
        }
    }

    private void Update()
    {
        if (questCompleted) return;

        if (!videoStarted)
        {
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetMouseButtonDown(0))
            {
                videoStarted = true;

                if (startPromptPanel != null)
                {
                    startPromptPanel.SetActive(false);
                }

                if (videoFileNames != null && videoFileNames.Length > 0 && videoPlayer != null)
                {
                    PlayVideoAtIndex(0);
                }
                else
                {
                    CompleteQuest();
                }
            }
            return;
        }

        if (videoPlayer != null && !videoPlayer.isPlaying && Input.GetMouseButtonDown(0))
        {
            videoPlayer.Play();
        }

        if (allowSkipWithSpace && Input.GetKeyDown(KeyCode.Space))
        {
            AdvanceToNextOrComplete();
        }
    }

    private void PlayVideoAtIndex(int index)
    {
        currentVideoIndex = index;
        string fileName = videoFileNames[currentVideoIndex];
        string path = Path.Combine(Application.streamingAssetsPath, fileName);

        videoPlayer.Stop();
        videoPlayer.url = path;
        videoPlayer.Prepare();
    }

    private void OnVideoPrepared(VideoPlayer vp)
    {
        if (!questCompleted && vp != null)
        {
            vp.SetDirectAudioMute(0, muteInWebGL);
            vp.Play();
        }
    }

    private void OnVideoFinished(VideoPlayer vp)
    {
        if (questCompleted) return;
        AdvanceToNextOrComplete();
    }

    private void AdvanceToNextOrComplete()
    {
        int nextIndex = currentVideoIndex + 1;

        if (videoFileNames != null && nextIndex < videoFileNames.Length)
        {
            PlayVideoAtIndex(nextIndex);
        }
        else
        {
            CompleteQuest();
        }
    }

    private void CompleteQuest()
    {
        questCompleted = true;

        if (videoPlayer != null && videoPlayer.isPlaying)
        {
            videoPlayer.Stop();
        }

        if (rewardPanel != null)
        {
            rewardPanel.SetActive(true);
        }

        if (rewardMessageText != null)
        {
            rewardMessageText.text = "¡Completaste los videos informativos! Recibiste tu recompensa para el Año Viejo.";
        }
    }

    public void ReturnToMap()
    {
        if (GameProgressManager.Instance != null)
        {
            GameProgressManager.Instance.CollectPiece(pieceId);
        }

        if (!string.IsNullOrEmpty(mapSceneName))
        {
            SceneManager.LoadScene(mapSceneName);
        }
    }

    private void OnDestroy()
    {
        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached -= OnVideoFinished;
            videoPlayer.prepareCompleted -= OnVideoPrepared;
        }
    }
}