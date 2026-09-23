using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Builder.Models;
using Builder.Data;

namespace Builder.Services
{
    public class StatCalculator
    {
        public List<Stat> Calculate(Build build)
        {
            List<Stat> calculatedStats = new();

            var effects=build.Mods.SelectMany(mod=>mod.Effects).ToList();

            foreach (var baseStat in build.Entity.BaseStats)
            {
                float flatBonus = 0f;
                float percentBonus=0f;

                foreach (var effect in effects)
                {
                    if (effect.StatMod != baseStat.Name)
                    {
                        continue;
                    }

                    switch (effect.Type)
                    {
                        case Modifier.Flat:
                            flatBonus += effect.Value;
                            break;

                        case Modifier.Percent:
                            percentBonus+=effect.Value;
                            break;
                    }
                }
                float finalValue = (baseStat.Value + flatBonus) * (1f + percentBonus / 100f);

                calculatedStats.Add(new Stat(baseStat.Name, finalValue));
            }

            return calculatedStats;
        }

        public float CalculateDPS(float damage, float atkspeed) {
            return damage * atkspeed;
        }
    }
}
