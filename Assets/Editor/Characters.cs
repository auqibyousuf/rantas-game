using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

// Swaps the cone figures for downloaded human models, if they are there.
// See Docs/CHARACTERS.md. Without the files, the cone figures stay.
public static class Characters
{
    const string Folder = "Assets/Art/Characters/";
    static readonly string[] States = { "Idle", "Run", "Jump", "Slash", "Parry", "Dodge", "Hit", "Freed" };
    static readonly HashSet<string> CodeParts = new HashSet<string>
        { "Pheran", "Hem", "Collar", "Placket", "Sleeve", "Hand", "Boot", "Head", "Scarf", "ScarfTail", "CapBand", "Cap", "Eye", "Beard" };

    // Returns the model's main renderer (for magic glow and state colours), or null.
    public static Renderer Dress(GameObject body, string model, GameObject mask = null)
    {
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(Folder + model + ".fbx");
        if (prefab == null) return null;

        var person = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        person.transform.SetParent(body.transform, false);
        person.transform.localPosition = new Vector3(0f, -1f, 0f);   // feet on the ground

        for (int i = body.transform.childCount - 1; i >= 0; i--)
        {
            var child = body.transform.GetChild(i).gameObject;
            if (child != person && CodeParts.Contains(child.name)) Object.DestroyImmediate(child);
        }

        var animator = person.GetComponent<Animator>();
        if (animator == null) animator = person.AddComponent<Animator>();
        animator.applyRootMotion = false;        // the game code does the moving
        animator.runtimeAnimatorController = Controller();
        body.AddComponent<CharacterAnimation>();

        if (mask != null && animator.isHuman)
        {
            var head = animator.GetBoneTransform(HumanBodyBones.Head);
            if (head != null) mask.transform.SetParent(head, true);
        }
        return person.GetComponentInChildren<SkinnedMeshRenderer>();
    }

    static AnimatorController Controller()
    {
        string path = Folder + "Generated.controller";
        var controller = AnimatorController.CreateAnimatorControllerAtPath(path);
        var machine = controller.layers[0].stateMachine;
        foreach (var name in States)
        {
            var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(Folder + "Animations/" + name + ".fbx");
            if (clip != null) machine.AddState(name).motion = clip;
        }
        return controller;
    }
}
