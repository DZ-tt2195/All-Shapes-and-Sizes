using UnityEngine;
using System;
using System.Collections.Generic;

public class Cage : Shape
{
    [SerializeField] int requirement;
    public override Vector2 UISize(bool larger)
    {
        return larger ? new(90, 75) : new(60, 50);
    }
    public override string MyText() => AutoTranslate.Cage(requirement.ToString());
    protected override void HitOtherShape(Shape otherShape)
    {
        ShapeManager.inst.ReturnShape(this, ReturnType.Done);
        List<Type> toDrop = new();
        CheckType(typeof(Circle));
        CheckType(typeof(Square));
        CheckType(typeof(Arrow));
        void CheckType(Type type)
        {
            HashSet<Shape> allCopies = ShapeManager.inst.GetExistingShapes()[type.Name];
            if (allCopies.Count >= requirement)
                toDrop.Add(type);
        }
        ShapeManager.inst.StartCoroutine(ShapeManager.inst.DropRandomly(toDrop, this.transform.position, 0.1f, 0.1f, false));
    }
}