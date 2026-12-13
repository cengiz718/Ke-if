using UnityEngine;

namespace EmirAli.Kesif
{
    // Lightweight offline idle animation for the procedural Emir Ali placeholder avatar.
    public sealed class HeroIdleAnimator : MonoBehaviour
    {
        private Vector3 basePosition;
        private Transform head;
        private Transform leftArm;
        private Transform rightArm;

        private void Awake()
        {
            basePosition = transform.localPosition;
            head = transform.Find("Head");
            leftArm = transform.Find("Left Arm");
            rightArm = transform.Find("Right Arm");
        }

        private void Update()
        {
            float t = Time.time;
            transform.localPosition = basePosition + Vector3.up * (Mathf.Sin(t * 2f) * 0.035f);
            if (head != null) head.localRotation = Quaternion.Euler(0f, Mathf.Sin(t * 1.2f) * 5f, 0f);
            if (leftArm != null) leftArm.localRotation = Quaternion.Euler(0f, 0f, 18f + Mathf.Sin(t * 1.8f) * 4f);
            if (rightArm != null) rightArm.localRotation = Quaternion.Euler(0f, 0f, -18f - Mathf.Sin(t * 1.8f) * 4f);
        }
    }
}
