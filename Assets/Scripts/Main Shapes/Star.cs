using UnityEngine;

public class Star : Shape
{
    public override Vector2 UISize(bool larger)
    {
        return larger ? new(100, 100) : new(60, 60);
    }
    protected override void InContact(Shape otherShape)
    {
        if (otherShape is Star)
            ScoreShapes(otherShape, typeof(Hexagon).Name);
    }
}