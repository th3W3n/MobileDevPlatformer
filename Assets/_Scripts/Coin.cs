using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField] private int score = 10;

    public void Collect()
    {
        GM.Instance.Score += score;
        GM.Instance.SoundManager.PlaySFX(AudioName.COIN);
        Destroy(gameObject);
    }
}