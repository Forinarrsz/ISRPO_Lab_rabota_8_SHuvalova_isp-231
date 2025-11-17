using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISRPO_Lab_rabota_8_SHuvalova_isp_231
{
    internal class Hero
    {
        public string Name {  get; set; }
        public int Mana { get; set; }
        public int lvl { get; set; }


        private int _health;
        public int _maxhealth;

        public Hero(string name, int maxHealth)
        {
            Name = name;
            Mana = 100;
            lvl = 1;
            _health = maxHealth;
            _maxhealth = maxHealth;
        }
        public int Health
        { get => _health;
            set
            {
                if (value < 0) _health = 0;
                else if (value > _maxhealth) _health = _maxhealth;
                else _health = value;
            }
        
        }
        public string Status
        {
            get { if (_health > 0) return "Жив";
                else return "Погиб";
            }
        }
        public void TakeDamage(int damage)
        {
            if (_health <= 0) { Console.WriteLine($"{Name} уже погиб и не может получать урон"); return; }
            Health -= damage;
            Console.WriteLine($"{Name} получает {damage} урона. Здоровье: {Health} | Статус: {Status}");
            if (_health <= 0) Console.WriteLine($"{Name} погиб!");
        }
        public void Heal(int amount)
        {
            if (_health <= 0) { Console.WriteLine($"{Name} не может быть исцелен, так как персонаж погиб"); return; }
            Health += amount;
            Console.WriteLine($"{Name} исцелен на {amount}. Здоровье: {Health} | Статус: {Status}");

        }
    }
}
