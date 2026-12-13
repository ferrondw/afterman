using System;
using UnityEngine;
using Yakanashe.Yautl;

public class Player : MonoBehaviour
{
    [SerializeField] private float transitionSpeed = 0.07f;
    [SerializeField] private float baseScale = 0.7f;
    
    private float _stretchedScaleX => baseScale * 3;
    private Position _position;

    private void Update()
    {
        var leftHeld = Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow);
        var rightHeld = Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow);

        if (leftHeld && rightHeld && _position != Position.Stretched)
        {
            _position = Position.Stretched;
            TweenRunner.Instance.KillAllFrom(transform);
            transform.ScaleTo(new Vector3(_stretchedScaleX, baseScale, baseScale), transitionSpeed);
            transform.MoveTo(new Vector3(0, -1.7f, -2), transitionSpeed);
        }
        else if (leftHeld && !rightHeld && _position != Position.Left)
        {
            _position = Position.Left;
            TweenRunner.Instance.KillAllFrom(transform);
            transform.ScaleTo(new Vector3(baseScale, baseScale, baseScale), transitionSpeed);
            transform.MoveTo(new Vector3(-baseScale, -1.7f, -2), transitionSpeed);
        }
        else if (!leftHeld && rightHeld && _position != Position.Right)
        {
            _position = Position.Right;
            TweenRunner.Instance.KillAllFrom(transform);
            transform.ScaleTo(new Vector3(baseScale, baseScale, baseScale), transitionSpeed);
            transform.MoveTo(new Vector3(baseScale, -1.7f, -2), transitionSpeed);
        }
        else if (!leftHeld && !rightHeld && _position != Position.Center)
        {
            _position = Position.Center;
            TweenRunner.Instance.KillAllFrom(transform);
            transform.ScaleTo(new Vector3(baseScale, baseScale, baseScale), transitionSpeed);
            transform.MoveTo(new Vector3(0, -1.7f, -2), transitionSpeed);
        }
    }
}

public enum Position
{
    Center = 0,
    Left = 1,
    Right = 2,
    Stretched = 3
}