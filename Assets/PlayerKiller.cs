using UnityEngine;

// Attach this to a GameObject in your scene (e.g. an empty "Manager" object).
// Press the configured key during Play to destroy all player GameObjects found by component or tag.
public class PlayerKiller : MonoBehaviour
{
    [Tooltip("Key to press to destroy all players (local-only).")]
    public KeyCode killKey = KeyCode.P;

    [Tooltip("If true, finds players by searching for the PlayerController component. If false, finds by tag (playerTag).")]
    public bool findByComponent = true;

    [Tooltip("When findByComponent is false, use this tag to find player GameObjects.")]
    public string playerTag = "Player";

    [Tooltip("If true and Alteruna.Avatar is present, skip destroying the local player's GameObject (IsMe == true).")]
    public bool skipLocalPlayer = false;

    void Update()
    {
        if (Input.GetKeyDown(killKey))
        {
            KillAllPlayers();
        }
    }

    void KillAllPlayers()
    {
        int destroyed = 0;

        if (findByComponent)
        {
            // Find all PlayerController instances and destroy their GameObjects
            var players = FindObjectsOfType<PlayerController>();
            foreach (var pc in players)
            {
                if (skipLocalPlayer)
                {
                    // If Alteruna.Avatar exists on the same object, try to skip local player
                    var avatar = pc.GetComponent<Alteruna.Avatar>();
                    if (avatar != null && avatar.IsMe)
                        continue;
                }

                Destroy(pc.gameObject);
                destroyed++;
            }
        }
        else
        {
            // Find by tag
            var gos = GameObject.FindGameObjectsWithTag(playerTag);
            foreach (var go in gos)
            {
                if (skipLocalPlayer)
                {
                    var avatar = go.GetComponent<Alteruna.Avatar>();
                    if (avatar != null && avatar.IsMe)
                        continue;
                }

                Destroy(go);
                destroyed++;
            }
        }

        Debug.Log($"PlayerKiller: destroyed {destroyed} player objects.");
    }
}
