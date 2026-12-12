using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using System;
using MyBox;

public class Chains : Shape
{
    int currentCount;
    [SerializeField] List<SpriteRenderer> miniCircles = new();
    [SerializeField] int arrowCount;
    public override string MyText() => AutoTranslate.Chains(miniCircles.Count.ToString(), arrowCount.ToString());
    protected override void Setup()
    {
        currentCount = 0;
        UpdateCircles();
        EventManager.inst.Subscribe<CreatedShape>(OnNewShape);
    }
    public override Vector2 UISize(bool larger)
    {
        return larger ? new(115, 40) : new(65, 30);
    }
    void OnNewShape(CreatedShape info)
    {
        if (info.type == CreationType.Combine)
        {
            currentCount++;
            if (currentCount >= miniCircles.Count)
            {
                ShapeManager.inst.ReturnShape(this, ReturnType.Done);
                List<Type> toDrop = Enumerable.Repeat(typeof(Arrow), arrowCount).ToList();
                ShapeManager.inst.StartCoroutine(ShapeManager.inst.DropRandomly(toDrop, this.transform.position, 0.1f, 0.1f, true));
                return;
            }
        }
        else if (info.type == CreationType.Drop)
        {
            currentCount = 0;
        }
        UpdateCircles();
    }
    void UpdateCircles()
    {
        for (int i = 0; i<currentCount; i++)
            miniCircles[i].gameObject.SetActive(true);
        for (int i = currentCount; i<miniCircles.Count; i++)
            miniCircles[i].gameObject.SetActive(false);
    }
    protected override void OnReturn(ReturnType returnType)
    {
        EventManager.inst.Unsubscribe<CreatedShape>(OnNewShape);
    }
}