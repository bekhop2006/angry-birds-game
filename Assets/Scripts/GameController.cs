using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    public SlingShooter SlingShooter;
    public TrailController TrailController;
    public CameraFollow CameraFollow;
    public List<Bird> Birds;
    public List<Enemy> Enemies;
    private Bird _shotBird;
    public BoxCollider2D TapCollider;
    public string levelName;
    [SerializeField] private GameObject _panel;
    [SerializeField] private Text _statusInfo;

    private bool _isGameEnded = false;
    private bool _isSceneActive = true;

    void Start()
    {
        EnsureCameraFollow();
        EnsureMusicManager();
        EnsureLevelEscapeInput();
        EnsureSkyController();

        for (int i = 0; i < Birds.Count; i++)
        {
            Birds[i].OnBirdDestroyed += ChangeBird;
            Birds[i].OnBirdShot += AssignTrail;
        }

        for (int i = 0; i < Enemies.Count; i++)
        {
            Enemies[i].OnEnemyDestroyed += CheckGameEnd;
        }

        TapCollider.enabled = false;
        SlingShooter.InitiateBird(Birds[0]);
        _shotBird = Birds[0];

    }

    /// <summary>Adds sky theme handling for gameplay scenes.</summary>
    private void EnsureSkyController()
    {
        if (FindAnyObjectByType<SkyController>() != null) return;

        GameObject skyObject = new GameObject("SkyController");
        skyObject.AddComponent<SkyController>();
    }

    /// <summary>Adds Escape-to-menu handling for gameplay scenes.</summary>
    private void EnsureLevelEscapeInput()
    {
        if (GetComponent<LevelEscapeInput>() == null)
            gameObject.AddComponent<LevelEscapeInput>();
    }

    /// <summary>Creates a persistent music manager if the scene does not already have one.</summary>
    private void EnsureMusicManager()
    {
        if (MusicManager.Instance != null) return;

        GameObject musicObject = new GameObject("MusicManager");
        musicObject.AddComponent<MusicManager>();
    }

    /// <summary>Attaches camera follow to Main Camera if it is not already set up in the scene.</summary>
    private void EnsureCameraFollow()
    {
        if (CameraFollow != null) return;

        Camera cam = Camera.main;
        if (cam == null) return;

        CameraFollow = cam.GetComponent<CameraFollow>();
        if (CameraFollow == null)
            CameraFollow = cam.gameObject.AddComponent<CameraFollow>();
    }

    void OnDisable()
    {
        _isSceneActive = false;

        for (int i = 0; i < Birds.Count; i++)
        {
            if (Birds[i] != null)
                Birds[i].OnBirdDestroyed -= ChangeBird;
        }
    }

    public void ChangeBird()
    {
        if (!_isSceneActive || SlingShooter == null || !SlingShooter.isActiveAndEnabled)
            return;

        if (CameraFollow != null)
            CameraFollow.ResetPosition();

        TapCollider.enabled = false;

        if (_isGameEnded)
        {
            _statusInfo.text = "You Win!";
            _panel.gameObject.SetActive(true);
        }

        Birds.RemoveAt(0);

        //Check if there's any enemy left and bird
        if (Birds.Count == 0 && Enemies.Count > 0)
        {
            _statusInfo.text = "You Lose!";
            _panel.gameObject.SetActive(true);
        }

        if (Birds.Count > 0)
        {
            SlingShooter.InitiateBird(Birds[0]);
            _shotBird = Birds[0];
        }
        else
        {
            _isGameEnded = true;
            
        }
    }

    public void CheckGameEnd(GameObject destroyedEnemy)
    {
        for (int i = 0; i < Enemies.Count; i++)
        {
            if (Enemies[i].gameObject == destroyedEnemy)
            {
                Enemies.RemoveAt(i);
                break;
            }
        }

        if (Enemies.Count == 0)
        {
            _isGameEnded = true;
        }
    }

    public void AssignTrail(Bird bird)
    {
        TrailController.SetBird(bird);
        StartCoroutine(TrailController.SpawnTrail());
        TapCollider.enabled = true;

        if (CameraFollow != null)
            CameraFollow.Follow(bird.transform);
    }

    void OnMouseUp()
    {
        if (_shotBird != null)
        {
            _shotBird.OnTap();
        }
    }
}
