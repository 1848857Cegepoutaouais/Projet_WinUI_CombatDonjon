using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using Projet_WinUI_CombatDonjon.ViewModels.Pages;
using Projet_WinUI_CombatDonjon.ViewModels;
using Projet_WinUI_CombatDonjon.Data.Data;
using Projet_WinUI_CombatDonjon.Data.Models;
using System;
using Projet_WinUI_CombatDonjon.Data.Models.Classes;
using Projet_WinUI_CombatDonjon.Data;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Projet_WinUI_CombatDonjon.Views
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class PageNouvPartie : Page
    {
        private readonly CombatDonjonDbContext _context;
        public VMPageNouvPartie ViewModel { get; }
        public PageNouvPartie()
        {
            _context = new CombatDonjonDbContext();
            IJoueurDataProvider joueurDataProvider = new JoueurDbDataProvider(_context);
            ViewModel = new VMPageNouvPartie(joueurDataProvider);
            InitializeComponent();
            
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            if (e.Parameter is PersoVM persoVM)
            {
                if (persoVM.Id == 0) // C'est un nouveau perso, donc on l'ajoute
                {
                    ViewModel.AjouterPerso(persoVM);
                }
                else
                {
                    ViewModel.ModifierPerso(persoVM);
                }
            }

            ViewModel.ChargerDonnees();
        }

        private void Button_Nv_Perso_Click(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(PageNouvPerso));
        }

        private void Button_Modif_Perso_Click(object sender, RoutedEventArgs e)
        {
            if (ViewModel.PersoSelect is null)
            {
                return;
            }

            Frame.Navigate(typeof(PageNouvPerso), ViewModel.PersoSelect);
        }

        private async void Button_Supprim_Perso_Click(Object sender, RoutedEventArgs e)
        {
            if (ViewModel.PersoSelect is null)
            {
                return;
            }

            ContentDialog dialogue = new ContentDialog
            {
                Title = "Supprimer le personnage",
                Content = $"Voulez-vous vraiment supprimer {ViewModel.PersoSelect.Nom} ?",
                PrimaryButtonText = "Supprimer",
                CloseButtonText = "Annuler",
                DefaultButton = ContentDialogButton.Close,
                XamlRoot = this.XamlRoot
            };

            ContentDialogResult resultat = await dialogue.ShowAsync();

            if (resultat == ContentDialogResult.Primary)
            {
                ViewModel.SupprimPerso();
            }
        }

        /// <summary>
        /// Méthode pour créer un personnage de test rapide
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Button_nv_PersoD_Click(object sender, RoutedEventArgs e)
        {
            Random rnd = new Random();
            TypeClasse typeClasseDefault = (TypeClasse)rnd.Next(3);
            ClasseJoueur classeDefault = ClasseJoueur.ConvertEnumTypeClasseToClasse(typeClasseDefault);
            PersoVM dPerso = new PersoVM(new Joueur($"Test Perso", classeDefault));
            Frame.Navigate(typeof(PageNouvPartie), dPerso);
        }

        private async void Button_Nv_Partie_Fin_Click(object sender, RoutedEventArgs e)
        {
            ContentDialog dialogue = new ContentDialog
            {
                Title = "Commencer la partie",
                Content = $"Êtes-vous sûr d'avoir fini la préparation de la partie ?",
                PrimaryButtonText = "Oui",
                CloseButtonText = "Non",
                DefaultButton = ContentDialogButton.Close,
                XamlRoot = this.XamlRoot
            };

            ContentDialogResult resultat = await dialogue.ShowAsync();

            if (resultat == ContentDialogResult.Primary)
            {
                // Sauvegarder la partie dans la BD
                // TODO

                // Naviguer vers la page combat
                Frame.Navigate(typeof(PageCombat));
            }
        }

        // Fin de vie de l'écran : on libère le contexte
        protected override void OnNavigatedFrom(NavigationEventArgs e)
        {
            base.OnNavigatedFrom(e);
            _context.Dispose();
        }
    }
}
