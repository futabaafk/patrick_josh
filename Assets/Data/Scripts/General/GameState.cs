using UnityEngine;

public class GameState : MonoBehaviour
{
    public static GameState Instance {get; private set;} // С помощью GameState.Instance мы можем сохранять переменные между сценами
                                                         // {get; private set;} дает дам разрешение на GameState.Instance.(переменные/методы) и запрещает изменять его
                                                                                                                                        // тоесть GameState.Instance = ... нельзя

    public bool playerCanMove = true;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Bootstrap()
    {
        if (Instance == null)
        {
            new GameObject("GameState").AddComponent<GameState>();
        }
    }
    //Bootstrap создает GameState, в случае его отсутсвии в сцене

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    // В Awake() проверяем, есть ли в сцене GameState, если есть, то удаляем его копию, оставляя GameState с прошлой сцены
}
