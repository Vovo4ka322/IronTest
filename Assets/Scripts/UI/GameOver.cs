using UnityEngine;
using UnityEngine.UI;

public class GameOver : MonoBehaviour
{
    [SerializeField] private Image _image;

    private BuildingItem _buildingItem;

    public void Init(BuildingItem buildingItem)
    {
        _buildingItem = buildingItem;
        _buildingItem.OnDead += EndGame;
    }

    private void OnDestroy()
    {
        if (_buildingItem != null)
            _buildingItem.OnDead -= EndGame;
    }

    private void EndGame()
    {
        _image.gameObject.SetActive(true);
        Time.timeScale = 0;
    }
}