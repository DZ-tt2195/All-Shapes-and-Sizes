using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameFiles : MonoBehaviour
{
    public static GameFiles inst;
    [SerializeField] List<Shape> mainShapes; public List<Shape> AllMains() => mainShapes;
    [SerializeField] List<Shape> bonusShapes; public List<Shape> AllBonuses() => bonusShapes;
    [SerializeField] List<Shape> otherShapes;
    [SerializeField] Button shapeButton; public Button ShapeButton() => shapeButton;
    Dictionary<string, Shape> shapeDictionary = new Dictionary<string, Shape>(); public Shape GetShape(string shapeName) => shapeDictionary[shapeName];

    void Awake()
    {
        inst = this;
        foreach (Shape shape in mainShapes)
            shapeDictionary.Add(shape.name, shape);
        foreach (Shape shape in bonusShapes)
            shapeDictionary.Add(shape.name, shape);
        foreach (Shape shape in otherShapes)
            shapeDictionary.Add(shape.name, shape);
    }
    public HashSet<Shape> SavedBonusShapes()
    {
        HashSet<Shape> toReturn = new();
        for (int i = 0; i<NewCustomizer.numBonusShapes; i++)
        {
            int savedNumber = PrefManager.GetShape(i);
            if (savedNumber != -1)
                toReturn.Add(bonusShapes[savedNumber]);
        }
        while (toReturn.Count < NewCustomizer.numBonusShapes)
        {
            int randomNumber = Random.Range(0, bonusShapes.Count);
            toReturn.Add(bonusShapes[randomNumber]);                
        }
        return toReturn;
    }
}