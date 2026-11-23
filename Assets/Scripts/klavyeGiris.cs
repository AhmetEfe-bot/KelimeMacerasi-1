using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class klavyeGiris : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
void Update()
{
// Klavyeden sağ-sol yön tuşları veya A-D tuşlarına basıldığında
// değişen Horizontal eksenin değeri, sagaSolaDegeri değişkenine
// atanır.
float sagaSolaDegeri = Input.GetAxis("Horizontal");
Debug.Log("Yataydaki Sağ Sol Değeri =" + sagaSolaDegeri);
if (Input.GetKey(KeyCode.Space))
{ Debug.Log("Space Tuşuna Basılıyor"); }
if (Input.GetKeyDown(KeyCode.Backspace))
{ Debug.Log("Geri Tuşuna Basıldı"); }
}
}
