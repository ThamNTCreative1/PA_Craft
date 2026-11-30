
using UnityEngine;

[CreateAssetMenu(menuName = "Steal An Egg/Base Config", fileName = "BaseConfig")]
public sealed class BaseConfig : ScriptableObject
{
    [SerializeField] private int id;
    [SerializeField, Min(0)] private long price;
    [SerializeField, Min(1)] private int adsToUpgrade = 3;
    [SerializeField, Min(1)] private int petCapacity = 5;
    [SerializeField] private Mesh fenceMesh;
    [SerializeField] private Material fenceMaterial;

    public int Id => id;
    public long Price => price;
    public int AdsToUpgrade => Mathf.Max(1, adsToUpgrade);
    public int PetCapacity => petCapacity;
    public Mesh FenceMesh => fenceMesh;
    public Material FenceMaterial => fenceMaterial;
}
