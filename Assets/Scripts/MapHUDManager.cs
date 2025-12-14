using UnityEngine;

public class MapHUDManager : MonoBehaviour
{
    public static MapHUDManager Instance; // Singleton para acesso global

    [Header("Referências da UI")]
    public RectTransform playerCursor; // O ícone "Você está aqui"

    [Header("Configurações de Movimento")]
    public float smoothSpeed = 5f; // Velocidade da animação (Lerp)

    private Vector2 targetPosition; // Onde o cursor DEVERIA estar

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (playerCursor != null)
            targetPosition = playerCursor.anchoredPosition;
    }

    // Update is called once per frame
    void Update()
    {
        if (playerCursor != null)
        {
            playerCursor.anchoredPosition = Vector2.Lerp(
                playerCursor.anchoredPosition,
                targetPosition,
                Time.deltaTime * smoothSpeed
            );
        }
    }

    public void SetLocation(Vector2 newCoordinates, string roomName)
    {
        targetPosition = newCoordinates;
    }
}
