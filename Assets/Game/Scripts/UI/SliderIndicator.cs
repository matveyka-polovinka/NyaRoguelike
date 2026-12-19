using UnityEngine;

namespace Assets.Game.Scripts.UI
{
    public class SliderIndicator : MonoBehaviour
    {
        [SerializeField] private SliderIndicatorAnchor _anchor;
        [SerializeField] RectTransform _fill;
        [SerializeField] private float _offset;

        [Space]

        [SerializeField] private float _value;

        private float _offsetAwake;
        private float _maxScaleX;
        private float _scaleY;
        private float _rightOffset;

        private void Awake()
        {
            _maxScaleX = _fill.sizeDelta.x;
            _scaleY = _fill.sizeDelta.y;
            _offsetAwake = _fill.localPosition.x;
            _rightOffset = _offsetAwake + _maxScaleX / 2;
        }

        private void Start() => SetValue(_value);

        public void SetValue(float percent)
        {
            float newScaleX = _maxScaleX * percent;
            _fill.sizeDelta = new Vector2(newScaleX, _scaleY);

            float offset = _anchor switch
            {
                SliderIndicatorAnchor.Left => LeftOffset(newScaleX),
                SliderIndicatorAnchor.Right => RightOffset(newScaleX),
                SliderIndicatorAnchor.Center => CenterOffset(newScaleX),
                _ => LeftOffset(newScaleX)
            };
            _fill.localPosition = Vector2.right * offset;

            Debug.Log($"{newScaleX}, {offset}");
        }

        private float LeftOffset(float x) => x / 2 - _offset;

        private float RightOffset(float x) => _rightOffset - x / 2;

        private float CenterOffset(float x) => _offsetAwake;

        private enum SliderIndicatorAnchor
        {
            Left,
            Center,
            Right,
        }
    }
}