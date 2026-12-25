using MyBox;
using UnityEngine;

public class FourSquare : Shape
{
    [SerializeField] int numSquares;
    public override string MyText() => AutoTranslate.FourSquare(numSquares.ToString());
    protected override void InContact(Shape otherShape)
    {
        ShapeManager.inst.ReturnShape(this, ReturnType.Done);
        (float left, float right) = ShapeManager.inst.XSpawnRange();
        float gap = 1f;
        for (float i = (left+gap); i<=right-(gap); i+=(gap*2))
        {
            Shape square = ShapeManager.inst.GenerateShape(typeof(Square).Name, new Vector2(i, 0), CreationType.Special);
            square.GetRB.gravityScale = 0f;
            square.GetRB.constraints = RigidbodyConstraints2D.FreezePosition;
        }
    }
}