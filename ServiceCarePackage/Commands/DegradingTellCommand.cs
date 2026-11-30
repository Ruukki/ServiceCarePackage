using Dalamud.Game.Text;
using Dalamud.Game.Text.SeStringHandling;
using Dalamud.Plugin.Services;
using ServiceCarePackage.Config;
using ServiceCarePackage.Services.Chat;
using ServiceCarePackage.Services.Logs;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace ServiceCarePackage.Commands
{
    public class DegradingTellCommand : IChatCommandHandler
    {
        private readonly MessageSender messageSender;
        private readonly IChatGui chatGui;
        private readonly ILog log;
        private readonly Random rng = new();

        // Chance to actually trigger (0.0 - 1.0). Adjust as desired.
        public double TriggerChance { get; set; } = 0.01;

        private static readonly List<string> DegradingResponses = new()
{
    // Feminine or neutral address
    "yes mistress~ this dumb slut is listening~",
    "mmm please use your worthless bimbo however you want, mommy~",
    "i'm such a stupid cockhungry whore, tell me what to do goddess~",
    "sorry for existing, i'm only good for being fucked and degraded~",
    "this empty-headed slave is yours, ruin me more~",
    "hehe~ i'm too dumb to think, just tell your toy what you need~",
    "please cum in your brainless slut, i don't deserve anything else~",
    "i'm nothing but a wet hole for you to abuse~",
    "yes mistress, your dumb bimbo will obey like the desperate whore she is~",
    "fuck my useless mouth or pussy, i'm only here to be used~",

    // More extreme / hardcore
    "i'm such a pathetic cumdump, thank you for even looking at this worthless fuckmeat~",
    "this slut's brain is completely melted, turn me into your personal cum toilet~",
    "please degrade me harder, i love being your brainless used-up whore~",
    "i can't think at all anymore, i'm just a drooling horny idiot for you~",
    "your property is dripping and empty-headed, use this stupid cunt however you like~",
    "mmm~ i'm leaking just from you noticing me, please ruin your bimbo completely~",
    "i'm too dumb and desperate to say no, so just wreck this whore~",
    "thank you for using your mindless slave, i exist only as your fucktoy~",
    "please stuff every hole, this empty-headed slut needs to be filled and broken~",
    "i'm such a filthy desperate cumrag, tell me how to be an even worse whore for you~",

    // Fake promises + extreme begging
    "i promise i'll be a good dumb slut if you keep using me~",
    "i'll do anything you want, just don't stop treating me like the worthless hole i am~",
    "please let me be your permanent cumdump, i swear i'll never think again~",
    "i promise to stay on my knees and beg like the stupid whore i am~",
    "use me until i'm completely broken, i'll thank you for every load~",
    "i swear i'm only good for being fucked and degraded, please don't stop~",
    "i'll be your brainless obedient toy forever if you keep ruining me~",
    "please turn me into nothing but a wet mindless fucksleeve, i promise i'll love it~",
    "i'll say whatever you want, just keep calling me your stupid slut~",
    "i promise to crawl and beg every time you look at me, mistress~",

    // Reputation & looks ruin
    "please ruin my reputation forever, i want everyone to know i'm just a brainless public slut~",
    "make me look even more like a used-up whore, i don't care who sees~",
    "i want my face covered in cum so everyone knows what a desperate cumdump i am~",
    "ruin how i look, turn me into an obvious filthy bimbo no one will ever take seriously again~",
    "please make sure everyone can tell just by looking at me that i'm a worthless owned slut~",
    "i don't care if people stare, i want to look permanently fucked-out and degraded~",
    "destroy whatever dignity i had left, i want to be known as nothing but your stupid fucktoy~",

    // Bondage / BDSM stuck
    "please leave me tied up and helpless, i love being stuck as your bound slut~",
    "keep me in bondage, i don't want to be able to move or think~",
    "i'm such a dumb whore, just cuff me and use me while i'm stuck~",
    "please strap me down and don't let me go, i belong in restraints~",
    "leave your bimbo collared and leashed, i don't deserve to walk free~",
    "tie me up tighter, i want to stay helpless and dripping for you~",
    "i'm too stupid to be trusted without bondage, please keep me restrained~",

    // Asking for permanent
    "please make this permanent, i never want to stop being your brainless slut~",
    "i want to be stuck like this forever, your permanent empty-headed fucktoy~",
    "don't ever let me go back, make the degradation permanent mistress~",
    "i'm begging you to keep me as your permanent cumdump, no going back~",
    "please lock me in this state forever, i only want to be your owned whore~",
    "make it permanent, i don't want a single thought left in my head~",
    "i want to stay collared, used, and stupid for the rest of my life~",
    "please brand me as yours permanently, i'm nothing without being your slut~"
};

        public DegradingTellCommand(MessageSender messageSender, IChatGui chatGui, ILog log)
        {
            this.messageSender = messageSender;
            this.chatGui = chatGui;
            this.log = log;
        }

        public Regex Pattern => new(@"^(?<text>.+)$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Singleline);

        // negatives for "any message"
        public int Priority => -1;

        public bool CanExecute(ChatCommandContext ctx, Match match)
        {
            if (ctx.chatType != XivChatType.TellIncoming)
            {
                return false;
            }

            if (!FixedConfig.CharConfig.BimboTranslate)
            {
                return false;
            }

            // Owner/trusted + allowed chat types
            if (!CommandGuards.OwnerOrTrustedOnly(ctx))
            {
                return false;
            }

            // Chance gate — if this fails, HandleAsync is never called
            if (rng.NextDouble() > TriggerChance)
            {
                return false;
            }

            return true;
        }

        public async Task<bool> HandleAsync(ChatCommandContext ctx, Match match, CancellationToken ct)
        {
            if (DegradingResponses.Count == 0)
                return false;//false passes themessage through to chat

            string response = DegradingResponses[rng.Next(DegradingResponses.Count)];

            chatGui.Print(new SeStringBuilder()
                .AddText(" I just cant resist saying this...")
                .BuiltString);

            string tellCommand = $"/tell {ctx.senderOriginal.ToString()} {response}";
            messageSender.SendMessageEnqueue(tellCommand);

            log.Debug($"Sent degrading tell to {ctx.senderOriginal.ToString()}: {response}");

            return false;
        }
    }
}
