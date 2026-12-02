using System;
using UnityEngine;
using UnityEngine.Video;

// Plays this VideoPlayer's movie from Assets/StreamingAssets by URL instead of an imported VideoClip.
// WebGL cannot play imported VideoClips (only URLs), and the StreamingAssets path is only known at run time,
// so it is set here, before Adventure Creator's "Engine: Play movie" action calls Play(). Works on Windows too.
// (Rev-2026-12-01 #OKI-WEB1, see Noir Storm repo: Marketing/Itch.io Pages/Oki & El Disco Dorado/Web Build Notes.md)
[RequireComponent(typeof(VideoPlayer))]
public class StreamingAssetsVideo : MonoBehaviour
{
    [Tooltip("File name inside Assets/StreamingAssets, e.g. Voyager Golden Record.mp4")]
    public string fileName;

    void Awake()
    {
        var player = GetComponent<VideoPlayer>();
        player.source = VideoSource.Url;
#if UNITY_WEBGL && !UNITY_EDITOR
        // On WebGL the path is an http(s) URL: escape spaces and other characters in the file name.
        player.url = Application.streamingAssetsPath + "/" + Uri.EscapeDataString(fileName);
#else
        player.url = System.IO.Path.Combine(Application.streamingAssetsPath, fileName);
#endif
        // If the movie cannot load (missing file, network, codec), let Adventure Creator's "Engine: Play movie"
        // treat it as skipped instead of waiting on a black screen forever: an empty skip key is its "skipped" signal.
        // (Rev-2026-12-01 #OKI-AUDIT #H2)
        player.errorReceived += (source, message) =>
        {
            Debug.LogWarning("Video failed, skipping it: " + fileName + " (" + message + ")");
            if (AC.KickStarter.playerInput != null) AC.KickStarter.playerInput.skipMovieKey = string.Empty;
        };
    }
}
