# Rig Transform data retargeting script for Unity

A C# script for blending specific transforms between rigs, preserving animation data.

## Overview

The script allows retargeting or blending between identical bones by providing a rig hierarchy as the base, and blending them with the desired rig hierarchy as long as both hierarchies contain matching bones.

To use it:
1. Attach the BlendRigAnimationData.cs script to the GameObject that contains the target rig hierarchy, then specify it's root bone Transform.
2. Provide a reference to the GameObject or prefab of the rig to use as the reference/base to blend from.
3. Specify the bone Transforms that will be retargeted in the desired rig.

For example, if using a generic rig for your characters, but some of them have different bone transforms (i.e. different ear, tail, or limb length/placement), attach the script to the latter rig, specify the root bone Transform, then assign a prefab of the original/reference rig. This will allow animation data from the original rig to be applied to modified rig bones.
