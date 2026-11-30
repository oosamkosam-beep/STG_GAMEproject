using UnityEngine;
using System.Collections;

public class Cphone : MonoBehaviour
{
    private RoadObject2D roadObject;
    [Header("弾")]
    [SerializeField] private GameObject bullet_Prefab;

    [Header("アイテム")]
    [SerializeField] private GameObject pointitem_Prefab;
    [SerializeField] private GameObject pointitem_homing_Prefab;

    [Header("撃破エフェクト")]
    [SerializeField] private GameObject Destroy_Enemy_Prefab;

    [Header("移動")]
    private float Speed = 0.2f;

    private int Life = 600;
	private const float BULLET_Z = 0f;

    private void Awake()
    {
        roadObject = GetComponent<RoadObject2D>();
    }

    private void Start()
    {
        StartCoroutine(ShotBullets());
    }

    private void Update()
    {
		roadObject.MoveDepth(RoadSpace2D.Autospeed+Speed);
        if (CUtility.IsOut(transform.position))
        {
            Destroy(gameObject);
        }
    }

	IEnumerator ShotBullets()
	{
		yield return new WaitForSeconds(2.0f);

		Transform child = transform.Find("eye");
		if (child != null)
		{
			child.localPosition = new Vector3(0, 0, -0.1f);
		}

		for (int burst = 0; burst < 4; burst++)
		{
			// セット開始時にプレイヤーの方向を1回だけ取得
			Vector3 playerPos = GameObject.FindGameObjectWithTag("Player").transform.position;

			Vector3 targetPos = transform.position;
			targetPos.y += 1.5f;
			targetPos.z = BULLET_Z;

			Vector3 dir = playerPos - targetPos;
			float angle = Mathf.Atan2(dir.y, dir.x);

			// 6発発射
			for (int i = 0; i < 6; i++)
			{
				// 発射ごとに発射位置を更新
				Vector3 shotPos = transform.position;
				shotPos.y += 1.5f;
				shotPos.z = BULLET_Z;

				GameObject bullet = Instantiate(bullet_Prefab, shotPos, Quaternion.identity);
				bullet.GetComponent<CBullet>().SetParam(6.0f, angle);

				for (int f = 0; f < 15; f++) yield return null;
			}
			for (int f = 0; f < 30; f++) yield return null;
		}
	}


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("Shot"))
            return;

        int power = 0;

        var normalShot =
            collision.GetComponent<CShot>();
        var homingShot =
            collision.GetComponent<CShot_homing>();
        var lazerShot =
            collision.GetComponent<CShot_lazer_trigger>();


        if (normalShot != null)
            power = normalShot.ShotPower;
        if (homingShot != null)
            power = homingShot.ShotPower;
        if (lazerShot != null)
            power = lazerShot.ShotPower;


        Life -= power;
        if (Life <= 0)
        {
            DestroyEnemy();
        }
        GameData.score += 10;
        GameData.stage2_total_score += 10;
        GameData.stage2_hitpoint_score += 10;

        Destroy(collision.gameObject);
    }


    private void DestroyEnemy()
    {
        GameData.score += 100;
        GameData.stage2_total_score += 100;
        GameData.stage2_destroy_score += 100;

        Instantiate(
            Destroy_Enemy_Prefab,
            transform.position,
            Quaternion.identity
        );

        float baseAngle =
            -90f * Mathf.Deg2Rad;

        float[] angleOffsets =
        {
            180f * Mathf.Deg2Rad
        };

        foreach (float offset in angleOffsets)
        {
            float angle =
                baseAngle + offset;
            GameObject pointitem =
                Instantiate(
                    pointitem_Prefab,
                    transform.position,
                    Quaternion.identity
                );
            pointitem
                .GetComponent<Cpointitem>()
                .SetParam(angle);
        }


        float[] angleOffsets_homing =
        {
            10f * Mathf.Deg2Rad,
            -120f * Mathf.Deg2Rad
        };
        foreach (float offset in angleOffsets_homing)
        {
            float angle =
                baseAngle + offset;
            GameObject pointitem_homing =
                Instantiate(
                    pointitem_homing_Prefab,
                    transform.position,
                    Quaternion.identity
                );
            pointitem_homing
                .GetComponent<Cpointitem_homing>()
                .SetParam(angle);
        }
        Destroy(gameObject);
    }
}
