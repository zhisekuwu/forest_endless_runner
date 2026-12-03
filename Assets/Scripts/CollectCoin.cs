using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollectCoin : MonoBehaviour
{
    [SerializeField] AudioSource coinFX;
    // Update is called once per frame
    void OnTriggerEnter(Collider other)
    {
        coinFX.Play();
        MasterInfo.coinCount++;
        this.gameObject.SetActive(false);
    }
}
