using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Builder.Models
{
    

    public class Mod
    {
        public string Name { get; set; }
        public List<ModEffect> Effects { get; set; } = new();

        public override string ToString()
        {
            return Name;
        }

        public string DisplayText
        {
            get
            {
                string text = Name;
                if (!string.IsNullOrEmpty(EffectsText))
                    text += "\n" + EffectsText;
                return text;
            }
        }

        public string EffectsText
        {
            get
            {
                return string.Join("\n", Effects.Select(effect =>
                {
                    string typeText = effect.Type == Modifier.Percent ? "%" : "";
                    string sign = effect.Value > 0 ? "+" : "";
                    return $"{sign}{effect.Value}{typeText} {effect.StatMod}";
                }));
            }
        }

        public EntityType EquipType { get; set; }
    }
}
