using UnityEngine;
using TMPro;
using MyBox;
using UnityEngine.UI;
using System.Linq;
using System.Collections.Generic;

public class NewCustomizer : MonoBehaviour
{
    public static int numBonusShapes = 4;
    [Foldout("UI", true)]
        [SerializeField] Button openCustomizer;
        [SerializeField] TMP_Text customizerText;
        [SerializeField] Transform customizerScreen;
        [SerializeField] Button confirmButton;
        [SerializeField] TMP_Text confirmText;
        [SerializeField] TMP_Text bonusShapes;
        [SerializeField] Button clearButton;
        [SerializeField] TMP_Text clearText;

    [Foldout("Customize", true)]
        [SerializeField] ShapeDisplay displayPrefab;
        [SerializeField] Transform storeShapes;
        List<int> currentBonusShapes = new();
        List<ShapeDisplay> allDisplays = new();

    void Awake()
    {
        bonusShapes.text = AutoTranslate.Choose_Bonuses(numBonusShapes.ToString());
        confirmText.text = AutoTranslate.Confirm();
        clearText.text = AutoTranslate.Clear_All();
        customizerText.text = AutoTranslate.Open_Customizer();
        customizerScreen.gameObject.SetActive(false);
        openCustomizer.onClick.AddListener(() =>
        {
            AudioManager.instance.Menu();
            customizerScreen.gameObject.SetActive(true);            
        });

        List<Shape> allBonuses = GameFiles.inst.AllBonuses();
        for (int i = 0; i<allBonuses.Count; i++)
        {
            ShapeDisplay nextDisplay = Instantiate(displayPrefab, storeShapes);
            allDisplays.Add(nextDisplay);
            nextDisplay.AssignShape(allBonuses[i]);
            int number = i;

            if (AlreadySaved(number))
            {
                nextDisplay.toggle.isOn = true;
                currentBonusShapes.Add(number);
            }
            else
            {
                nextDisplay.toggle.isOn = false;
            }
            nextDisplay.toggle.onValueChanged.AddListener(ShapeToggle);

            void ShapeToggle(bool enabled)
            {
                if (enabled)
                {
                    currentBonusShapes.Add(number);
                    if (currentBonusShapes.Count > numBonusShapes)
                        nextDisplay.toggle.isOn = false;
                    else
                        AudioManager.instance.Menu();
                }
                else
                {
                    AudioManager.instance.Menu();
                    currentBonusShapes.Remove(number);
                }
            }
        }        

        confirmButton.onClick.AddListener(() =>
        {
            AudioManager.instance.Menu();
            for (int i = 0; i<numBonusShapes; i++)
            {
                if (i < currentBonusShapes.Count)
                    PrefManager.SetShape(i, currentBonusShapes[i]);
                else
                    PrefManager.SetShape(i, -1);
            }
            PlayerPrefs.Save();
            customizerScreen.gameObject.SetActive(false);            
        });

        clearButton.onClick.AddListener(() =>
        {
            foreach (ShapeDisplay display in allDisplays)
                display.toggle.isOn = false;
            for (int i = 0; i<numBonusShapes; i++)    
                PrefManager.SetShape(i, -1);
            PlayerPrefs.Save();                        
        });
    }
    bool AlreadySaved(int num)
    {
        for (int i = 0; i<numBonusShapes; i++)
        {
            if (PrefManager.GetShape(i) == num)
                return true;
        }
        return false;
    }
}