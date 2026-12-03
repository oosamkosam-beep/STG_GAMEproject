using UnityEngine;
using UnityEngine.Video;

public class VideoFrameSync : MonoBehaviour
{
    [SerializeField] private VideoPlayer[] videoPlayers;

    private bool[] prepared;
    private VideoPlayer.EventHandler[] prepareHandlers;

    public long GameTimeframe
    {
        get
        {
            if (prepared == null ||
                prepared.Length == 0 ||
                videoPlayers == null ||
                videoPlayers.Length == 0 ||
                videoPlayers[0] == null ||
                !prepared[0])
            {
                return -1;
            }

            return videoPlayers[0].frame;
        }
    }

    private void Awake()
    {
        prepared = new bool[videoPlayers.Length];
        prepareHandlers = new VideoPlayer.EventHandler[videoPlayers.Length];
    }

    private void Start()
    {
        if (videoPlayers == null)
            return;

        for (int i = 0; i < videoPlayers.Length; i++)
        {
            VideoPlayer player = videoPlayers[i];

            if (player == null)
                continue;

            player.timeReference = VideoTimeReference.ExternalTime;

            int index = i;
            prepareHandlers[index] = _ => OnPrepared(index);

            player.prepareCompleted += prepareHandlers[index];
            player.Prepare();
        }
    }

    private void OnPrepared(int index)
    {
        if (videoPlayers == null ||
            index < 0 ||
            index >= videoPlayers.Length ||
            videoPlayers[index] == null)
        {
            return;
        }
        prepared[index] = true;
    }

    private void Update()
    {
        if (CGameManager.Instance == null ||
            videoPlayers == null ||
            prepared == null)
        {
            return;
        }

        double gameTime = CGameManager.Instance.GameTime;

        for (int i = 0; i < videoPlayers.Length; i++)
        {
            VideoPlayer player = videoPlayers[i];

			if (player == null || i >= prepared.Length || !prepared[i] || !player.isActiveAndEnabled)
			{
				continue;
			}

            if (CGameManager.Instance.isPaused)
            {
                if (player.isPlaying)
                    player.Pause();
                continue;
            }

            if (player.length > 0 && gameTime >= player.length)
            {
                player.Pause();
                continue;
            }

            player.externalReferenceTime = gameTime;

            if (!player.isPlaying)
                player.Play();
        }
    }

    public long GetGameTimeframe(int index)
    {
        if (videoPlayers == null ||
            prepared == null ||
            index < 0 ||
            index >= videoPlayers.Length ||
            index >= prepared.Length ||
            videoPlayers[index] == null ||
            !prepared[index])
        {
            return -1;
        }

        return videoPlayers[index].frame;
    }

    private void OnDestroy()
    {
        if (videoPlayers == null ||
            prepareHandlers == null)
        {
            return;
        }

        for (int i = 0; i < videoPlayers.Length; i++)
        {
            if (videoPlayers[i] != null &&
                i < prepareHandlers.Length &&
                prepareHandlers[i] != null)
            {
                videoPlayers[i].prepareCompleted -= prepareHandlers[i];
            }
        }
    }
}
