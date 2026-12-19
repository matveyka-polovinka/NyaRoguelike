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

        private float _maxScaleX;
        private float _scaleY;

        private void Awake()
        {
            _maxScaleX = _fill.sizeDelta.x;
            _scaleY = _fill.sizeDelta.y;
        }

        private void Start() => SetValue(_value);

        public void SetValue(float percent)
        {
            float newScaleX = _maxScaleX * percent;
            _fill.sizeDelta = new Vector2(newScaleX, _scaleY);

            float offset = newScaleX / 2 + _offset;
            _fill.localPosition = Vector2.right * offset;

            Debug.Log($"{newScaleX}, {offset}");
        }

        private enum SliderIndicatorAnchor
        {
            Left,
            Center,
            Right,
        }
    }
}