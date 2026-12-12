using UnityEngine;
using UnityEngine.UI;

public class BossHealth : MonoBehaviour
{
    private const int HITS_PER_SEGMENT = 6;
    private const int TOTAL_HITS = 18;


private int currentHitsTaken = 0;

    [Header("UI Bileþenleri")]
    public Image[] heartImages;
    public Sprite doluKalpSprite;
    public Sprite yariDoluKalpSprite;
    public Sprite bosKalpSprite;

    [Header("Baðlantýlar")]
    public DragonAI dragonAI;

    void Start()
    {
        currentHitsTaken = 0;

        if (dragonAI == null)
            dragonAI = GetComponent<DragonAI>();

        GuncelleCanUI();
    }

    public void TakeDamage()
    {
        if (currentHitsTaken >= TOTAL_HITS) return;

        currentHitsTaken++;

        if (dragonAI != null)
            dragonAI.TakeHit();

        GuncelleCanUI();

        if (currentHitsTaken >= TOTAL_HITS)
            Die();
    }

    void GuncelleCanUI()
    {
        int totalHearts = heartImages.Length;

        for (int i = 0; i < totalHearts; i++)
        {
            int minHit = i * HITS_PER_SEGMENT;
            int maxHit = (i + 1) * HITS_PER_SEGMENT - 1;

            if (currentHitsTaken <= minHit)
                heartImages[i].sprite = doluKalpSprite;
            else if (currentHitsTaken > maxHit)
                heartImages[i].sprite = bosKalpSprite;
            else
                heartImages[i].sprite = yariDoluKalpSprite;
        }
    }

    void Die()
    {
        currentHitsTaken = TOTAL_HITS;

        GuncelleCanUI();

        if (dragonAI != null)
            dragonAI.Die();

        // --- ÖNEMLÝ: Boss öldüðünde GameManager'a haber gider ---
        GameManagerLevel2.instance.EnemyKilled();

        enabled = false;
    }

}
