using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ADS103_Banki_Balazs_A00134575_A1_Task1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Paladin paladin = new Paladin("Sir Arthur",10);   // instantiating paladin class, creating new object of paladin class named Sir Arthur
            Mage mage = new Mage("Gandalf");                // instantiating mage class, creating new object of mage class named Gandalf

            while (paladin.IsAlive() && mage.IsAlive())     // while loop if paladin and mage are alive
            {
                int paladinDamage = paladin.DoAction();     // assigning paladin doaction method as integer
                mage.TakeDamage(paladinDamage);             // mage is taking damage by paladin

                if (!mage.IsAlive()) break;                 // if mage is not alive then we break out of the while loop 

                int mageDamage = mage.DoAction();           // assigning mage doaction method as integer
                paladin.TakeDamage(mageDamage);             // paladin is taking damage by mage
            }

            Console.WriteLine(paladin.IsAlive() ? "Paladin wins!" : "Mage wins!");  // displaying outcome
        }
    }
        public class Character              // creating public class character
        {
            private string name;            // assigning fields to the class
            private int hitPoints;
            private int strength;
            private int defence;

            public string Name              // properties in action
            { get { return name; }          // for any read actions on the filed or variable named name
                set { name = value; }       // for any write actions on the filed or variable named name
        }
            public int Hitpoints             // properties in action
            { get { return hitPoints; }     // for any read actions on the filed or variable named hitpoints
            set { hitPoints = value; } }    // for any write actions on the filed or variable named hitpoints
            public int Strength             // properties in action
            { get {  return strength; }     // for any read actions on the filed or variable named strength
            set { strength = value; } }     // for any write actions on the filed or variable named strength
            public int Defence              // properties in action
                { get { return defence; }   // for any read actions on the filed or variable named defence
            set { defence = value; } }      // for any write actions on the filed or variable named defence
            public Character() { }          // empty class constructor
            public Character (string name, int hitpoints, int strength, int defence) // class constructor with properties
            { 
                this.Name = name;               // class parameters
                this.Hitpoints = hitpoints;
                this.Strength = strength;
                this.Defence = defence;
            }
            public virtual int DoAction()       // using virtual class method to allow to be overriden
            {
                Console.WriteLine($"{name} attacks for {strength} damage!");    // displaying action
                return strength;                                                // returning strength value
            }
            public virtual int TakeDamage(int dmg = 5)     // using virtual class method to allow to be overriden with new argument
        { 
                hitPoints -= dmg - defence;                 // new hipoints calculated 
                Console.WriteLine($"{name} takes {dmg} damage. Remaining hit points :{hitPoints}"); // displaying message to the user
                return hitPoints;                           // returning new hipoints value
            }
            public bool IsAlive()                       // boolean method to decide if the character is alive
            {
                if (hitPoints > 0) { return true; }
                return false;
            }
        
        }
        public class Warrior : Character    // creating warrior class from character base class 
    {
            private int RagePoints;         // assigning field to the class
            public int ragePoints           // properties in action
        {  get { return RagePoints; }       // for any read actions on the filed or variable named ragepoints
            set { RagePoints = value; } }   // for any write actions on the filed or variable named ragepoints

            public Warrior(string name, int ragePoints) : base (name,15,10,25)    // warrior class contstructor with parameters
            { 
                
                this.RagePoints = 30;  // new parameter added to the class
            }

            public override int DoAction()      // overriding character base class doaction method
            {
                if (ragePoints >= 15)           // if statement if ragepoints are equal or higher than 15 then warrior does heavy swing
                {
                    ragePoints -= 15;               // subtracting 15 from ragepoints
                    int damage = HeavySwing();          // assigning heavyswing to integer damage 
                    Console.WriteLine($"{Name} uses Heavy Swing for {damage} damage!"); // displaying action to the user
                    return damage;                      // returning damage value
                }
                else                                    // otherwise warrior does default attack
                {
                    ragePoints += 5;                        // extra 5 points added to ragepoints
                    Console.WriteLine($"{Name} attacks normally for {Strength} damage!");   // displaying action to the user
                    return Strength;                        // returning strength value
                }
            }
            protected int HeavySwing()      // creating warrior heavy swing method with 3 times the value of the strength
            {
                return Strength * 3;
            }


        }
        public class Mage : Character                       // creating mage class from character base class 
    {
            private int fireballDamage;                     // assigning field to the class
            public int FireballDamage                       // properties in action
            {  get { return fireballDamage; }               // for any read actions on the filed or variable named fireballDamage
                set { fireballDamage = value; } }           // for any write actions on the filed or variable named fireballDamage
            private int manapoints;                          // assigning field to the class
            public int ManaPoints                             // properties in action
        { get { return manapoints; }                        // for any read actions on the filed or variable named manapoints
            set { manapoints = value; } }                   // for any write actions on the filed or variable named manapoints

            public Mage(string name, int ManaPoints = 30, int FireballDamage = 15 ) : base(name, 15, 100, 25) // creating mage class constructor with parameters
            { 
                this.fireballDamage = FireballDamage;       // new parameters added to the class
                this.manapoints = ManaPoints;
            }
            public override int DoAction()      // overriding base class doaction method
            {
                if (ManaPoints >= 10)           // if statement if manapoints are greater or equal to 10 then mage casts fireball
                {
                    ManaPoints -= 10;               // subtracting 10 from manapoints
                    Console.WriteLine($"{Name} casts Fireball for {fireballDamage} damage!");   // displaying action
                    return fireballDamage;              // returning fireball damage value
                }
                else
                {
                    Console.WriteLine($"{Name} attacks normally for {Strength} damage!");   // otherwise displaying default action
                    return Strength;                                                        // returning strength value
                }
            }

        }
        public class Paladin : Warrior // creating paladin class from warrior subclass 
    {
            private int healAmount;         // assigning field to the class
            public int HealAmount           // properties in action
            { get { return healAmount; }        // for any read actions on the filed or variable named healamount
            set { healAmount = value; } }       // for any write actions on the filed or variable named healamount

            public Paladin(string name, int healAmount) : base(name, healAmount) // paladin class constructor with parameters
            {
                
                this.healAmount = 20; // value is assigned for the new parameters
            }

            public override int DoAction()      // overriding warrior doaction method
            {
                if ( Hitpoints < 40 && ragePoints >= 10)    // if statement if ragepoints and hitpoints are between 10 & 40 
                {
                    ragePoints -= 10;                       // 10 points is taken from ragepoints
                    Hitpoints += healAmount;                    // healamount is added to hitpoints
                    Console.WriteLine($"{Name} heals for {healAmount} !"); // displaying action
                    return healAmount;                          // returning healamount value
                }
                else
                {
                    return base.DoAction(); // otherwise paladin just attacks using warrior subclass doaction method 
                }
            }

        }
    }

