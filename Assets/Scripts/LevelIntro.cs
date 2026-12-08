using System.Collections;
using UnityEngine;
using TMPro;

public class LevelIntro : MonoBehaviour
{
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI levelDescription;
    public float showTime = 1f;

    IEnumerator Start()
    {
        levelText.gameObject.SetActive(false);
        levelDescription.gameObject.SetActive(false);

        yield return null; 

        LevelData level = LevelLoader.CurrentLevel;
        if (level != null)
        {
            levelText.text = Loc.Get("lbl_level") + " " + level.levelNumber;

            string key = "lvl" + level.levelNumber + "_desc";
            levelDescription.text = LocTable.Has(key) ? Loc.Get(key) : level.levelDescription;
        }

        levelText.gameObject.SetActive(true);
        levelDescription.gameObject.SetActive(true);

        yield return new WaitForSeconds(showTime);

        levelText.gameObject.SetActive(false);
        levelDescription.gameObject.SetActive(false);
    }
}