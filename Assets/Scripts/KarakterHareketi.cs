using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KarakterHareketi : MonoBehaviour
{
public float hareketHizi = 5f;
void Update()
{
// Horizontal sanal ekseninde tanımlanan sağ-sol yön
// tuşlarına veya A-D tuşlarına kullanıcı bastığında
// değişen Horizontal eksen değeri alınır.
float sagaSolaDegeri = Input.GetAxis("Horizontal");
// Kullanıcının klavye girişine göre değişen Horizontal
// sanal eksen değeri ile hareketHizi ve Time.deltaTime
// değeri çarpılarak X (yatay) eksenindeki hareket miktarı
// hesaplanır.
float xHareket = sagaSolaDegeri * hareketHizi * Time.deltaTime;
// Bu komut KarakterHareketi script dosyasının ekleneceği
// oyun nesnesini X (yatay) ekseninde xHareket değeri kadar
// hareket ettirir.
transform.Translate(new Vector3(xHareket, 0, 0));
}
}
