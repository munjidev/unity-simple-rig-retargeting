using UnityEngine;

public class BlendRigAnimationData : MonoBehaviour
{
	public GameObject referenceRig;
	public Transform characterRoot;
	public Transform[] targetBones;
	[Range(0f, 1f)] public float positionBlend = 0f;
	[Range(0f, 1f)] public float rotationBlend = 1f;

	private Quaternion[] baseBoneRotations;
	private Quaternion[] inverseBoneRotations;
	private Quaternion[] lastBoneRotations;
	private Quaternion[] lastBlendedBoneRotations;

	private Vector3[] baseBonePositions;
	private Vector3[] baseRigBonePositions;
	private Vector3[] lastBonePositions;
	private Vector3[] lastBlendedBonePositions;

	private void OnEnable()
	{
		Transform referenceRoot = referenceRig != null ? referenceRig.transform : null;

		int n = targetBones != null ? targetBones.Length : 0;

		baseBonePositions = new Vector3[n];
		baseRigBonePositions = new Vector3[n];
		lastBonePositions = new Vector3[n];
		lastBlendedBonePositions = new Vector3[n];

		baseBoneRotations = new Quaternion[n];
		inverseBoneRotations = new Quaternion[n];
		lastBoneRotations = new Quaternion[n];
		lastBlendedBoneRotations = new Quaternion[n];

		for (int i = 0; i < n; i++)
		{
			Transform bone = targetBones[i];

			if (bone == null)
			{
				continue;
			}
			baseBonePositions[i] = bone.localPosition;
			baseRigBonePositions[i] = bone.localPosition;

			baseBoneRotations[i] = bone.localRotation;
			inverseBoneRotations[i] = Quaternion.Inverse(bone.localRotation);

			if (referenceRoot != null && characterRoot != null)
			{
				Transform referenceBone = null;
				string path = Extensions.GetRelativePath(bone, characterRoot);

				if (path != null)
				{
					referenceBone = referenceRoot.Find(path);
				}

				if (referenceBone != null)
				{
					inverseBoneRotations[i] = Quaternion.Inverse(referenceBone.localRotation);
					baseRigBonePositions[i] = referenceBone.localPosition;
				}
			}
			lastBlendedBonePositions[i] = new Vector3(float.NaN, float.NaN, float.NaN);
			lastBlendedBoneRotations[i] = new Quaternion(0f, 0f, 0f, 0f);
		}
	}

	private void LateUpdate()
	{
		if (referenceRig == null || characterRoot == null || targetBones == null)
		{
			return;
		}

		for (int i = 0; i < targetBones.Length; i++)
		{
			if (targetBones[i] == null)
			{
				continue;
			}
			Transform bone = targetBones[i];

			// Position

			Vector3 currentBonePosition = bone.localPosition;
			Vector3 targetBonePosition;

			float positionDelta = (currentBonePosition - lastBlendedBonePositions[i]).sqrMagnitude;

			if (positionDelta < Mathf.Epsilon) // reuse last position if it didn't change
			{
				targetBonePosition = lastBonePositions[i];
			}
			else
			{
				targetBonePosition = currentBonePosition;
			}
			lastBonePositions[i] = targetBonePosition;

			Vector3 retargetedBonePosition = baseBonePositions[i] + (targetBonePosition - baseRigBonePositions[i]);

			bone.localPosition = Vector3.Lerp(baseBonePositions[i], retargetedBonePosition, positionBlend);
			lastBlendedBonePositions[i] = bone.localPosition;

			// Rotation

			Quaternion currentBoneRotation = bone.localRotation;
			Quaternion targetBoneRotation;

			if (currentBoneRotation.IsApprox(lastBlendedBoneRotations[i], Mathf.Epsilon)) // reuse last rotation if it didn't change
			{
				targetBoneRotation = lastBoneRotations[i];
			}
			else
			{
				targetBoneRotation = currentBoneRotation;
			}
			lastBoneRotations[i] = targetBoneRotation;

			Quaternion retargetedBoneRotation = baseBoneRotations[i] * (inverseBoneRotations[i] * targetBoneRotation);

			bone.localRotation = Quaternion.Slerp(baseBoneRotations[i], retargetedBoneRotation, rotationBlend);
			lastBlendedBoneRotations[i] = bone.localRotation;
		}
	}
}
