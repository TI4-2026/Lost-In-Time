using UnityEngine;

public class Collectible : PlayerCollisionObject, ICollectible, ITimeAffectable
{
    public int id;
    public float speedGyro = 100f;
    private bool isCollected;
    public float timeMultiplier { get; set; } = 1f;

    public int area;

    void Update()
    {
        transform.Rotate(0f, 0f, speedGyro * Time.deltaTime * timeMultiplier);
    }

    public void Collect(GameObject player)
    {
        if (isCollected)
            return;

        CollectibleManager.RegisterCollectible(id, area);

        gameObject.SetActive(false);
    }

    public void SetCollected(bool value)
    {
        isCollected = value;
        gameObject.SetActive(!value);
    }

    public override void OnPlayerCollisionEnter(GameObject player)
    {
        Collect(player);
    }

    protected override void OnPlayerTriggerEnter(GameObject player)
    {
        Collect(player);
    }
}