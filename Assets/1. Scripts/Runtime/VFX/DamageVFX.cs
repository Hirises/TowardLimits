using TMPro;
using UnityEngine;

public class DamageVFX : MonoBehaviour
{
    [SerializeField]
    private TMP_Text damageText;

    public void Show(int damage, bool isResistant = false){
        damageText.text = damage.ToString();
        if(isResistant) damageText.color = Color.gray;
        gameObject.SetActive(true);
    }

    public void Destroy(){
        GameObject.Destroy(gameObject);
    }
}
