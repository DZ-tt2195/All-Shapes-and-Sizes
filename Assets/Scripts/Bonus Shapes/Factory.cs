using System.Collections.Generic;
using UnityEngine;

public class Factory : Shape
{
    [SerializeField] int numCircles;
    int currentCount;
    public override string MyText() => AutoTranslate.Factory(numCircles.ToString());
    protected override void Setup()
    {
        currentCount = numCircles;
        this.textBox.text = currentCount.ToString();
/*
        HashSet<Shape> currentCircles = ShapeManager.inst.GetExistingShapes()[typeof(Circle).Name];
        List<Vector2> circlePositions = new();
        foreach (Shape circle in new HashSet<Shape>(currentCircles))
        {
            circlePositions.Add(circle.transform.position);
            ShapeManager.inst.ReturnShape(circle, ReturnType.Done);
        }

        foreach (Vector2 newGear in circlePositions)
            ShapeManager.inst.GenerateShape(typeof(Gear).Name, newGear, CreationType.Special);
*/
        EventManager.inst.Subscribe<CreatedShape>(OnNewShape);
    }
    void OnNewShape(CreatedShape info)
    {
        if (info.newShape is Circle && info.newShape.gameObject.activeSelf)
        {
            currentCount--;
            textBox.text = currentCount.ToString();

            ShapeManager.inst.ReturnShape(info.newShape, ReturnType.Done);
            ShapeManager.inst.GenerateShape(typeof(Gear).Name, info.newShape.transform.position, CreationType.Special);

            if (currentCount == 0)
                ShapeManager.inst.ReturnShape(this, ReturnType.Done);
        }
    }
    protected override void OnReturn(ReturnType returnType)
    {
        EventManager.inst.Unsubscribe<CreatedShape>(OnNewShape);
    }
}