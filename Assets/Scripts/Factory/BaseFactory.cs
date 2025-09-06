using UnityEngine;

public class BaseFactory : MonoBehaviour
{
    private BuildingItem _buildingItem;

    public void Init(BuildingItem buildingItem) => _buildingItem = buildingItem;

    public BuildingItem Create(Transform transform)
    {
        BuildingItem buildingItem = Instantiate(_buildingItem);
        buildingItem.transform.position = transform.position;
        buildingItem.gameObject.layer = 7;
        buildingItem.Init();
        
        return buildingItem;
    }
}
