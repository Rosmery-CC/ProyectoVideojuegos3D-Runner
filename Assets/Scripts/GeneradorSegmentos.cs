using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GeneradorSegmentos : MonoBehaviour
{
    public GameObject segmentMap01;
    public GameObject segmentMap02;
    public GameObject segmentMap03;
    public GameObject segmentMap04;
    public GameObject segmentMap05;
    public GameObject segmentMap06;
    public GameObject segmentMap07;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(SegmentGen());
        
    }

    IEnumerator SegmentGen()
    {
        yield return new WaitForSeconds(12);
        segmentMap02.SetActive(true);
        yield return new WaitForSeconds(12);
        segmentMap03.SetActive(true);
        yield return new WaitForSeconds(12);
        segmentMap04.SetActive(true);


    
        
    }


}
