using UnityEngine;
using UnityEngine.Rendering;

public class JuiceSwitch : MonoBehaviour
{
    public static bool On = true;

    [SerializeField] Volume postVolume; 

    void Awake() { On = true; ApplyVolume(); } 

    public void Toggle()
    {
        On = !On;
        ApplyVolume();
    }

    void ApplyVolume() { if (postVolume) postVolume.enabled = On; }
}
