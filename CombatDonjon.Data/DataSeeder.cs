using Projet_WinUI_CombatDonjon.Data.Models;
using Projet_WinUI_CombatDonjon.Data.Models.Classes;
using System;
using System.Collections.Generic;
using System.Text;

namespace Projet_WinUI_CombatDonjon.Data
{
    public class DataSeeder
    {
        private readonly CombatDonjonDbContext _context;

        public DataSeeder(CombatDonjonDbContext context)
        {
            _context = context;
        }

        public void Seed()
        {
            if (!_context.Joueurs.Any())
            {
                Joueur joueur = new Joueur
                {
                    Nom = "Défault",
                    Classe = new Mage()
                };

                _context.Joueurs.Add(joueur);
                _context.SaveChanges();
            }

            if (!_context.Donjons.Any())
            {
                Donjon donjon = new Donjon
                {

                };
            }

            if (!_context.Parties.Any())
            {

            }
        }
    }
}
