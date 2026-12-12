using UnityEngine;
using TMPro;
using UnityEngine.UI;
using MyBox;
public class ShapeDisplay : MonoBehaviour
{
    [SerializeField] Image image;
    [SerializeField] TMP_Text descriptionText;
    public Toggle toggle;

    public void AssignShape(Shape shape)
    {
        this.gameObject.SetActive(true);
        this.transform.localScale = Vector3.one;
        ShapeManager.ApplySprite(image, shape, true);
        descriptionText.text = shape.MyText();
    }
}