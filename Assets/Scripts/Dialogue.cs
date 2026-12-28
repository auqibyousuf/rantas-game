using System.Collections.Generic;

// Every spoken line: recording name, speaker, Kashmiri (voice), English (subtitle).
// The Kashmiri is a DRAFT: a native speaker must check it before recording.
public static class Dialogue
{
    public readonly struct Line
    {
        public readonly string Speaker, Kashmiri, English;
        public Line(string speaker, string kashmiri, string english)
        {
            Speaker = speaker;
            Kashmiri = kashmiri;
            English = english;
        }
    }

    public static readonly Dictionary<string, Line> Lines = new Dictionary<string, Line>
    {
        { "kak_01", new Line("Boatman Kak", "Walay, Vitasta. Chai chhu tayaar.", "Come, Vitasta. The tea is ready.") },
        { "kak_02", new Line("Vitasta", "Kak, yi chhu Gaashun bangur.", "Kak, this is Gaash's bangle.") },
        { "kak_03", new Line("Boatman Kak", "Yi kati meuluy?", "Where did you find it?") },
        { "kak_04", new Line("Vitasta", "Yaarbalas peth.", "At the ghat.") },
        { "kak_05", new Line("Boatman Kak", "Toofan chhu yiwaan. Paan rachh.", "A storm is coming. Take care of yourself.") },

        { "take_shikara", new Line("Vitasta", "Wuch yapaer!", "Look here!") },
        { "take_ghat", new Line("Vitasta", "Gara gatsh!", "Go home!") },
        { "take_chinar", new Line("Vitasta", "Bas!", "Enough!") },

        { "freed_1", new Line("Freed raider", "Ba kati chhus?", "Where am I?") },
        { "freed_2", new Line("Freed raider", "Shukriya...", "Thank you...") },
        { "freed_3", new Line("Freed raider", "Mye chhu tur.", "I am cold.") },

        { "noor_water", new Line("Vitasta", "Poen, wath!", "Water, rise!") },
        { "noor_fire", new Line("Vitasta", "Naar, wath!", "Fire, rise!") },
        { "noor_snow", new Line("Vitasta", "Sheen, wath!", "Snow, rise!") },
        { "noor_awaken", new Line("Vitasta", "Noor, wath!", "Light, rise!") },
        { "toofan", new Line("Vitasta", "Toofan!", "The storm!") },
        { "chinar_weight", new Line("Vitasta", "Bonyi panuk haar!", "Fall of the chinar leaf!") },
    };
}
