# Adding realistic characters (free, from Mixamo)

1. Go to mixamo.com and sign in with a free Adobe account.
2. **Characters** tab: pick a realistic person for the hero. Click **Download**, format **FBX for Unity**, pose **T-pose**.
3. Rename the file to `Hero.fbx` and put it in `Assets/Art/Characters/`.
4. Repeat for a raider (`Raider.fbx`) and, if you like, an old man (`Elder.fbx`).
5. **Animations** tab: download each of these as **FBX for Unity**, **Without Skin**. Tick **In Place** where offered.
   Rename and put them in `Assets/Art/Characters/Animations/`.

| File name | Search Mixamo for |
|---|---|
| `Idle.fbx` | idle |
| `Run.fbx` | running |
| `Jump.fbx` | jump |
| `Slash.fbx` | sword slash |
| `Parry.fbx` | sword block |
| `Dodge.fbx` | dodge |
| `Hit.fbx` | hit reaction |
| `Freed.fbx` | kneeling |

6. In Unity, click each character file, open the **Materials** tab and click **Extract Textures**.
7. Click **Rantas > Build Test Room**, then **Play**.

These files are **not** committed to Git: Mixamo does not let you share the raw files. Keep your own backup.
