using System.Linq;
using RimPiece.Core.Powers;
using RimPiece.Haki.Abilities;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace RimPiece.Haki.Components
{
    public partial class CompHaki
    {
        private const float SignaturePenetration = 0.5f;
        private const float WithstoodFactor = 0.5f;
        private const float WallDamagePerTile = 5f;
        private const int SignatureHits = 3;

        private SignatureMove _signature;
        private bool _signatureAnnounced;

        public SignatureMove Signature => _signature;

        public bool CanChoose(SignatureMoveInfo move)
        {
            return _signature == SignatureMove.None && IsHakiUser && IsConqueror && ConquerorLevel >= move.Level;
        }

        public void ChooseSignature(SignatureMoveInfo move)
        {
            if (!CanChoose(move)) return;

            _signature = move.Move;
            UpdateAbilities((Pawn)parent);
        }

        private void ResetSignature()
        {
            _signature = SignatureMove.None;
            _signatureAnnounced = false;
            UpdateAbilities((Pawn)parent);
        }

        private void UpdateSignature(Pawn p, bool conqueror)
        {
            foreach (var move in SignatureMoveInfo.All)
            {
                PowerUtility.UpdateAbility(p, move.Ability, conqueror && _signature == move.Move && ConquerorLevel >= move.Level,
                    $"made {move.Label} their signature move!");
            }

            if (conqueror && p.IsColonist) AnnounceSignature(p);
        }

        private void AnnounceSignature(Pawn p)
        {
            if (_signatureAnnounced || _signature != SignatureMove.None || !SignatureMoveInfo.All.Any(CanChoose)) return;

            _signatureAnnounced = true;
            var moves = string.Join("\n", SignatureMoveInfo.All.Select(move =>
                $"  - {move.Label}: combined level {move.Level}, {move.Weapon}"));
            Find.LetterStack.ReceiveLetter($"Signature move: {p.LabelShort}",
                $"{p.LabelShort}'s will is strong enough to become a signature move, one devastating attack that is theirs alone.\n\n{moves}\n\n"
                + "Choose it in the Haki tab. The choice is permanent, so there is no rush: you can also wait for a move that unlocks later.",
                LetterDefOf.PositiveEvent, p);
        }

        private void UseEnemySignature(Pawn p)
        {
            if (_lastDangerTick != Find.TickManager.TicksGame || p.InMentalState || p.abilities == null) return;

            if (_signature == SignatureMove.None)
            {
                var fitting = SignatureMoveInfo.All.LastOrDefault(move => CanChoose(move) && move.FitsWeaponOf(p));
                if (fitting == null) return;
                ChooseSignature(fitting);
            }

            var ability = p.abilities.GetAbility(SignatureMoveInfo.Of(_signature).Ability);
            if (ability == null || ability.Casting || !ability.CanCast.Accepted) return;
            if (!(p.mindState?.enemyTarget is Pawn target) || !target.Spawned || target.Downed || !target.HostileTo(p)) return;
            if (!ability.verb.ValidateTarget(target, showMessages: false)) return;

            if (ability.CompOfType<CompAbilityHaki>()?.IsWorthUsingOn(target) == false) return;

            p.jobs.StartJob(ability.GetJob(target, target), JobCondition.InterruptForced);
        }

        private static float Withstand(Pawn user, Pawn victim, float damage, out bool rival, out bool foreseen)
        {
            var haki = victim.GetComp<CompHaki>();
            rival = haki != null && haki.IsInfused;
            foreseen = haki != null && haki.TryEvade(haki.GetBlastEvasionChance(), damage, user);
            if (rival) ThrowClash(user, victim);

            if (rival) damage *= WithstoodFactor;
            return foreseen ? damage * WithstoodFactor : damage;
        }

        private static float ThrowBack(Pawn user, Pawn victim, IntVec3 away, int distance)
        {
            if (victim.BodySize > user.BodySize * 2f) return 0f;

            var direction = away.ToVector3().normalized;
            var step = new IntVec3(Mathf.RoundToInt(direction.x), 0, Mathf.RoundToInt(direction.z));
            if (step == IntVec3.Zero) return 0f;

            var left = distance - Push(victim, step, distance);
            var next = victim.Position + step;
            if (left == 0 || !next.InBounds(victim.Map) || !next.Impassable(victim.Map)) return 0f;

            FleckMaker.ThrowDustPuff(next.ToVector3Shifted(), victim.Map, 2f);
            return left * WallDamagePerTile;
        }

        private static void HitWithSignature(Pawn user, Pawn victim, float damage, float angle, ThingDef weapon,
            DamageDef type = null, float penetration = SignaturePenetration)
        {
            for (var i = 0; i < SignatureHits && !victim.Dead; i++)
            {
                var dinfo = new DamageInfo(type ?? DamageDefOf.Blunt, damage / SignatureHits, penetration, angle, user, null, weapon,
                    instigatorGuilty: !user.Drafted);
                dinfo.SetBodyRegion(BodyPartHeight.Undefined, BodyPartDepth.Outside);
                HakiStrike.Deal(victim, dinfo);
            }
        }

        private void ExposeSignature()
        {
            Scribe_Values.Look(ref _signature, "signatureMove");
            Scribe_Values.Look(ref _signatureAnnounced, "signatureAnnounced");
        }
    }
}
