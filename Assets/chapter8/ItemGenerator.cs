using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemGenerator : MonoBehaviour
{
    public GameObject applePrefab;
    public GameObject bombPrefab;

    [Header("難度參數（可由 GameDirector 呼叫 SetParameter 覆寫）")]
    public float span = 0.55f;
    public int ratio = 4;        // 1~10 之間 <= ratio 為炸彈（4 代表 40%）
    public float speed = -0.055f; // 負值代表往下掉，絕對值越大掉越快

    private float delta = 0f;

    public void SetParameter(float span, float speed, int ratio)
    {
        this.span = span;
        this.speed = speed;
        this.ratio = ratio;
    }

    void Update()
    {
        this.delta += Time.deltaTime;
        if (this.delta > this.span)
        {
            this.delta = 0f;

            if (applePrefab == null || bombPrefab == null)
            {
                Debug.LogWarning("請先在 Inspector 指派 applePrefab 與 bombPrefab！");
                return;
            }

            int dice = Random.Range(1, 11);
            GameObject prefabToSpawn = (dice <= this.ratio) ? bombPrefab : applePrefab;
            GameObject item = Instantiate(prefabToSpawn);

            float x = Random.Range(-1, 2);
            float z = Random.Range(-1, 2);
            item.transform.position = new Vector3(x, 4f, z);

            ItemController controller = item.GetComponent<ItemController>();
            if (controller != null)
            {
                controller.dropSpeed = this.speed;
            }
        }
    }
}