using System;
using UnityEngine;
using UnityEngine.UI;

public class BuildingHealthViewer : MonoBehaviour
{
    [SerializeField] private Image _image;
    [SerializeField] private BuildingItem _buildingItem;
    
    private void Start() => _buildingItem.Health.OnChanged += Show;

    private void OnDestroy() => _buildingItem.Health.OnChanged -= Show;

    private void Show(int value) => _image.fillAmount = Mathf.InverseLerp(0, _buildingItem.Config.HealthValue, value);
}
