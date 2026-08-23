using Builder.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Builder.Data
{
    public static class Sample
    {
        public static List<Entity> Entities = new()
        {
            new Entity
            {
                Name="Braton",

                BaseStats = new()
                {
                    new Stat("Damage",100),
                    new Stat("Crit",30),
                    new Stat("Status",10),
                    new Stat("Fire Rate",9.58f)
                },
                EType=EntityType.Equipment
            },
            new Entity
            {
                Name="Paris",

                BaseStats = new()
                {
                    new Stat("Damage",120),
                    new Stat("Crit",35),
                    new Stat("Status",10),
                    new Stat("Fire Rate",1.0f)
                },
                EType=EntityType.Equipment
            },
            new Entity
            {
                Name="Excalibruh",
                BaseStats = new()
                {
                    new Stat("Health",300),
                    new Stat("Mana",150),
                    new Stat("Shields",300),
                    new Stat("Armor",150),

                },
                EType=EntityType.Character
            }
        };
        public static List<Mod> Mods = new()
        {
            new Mod
            {
                Name="Serration",
                Effects=
                {
                    new ModEffect
                    {
                        StatMod="Damage",
                        Type=Modifier.Percent,
                        Value=90
                    }
                },
                EquipType=EntityType.Equipment
            },
            new Mod
            {
                Name="Caliber",
                Effects=
                {
                    new ModEffect
                    {
                        StatMod="Damage",
                        Type=Modifier.Flat,
                        Value=50
                    }
                },
                EquipType=EntityType.Equipment
            },
            new Mod
            {
                Name="Aptitude",
                Effects=
                {
                    new ModEffect
                    {
                        StatMod="Status",
                        Type=Modifier.Percent,
                        Value=30
                    }
                },
                EquipType=EntityType.Equipment
            },
            new Mod
            {
                Name="Broken Aptititude",
                Effects =
                {
                    new ModEffect
                    {
                        StatMod="Status",
                        Type=Modifier.Flat,
                        Value=5
                    }
                },
                EquipType=EntityType.Equipment
            },
            new Mod
            {
                Name="Strike",
                Effects=
                {
                    new ModEffect
                    {
                        StatMod="Crit",
                        Type=Modifier.Percent,
                        Value=50
                    }
                },
                EquipType=EntityType.Equipment
            },
            new Mod
            {
                Name="Heavy",
                Effects =
                {
                    new ModEffect
                    {
                        StatMod="Damage",
                        Type=Modifier.Flat,
                        Value=25
                    },
                    new ModEffect
                    {
                        StatMod="Fire Rate",
                        Type=Modifier.Percent,
                        Value=45
                    }
                },
                EquipType=EntityType.Equipment
            },
            new Mod
            {
                Name="Slow Shot",
                Effects =
                {
                    new ModEffect
                    {
                        StatMod="Damage",
                        Type=Modifier.Percent,
                        Value=200
                    },
                    new ModEffect
                    {
                        StatMod="Fire Rate",
                        Type=Modifier.Percent,
                        Value=-50
                    }
                },
                EquipType=EntityType.Equipment

            },
            new Mod
            {
                Name="Redirection",
                Effects=
                {
                    new ModEffect
                    {
                        StatMod="Shields",
                        Type=Modifier.Percent,
                        Value=100
                    }
                },
                EquipType=EntityType.Character
            },
            new Mod
            {
                Name="Vitality",
                Effects=
                {
                    new ModEffect
                    {
                        StatMod="Health",
                        Type=Modifier.Percent,
                        Value=100
                    }
                },
                EquipType=EntityType.Character
            },new Mod
            {
                Name="Thick Skin",
                Effects=
                {
                    new ModEffect
                    {
                        StatMod="Armor",
                        Type=Modifier.Percent,
                        Value=50
                    }
                },
                EquipType=EntityType.Character
            },new Mod
            {
                Name="Energy Flow",
                Effects=
                {
                    new ModEffect
                    {
                        StatMod="Mana",
                        Type=Modifier.Percent,
                        Value=100
                    }
                },
                EquipType=EntityType.Character
            },
        };

    }
}
