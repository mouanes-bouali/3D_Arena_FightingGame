using UnityEngine;

[System.Serializable]
public class BoneFlow
{
    [Header("Bone")]
    public Transform bone;

    [Header("Motion")]
    public float moveAmount = 0.12f;
    public Vector3 rotationAxis = Vector3.up;
    public float rotateAmount = 18f;

    [Header("Timing")]
    public float commitSpeed = 14f;
    public float returnSpeed = 6f;

    // State
    private Vector3 neutralPos;
    private Quaternion neutralRot;

    private Vector3 targetPos;
    private Quaternion targetRot;

    public void Initialize()
    {
        neutralPos = bone.localPosition;
        neutralRot = bone.localRotation;

        targetPos = neutralPos;
        targetRot = neutralRot;
    }

    public void Commit(Vector3 dodgeDirWorld, float strength)
    {
        Vector3 localDir = bone.parent.InverseTransformDirection(dodgeDirWorld);

        targetPos = neutralPos + localDir * moveAmount * strength;
        targetRot = neutralRot * Quaternion.AngleAxis(rotateAmount * strength, rotationAxis);
    }

    public void Apply()
    {
        bone.localPosition = Vector3.Lerp(bone.localPosition, targetPos, Time.deltaTime * commitSpeed);
        bone.localRotation = Quaternion.Slerp(bone.localRotation, targetRot, Time.deltaTime * commitSpeed);
    }

    public void Reset()
    {
        bone.localPosition = Vector3.Lerp(bone.localPosition, neutralPos, Time.deltaTime * returnSpeed);
        bone.localRotation = Quaternion.Slerp(bone.localRotation, neutralRot, Time.deltaTime * returnSpeed);
    }
}
