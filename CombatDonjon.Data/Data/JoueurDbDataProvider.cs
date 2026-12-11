using Projet_WinUI_CombatDonjon.Data.Models;
using Projet_WinUI_CombatDonjon.Data.Models.Classes;
using System;
using System.Collections.Generic;
using System.Text;

namespace Projet_WinUI_CombatDonjon.Data.Data
{
    public class JoueurDbDataProvider : IJoueurDataProvider
    {
        private readonly CombatDonjonDbContext _context;

        private static List<ClasseJoueur>? _classeJoueurs;

        public JoueurDbDataProvider(CombatDonjonDbContext context)
        {
            _context = context;
        }

        private void InitialiserClassesJoueurs()
        {
            _classeJoueurs.Add(new Barbare());
            _classeJoueurs.Add(new Chasseur());
            _classeJoueurs.Add(new Mage());
        }

        public List<Joueur> GetJoueurs()
        {
            return _context.Joueurs.OrderBy(j => j.Nom).ToList();


                //.OrderBy(j => j.Id)
                //.ThenByDescending(j => j.Nom).ToList();
        }

        public List<ClasseJoueur> GetClasseJoueurs()
        {
            if (_classeJoueurs == null)
            {
                _classeJoueurs = new List<ClasseJoueur>();
                InitialiserClassesJoueurs();
            }

            return _classeJoueurs;
        }

        public void AjouterJoueur(Joueur joueur)
        {
            _context.Joueurs.Add(joueur);
            _context.SaveChanges();
        }

        public void ModifierJoueur(Joueur joueur)
        {
            Joueur? joueurExist = _context.Joueurs.Find(joueur.Id);
            if (joueurExist != null)
            {
                joueurExist.Nom = joueur.Nom;
                joueurExist.Classe = joueur.Classe;

                _context.Joueurs.Update(joueurExist);
                _context.SaveChanges();
            }
        }

        public void SupprimerJoueur(int joueurId)
        {
            Joueur? joueurSupprim = _context.Joueurs.FirstOrDefault(j => j.Id == joueurId);
            if (joueurSupprim != null)
            {
                _context.Joueurs.Remove(joueurSupprim);
                _context.SaveChanges();
            }
        }
    }
}
