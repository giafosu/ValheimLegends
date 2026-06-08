using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace ValheimLegends
{
    public class SE_Bulwark : StatusEffect
    {
        public static Sprite AbilityIcon;
        public static GameObject GO_SEFX;

        [Header("SE_VL_Bulwark")]
        public static float m_baseTTL = 12f;
        public float damageTakenModifier = .75f;
        private float m_timer = 0f;

        public SE_Bulwark()
        {
            base.name = "SE_VL_Bulwark";
            m_icon = AbilityIcon;
            m_tooltip = $"Reduces damage taken by {Math.Floor((1f-damageTakenModifier)*100f)}% + .05%*Abjuration";
            m_name = "Bulwark";
            m_ttl = VL_GlobalConfigs.GetFloat("vl_svr_valkyrieBulwarkDuration", m_baseTTL);
        }

        public override void OnDamaged(HitData hit, Character attacker)
        {
            float modifier = VL_GlobalConfigs.GetFloat("vl_svr_valkyrieBulwarkDamageReduction", damageTakenModifier) - (m_character.GetSkills().GetSkillList().FirstOrDefault((Skills.Skill x) => x.m_info == ValheimLegends.AbjurationSkillDef).m_level / 200f);
            float reflectAmount = VL_GlobalConfigs.GetPercent("vl_svr_valkyrieBulwarkReflectAmount", 0f);
            if (attacker != null && reflectAmount > 0f)
            {
                HitData reflectedHit = new HitData();
                reflectedHit.m_damage.m_blunt = hit.GetTotalDamage() * reflectAmount;
                reflectedHit.m_point = attacker.GetEyePoint();
                attacker.Damage(reflectedHit);
            }
            hit.m_damage.Modify(modifier * VL_GlobalConfigs.c_valkyrieBulwark);
            base.OnDamaged(hit, attacker);
        }

        public override bool CanAdd(Character character)
        {
            return character.IsPlayer();
        }
    }
}
