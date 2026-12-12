using System;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class New01 : Shape
{
    int step;
    [SerializeField] List<SpriteRenderer> mySprites = new();
    protected override void Setup()
    {
        ChangeStep(0);
    }
    public override Vector2 UISize(bool larger)
    {
        return larger ? new(90, 90) : new(60, 60);
    }
    protected override void HitOtherShape(Shape otherShape)
    {
        if (otherShape is Arrow && this.step == 0)
        {
            ShapeManager.inst.ReturnShape(otherShape, ReturnType.Done);
            ShapeManager.inst.GenerateShape(typeof(Diamond).Name, otherShape.transform.position, CreationType.Special);
            ChangeStep(1);
        }
        else if (otherShape is Square && this.step == 1)
        {
            ShapeManager.inst.ReturnShape(otherShape, ReturnType.Done);
            ShapeManager.inst.GenerateShape(typeof(Arrow).Name, otherShape.transform.position, CreationType.Special);
            ChangeStep(2);            
        }
        else if (otherShape is Circle && this.step == 2)
        {
            ShapeManager.inst.ReturnShape(otherShape, ReturnType.Done);
            ShapeManager.inst.GenerateShape(typeof(Square).Name, otherShape.transform.position, CreationType.Special);
            ShapeManager.inst.ReturnShape(this, ReturnType.Done);
        }
    }
    void ChangeStep(int step)
    {
        this.step = step;
        for(int i = 0; i<mySprites.Count; i++)
            mySprites[i].gameObject.SetActive(this.step == i);
    }
}