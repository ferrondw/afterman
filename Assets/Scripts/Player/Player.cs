using System;
using UnityEngine;
using Yakanashe.Yautl;

public class Player : MonoBehaviour
{
    [SerializeField] private float transitionSpeed = 0.07f;
    
    private Position _position;

    private void Update()
    {
        var leftHeld = Input.GetMouseButton(0);
        var rightHeld = Input.GetMouseButton(1);

        if (leftHeld && rightHeld && _position != Position.Stretched)
        {
            _position = Position.Stretched;
            TweenRunner.Instance.KillAllFrom(transform);
            transform.ScaleTo(new Vector3(2.1f, 0.7f, 0.7f), transitionSpeed);
            transform.MoveTo(new Vector3(0, -1.26f, -2), transitionSpeed);
        }
        else if (leftHeld && !rightHeld && _position != Position.Left)
        {
            _position = Position.Left;
            TweenRunner.Instance.KillAllFrom(transform);
            transform.ScaleTo(new Vector3(0.7f, 0.7f, 0.7f), transitionSpeed);
            transform.MoveTo(new Vector3(-0.7f, -1.26f, -2), transitionSpeed);
        }
        else if (!leftHeld && rightHeld && _position != Position.Right)
        {
            _position = Position.Right;
            TweenRunner.Instance.KillAllFrom(transform);
            transform.ScaleTo(new Vector3(0.7f, 0.7f, 0.7f), transitionSpeed);
            transform.MoveTo(new Vector3(0.7f, -1.26f, -2), transitionSpeed);
        }
        else if (!leftHeld && !rightHeld && _position != Position.Center)
        {
            _position = Position.Center;
            TweenRunner.Instance.KillAllFrom(transform);
            transform.ScaleTo(new Vector3(0.7f, 0.7f, 0.7f), transitionSpeed);
            transform.MoveTo(new Vector3(0, -1.26f, -2), transitionSpeed);
        }
    }
}

public enum Position
{
    Center,
    Left,
    Right,
    Stretched
}