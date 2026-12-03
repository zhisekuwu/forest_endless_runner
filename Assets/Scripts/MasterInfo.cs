using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;

public class MasterInfo : MonoBehaviour
{
    public static int coinCount = 0;
    [SerializeField] GameObject coinDisplay;
    public static int distanceRun;
    [SerializeField] int internalDistance;
    [SerializeField] GameObject runDisplay;

    [Header("Progress Bars")]
    [SerializeField] RectTransform runSide;
    [SerializeField] RectTransform runBack;
    [SerializeField] RectTransform coinSide;
    [SerializeField] RectTransform coinBack;
    [SerializeField] float runFullDistance = 100f;
    [SerializeField] float coinFullCount = 30f;
    [SerializeField] float fillSpeed = 120f;

    float runMinWidth;
    float coinMinWidth;

    void Awake()
    {
        // 静态字段会跨场景加载保留，进入本场景时需要重置，否则第二次游玩仍是上一轮数据
        coinCount = 0;
        distanceRun = 0;

        if (runSide == null) runSide = FindRect("RunSide");
        if (runBack == null) runBack = FindRect("RunBack");
        if (coinSide == null) coinSide = FindRect("CoinSide");
        if (coinBack == null) coinBack = FindRect("CoinBack");
        runMinWidth = MinWidth(runSide, runBack);
        coinMinWidth = MinWidth(coinSide, coinBack);
    }

    // Update is called once per frame
    void Update()
    {
        internalDistance = distanceRun;
        coinDisplay.GetComponent<Text>().text = "金币数: " + coinCount;
        runDisplay.GetComponent<Text>().text = "里程数: " + distanceRun;

        UpdateBar(runSide, runBack, runMinWidth, distanceRun / Mathf.Max(1f, runFullDistance));
        UpdateBar(coinSide, coinBack, coinMinWidth, coinCount / Mathf.Max(1f, coinFullCount));
    }

    static RectTransform FindRect(string name)
    {
        GameObject target = GameObject.Find(name);
        return target != null ? target.GetComponent<RectTransform>() : null;
    }

    static float MinWidth(RectTransform side, RectTransform back)
    {
        if (side == null) return 0f;
        float maxWidth = back != null ? back.rect.width : side.sizeDelta.x;
        return Mathf.Min(side.sizeDelta.x, maxWidth);
    }

    void UpdateBar(RectTransform side, RectTransform back, float minWidth, float progress)
    {
        if (side == null || back == null) return;

        float maxWidth = back.rect.width;
        minWidth = Mathf.Min(minWidth, maxWidth);
        float target = Mathf.Lerp(minWidth, maxWidth, Mathf.Clamp01(progress));
        float current = side.sizeDelta.x;
        float width = Mathf.Clamp(Mathf.MoveTowards(current, target, fillSpeed * Time.deltaTime), minWidth, maxWidth);
        float delta = width - current;
        if (Mathf.Abs(delta) < 0.001f) return;

        Vector2 size = side.sizeDelta;
        size.x = width;
        side.sizeDelta = size;
        Vector2 position = side.anchoredPosition;
        position.x += side.pivot.x * delta;
        side.anchoredPosition = position;
    }
}
