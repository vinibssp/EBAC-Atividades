using UnityEngine;
using DG.Tweening;

public class BonecoAnimation : MonoBehaviour
{
    public float duration = 2;
    public Ease ease = Ease.Linear;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.DOMoveX(1, duration).SetEase(ease);
    }
}
