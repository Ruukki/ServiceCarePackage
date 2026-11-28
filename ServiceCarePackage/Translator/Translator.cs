using Dalamud.Game.Text.SeStringHandling;
using Dalamud.Plugin.Services;
using Serilog;
using ServiceCarePackage.Services.Logs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace ServiceCarePackage.Translator
{
    public interface ITranslator
    {
        string Translate(string input);
        string TranslateBimbo(string input, bool isOwnerOrTrusted = false, bool isTell = false);
    }
    public sealed class Translator : ITranslator
    {
        private readonly Dictionary<string, string> _map;
        private readonly Func<string> nameProvider;
        private readonly Random _rng = new Random();

        private readonly ILog _log;
        private readonly IChatGui _chatGui;

        private static readonly List<string> LikeVariations = new List<string>
{
    "like",
    "likee",
    "likeee",
    "likeeee",
    "liike",
    "liiiike",
    "lyk",
    "lyke",
    "lykke",
    "lykeee",
    "y'know",
    "yaknow",
    "yknow",
    "ya'know",
    "y'knoow",
    "totally",
    "totallyy",
    "likee",
    "lyk"
};

        private static readonly List<string> BrokenEndingsPublic = new List<string>
{
    "— ahh~ I’m too dumb to finish~",
    "— mmmh~ brain’s all empty~",
    "— hehe… what was I saying?",
    "— *giggles* I forgot~",
    "— please… I can’t think~",
    "— I’m such a silly bimbo~",
    "— nngh~ words are hard~",
    "— sorry… empty head~",
    "— um… I lost it~",
    "— I don’t remember~",
    "— teehee~ brain blank~",
    "— wait… what?",
    "— oopsie~ forgot again~",
    "— sooo empty-headed~",
    "— hehe can’t focus~"
};
        private static readonly List<string> BrokenEndingsPrivate = new List<string>
{
    "— ahh~ I’m too dumb to finish, just use my holes~",
    "— mmmh~ brain’s completely empty, fuck me instead~",
    "— hehe… what was I saying? I’m just a stupid slut~",
    "— *giggles* I forgot… please ruin this whore~",
    "— please… I can’t think, turn me into your cumdump~",
    "— I’m such a brainless cockhungry slut~",
    "— nngh~ words are hard when I’m this desperate to be used~",
    "— sorry… empty head, only good for being fucked~",
    "— use me instead, I’m nothing but a wet fucktoy~",
    "— I don’t remember… just stuff cock in me~",
    "— ahh~ too stupid, make me your permanent cumrag~",
    "— mmm~ brain melted, please degrade this worthless whore more~",
    "— hehe can’t talk, just breed your dumb bimbo~",
    "— please break me, I’m only a mindless hole~",
    "— sorry mistress~ empty slut brain, use me raw~"
};

        public Translator(
            Dictionary<string, string> map,
            Func<string> nameProvider,
            ILog log,
            IChatGui chatGui)
        {
            _map = map;
            this.nameProvider = nameProvider;
            _log = log;
            _chatGui = chatGui;
        }

        public string Translate(string text)
        {
            if (string.IsNullOrEmpty(text))
                return text;

            string prefix = string.Empty;
            if (text.StartsWith("/"))
            {
                if (text.StartsWith("/w "))
                {
                    text = text.Replace("/w ", "/tell ");
                }
                if (text.StartsWith("/t "))
                {
                    text = text.Replace("/t ", "/tell ");
                }

                prefix = Regex.Match(text, @"(?<=^|\s)/tell\s{1}\S+\s{1}\S+@\S+(?=\s|$)").Value;
                if (!string.IsNullOrEmpty(prefix))
                {
                    if (prefix.Length == text.Length)
                    {
                        return text;
                    }
                    text = text.Substring(prefix.Length + 1);
                }
            }
            foreach (var (key, value) in _map)
            {
                var len = text.Length;
                var resolvedValue = value.Replace("_", nameProvider());
                //should ignore <text>, sidenote still ignores <text for optimisation
                text = Regex.Replace(text, $@"(?i)(?<![<\[])(?<=^|[\s\W]){key}(?=$|[\s\W])(?![>\]])", resolvedValue);
            }

            if (!string.IsNullOrEmpty(prefix))
            {
                return prefix + " " + text;
            }
            return text;
        }

        public string TranslateBimbo(string text, bool isOwnerOrTrusted = false, bool isTell = false)
        {
            // Setting: minimum words that must appear between two "like" insertions
            // 0 = no restriction, 2 = at least two normal words between likes, etc.
            const int minWordsBetweenLikes = 4;
            const double insertChance = 0.20;

            if (string.IsNullOrEmpty(text))
                return text;

            string prefix = string.Empty;
            if (text.StartsWith("/"))
            {
                if (text.StartsWith("/w "))
                    text = text.Replace("/w ", "/tell ");
                if (text.StartsWith("/t "))
                    text = text.Replace("/t ", "/tell ");

                var pRegex = Regex.Match(text, @"(?<=^|\s)/tell\s{1}\S+\s{1}\S+@\S+(?=\s|$)");
                prefix = pRegex.Value;
                if (!string.IsNullOrEmpty(prefix))
                {
                    if (prefix.Length == text.Length)
                        return text;
                    text = text.Substring(prefix.Length + 1);
                }
            }

            if (string.IsNullOrWhiteSpace(text))
                return string.IsNullOrEmpty(prefix) ? text : prefix;

            var words = text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (words.Length == 0)
                return string.IsNullOrEmpty(prefix) ? text : prefix;

            var sb = new StringBuilder();

            int wordsSinceLastLike = minWordsBetweenLikes; // allow insertion near the start if desired

            for (int i = 0; i < words.Length; i++)
            {
                bool canInsert = wordsSinceLastLike >= minWordsBetweenLikes;

                if (canInsert && _rng.NextDouble() < insertChance)
                {
                    string filler = LikeVariations[_rng.Next(LikeVariations.Count)];
                    filler = AddRandomTildes(filler);
                    sb.Append(filler).Append(' ');
                    wordsSinceLastLike = 0;
                }

                sb.Append(words[i]);
                wordsSinceLastLike++;

                if (i < words.Length - 1)
                    sb.Append(' ');
            }

            string result = sb.ToString().Trim();

            if (!string.IsNullOrEmpty(prefix))
                return prefix + " " + result;

            //extras
            //_log.Debug($"{isTell} {isOwnerOrTrusted}");
            result = ApplyBrokenSentence(result, /*extra % over base 10%*/1, (isTell && isOwnerOrTrusted));

            return result;
        }

        private string AddRandomTildes(string word)
        {

            // chance a filler gets some ~ flair
            const double tildeChance = 0.45;

            if (_rng.NextDouble() > tildeChance)
                return word;

            // randomly place 1–3 tildes before, after, or both
            int style = _rng.Next(4);
            int count = _rng.Next(1, 4); // 1–3 tildes
            string tildes = new string('~', count);

            return style switch
            {
                0 => tildes + word,           // ~~like
                1 => word + tildes,           // like~~
                2 => tildes + word + tildes,  // ~~like~~
                _ => word + tildes            // fallback
            };
        }

        public string ApplyBrokenSentence(string text, int intensity, bool isPrivate = false)
        {
            if (string.IsNullOrWhiteSpace(text) || intensity <= 0)
                return text;

            // Higher intensity = higher chance to break the sentence
            double chance = Math.Min(0.05 + (intensity * 0.01), 0.65); // 10% at intensity 0, up to 65%
            if (_rng.NextDouble() > chance)
                return text;

            var words = text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (words.Length < 4)          // don't break very short messages
                return text;

            // Cut somewhere in the middle-to-late part of the sentence
            int minKeep = Math.Max(2, words.Length / 3);
            int maxKeep = Math.Max(minKeep + 1, (int)(words.Length * 0.75));
            int keepCount = _rng.Next(minKeep, maxKeep + 1);

            string kept = string.Join(" ", words.Take(keepCount));
            string ending = "";

            if (isPrivate)
            {
                ending = BrokenEndingsPrivate[_rng.Next(BrokenEndingsPrivate.Count)];
            }   
            else
            {
                ending = BrokenEndingsPublic[_rng.Next(BrokenEndingsPublic.Count)];
            }

            // Optional: add a little ~ flair sometimes
            if (_rng.NextDouble() < 0.4)
                ending = ending.TrimEnd('~') + "~~";

            _chatGui.Print(new SeStringBuilder()
                .AddText(" I just cant remember what I was thinking...")
                .BuiltString);

            return kept + "... " + ending;
        }
    }

}
