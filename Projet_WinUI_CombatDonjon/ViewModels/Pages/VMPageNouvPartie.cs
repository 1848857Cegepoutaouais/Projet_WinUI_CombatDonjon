using System.Collections.ObjectModel;
using Projet_WinUI_CombatDonjon.Data.Data;
using Projet_WinUI_CombatDonjon.Data.Models;


// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Projet_WinUI_CombatDonjon.ViewModels.Pages
{
    public class VMPageNouvPartie : ViewModelBase
    {
        private readonly IJoueurDataProvider _joueurDataProvider;
        public ObservableCollection<PersoVM> PersoVMs { get; } = new ObservableCollection<PersoVM>();

        private PartieVM _nouvPartie;

        public PartieVM NouvellePartie
        {
            get { return _nouvPartie; }
            set
            {
                if (_nouvPartie != value)
                {
                    _nouvPartie = value;
                    RaisePropertyChanged();
                }
            }
        }

        private PersoVM? _persoSelect;

        public PersoVM? PersoSelect
        {
            get { return _persoSelect; }
            set
            {
                if (_persoSelect != value)
                {
                    _persoSelect = value;
                    RaisePropertyChanged();
                }
            }
        }

        public VMPageNouvPartie(PartieVM partieVM)
        {
            NouvellePartie = partieVM;
        }

        public VMPageNouvPartie(IJoueurDataProvider donjonDataProvider)
        {
            _joueurDataProvider = donjonDataProvider;
            //NouveauPerso = CreerNouvPerso();
        }

        /*private static PersoVM CreerNouvPerso()
        {
            return new PersoVM(new Joueur());
        }*/

        public void ChargerDonnees()
        {
            PersoVMs.Clear();
            foreach(Joueur joueur in _joueurDataProvider.GetJoueurs())
            {
                PersoVMs.Add(new PersoVM(joueur));
            } 
        }

        public void AjouterPerso(PersoVM persoVM)
        {
            _joueurDataProvider.AjouterJoueur(new Joueur(persoVM.Nom, persoVM.Classe));
        }

        public void ModifierPerso(PersoVM persoVM)
        {
            if (persoVM == null)
            {
                return;
            }
            Joueur nouvJoueur = new Joueur(persoVM.Id, persoVM.Nom, persoVM.Classe);
            _joueurDataProvider.ModifierJoueur(nouvJoueur);
        }

        public void SupprimPerso()
        {
            if (PersoSelect == null)
            {
                return;
            }

            _joueurDataProvider.SupprimerJoueur(PersoSelect.Id);
            PersoVMs.Remove(PersoSelect);
            PersoSelect = null;
        }
    }
}
