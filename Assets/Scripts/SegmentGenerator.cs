using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SegmentGenerator : MonoBehaviour
{
    public GameObject[] segment;
    [SerializeField] int zPos = 270;
    [SerializeField] bool creatingSegment = false;
    [SerializeField] int segmentNum;

    // Update is called once per frame
    void Update()
    {
        if(creatingSegment == false)
        {
            creatingSegment = true;
            StartCoroutine(SegmentGen());
        }
    }

    IEnumerator SegmentGen()
    {
        segmentNum = Random.Range(0, 3);
        //Quaternion.identity 意味着无旋转，新生成的物体朝向完全与世界坐标系对齐
        Instantiate(segment[segmentNum], new Vector3(0, 0, zPos), Quaternion.identity);
        zPos += 270;
        yield return new WaitForSeconds(3);
        creatingSegment = false;
    }
}
