using UnityEngine;

public enum RoadObstacleType
{
    Cone,
    Rock,
    OilSpill
}

public class RoadObstacle : MonoBehaviour
{
    public RoadObstacleType obstacleType;
    public float oilDuration = 2.75f;
    public float oilSpeedMultiplier = 0.55f;
    public float oilControlMultiplier = 0.45f;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (obstacleType != RoadObstacleType.OilSpill)
        {
            return;
        }

        CarController car = other.GetComponentInParent<CarController>();
        if (car != null)
        {
            car.ApplyOilEffect(oilDuration, oilSpeedMultiplier, oilControlMultiplier);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        CarController car = collision.collider.GetComponentInParent<CarController>();
        if (car == null)
        {
            return;
        }

        car.HitObstacle(obstacleType == RoadObstacleType.Rock ? 0.25f : 0.55f);
    }
}
