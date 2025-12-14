using UnityEngine;

public class RoomTrigger : MonoBehaviour
{
    [Header("Dados da Sala")]
    public string roomName;      // Ex: "Cozinha"
    public Vector2 mapCoordinates; // Ex: X=100, Y=-50 (Posição no Canvas)

    // Esta função será conectada ao evento do Vuforia
    public void OnTracked()
    {
        if (MapHUDManager.Instance != null)
        {
            MapHUDManager.Instance.SetLocation(mapCoordinates, roomName);
        }
    }
}
 