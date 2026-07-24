using UnityEngine;
using System.Collections;
public class Spawner : MonoBehaviour
{
    public Birdy BirdScript;
    public GameObject Borular;
    public float height;
public void Start(){
    StartCoroutine(SpawnObject());
}
    public IEnumerator SpawnObject(){
        while(!BirdScript.isDead){
            Instantiate(Borular, new Vector3(3, Random.Range(-height,height), 0), Quaternion.identity);
            yield return new WaitForSeconds(3f);

        }
    }
    

}
