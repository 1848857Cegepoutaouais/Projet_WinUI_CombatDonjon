using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using Projet_WinUI_CombatDonjon.Data;
using Projet_WinUI_CombatDonjon.Data.Data;
using Projet_WinUI_CombatDonjon.Data.Models;
using Projet_WinUI_CombatDonjon.Data.Models.Classes;
using Projet_WinUI_CombatDonjon.ViewModels;
using Projet_WinUI_CombatDonjon.ViewModels.Pages;
using System;
using System.Collections.Generic;
using System.Linq;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Projet_WinUI_CombatDonjon.Views
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class PageChargerPartie : Page
    {
        private readonly CombatDonjonDbContext _context;
        public VMPageChargerPartie ViewModel { get; set; }
        public PageChargerPartie()
        {
            _context = new CombatDonjonDbContext();
            ViewModel = new VMPageChargerPartie(new PartieDbDataProvider(_context));

            InitializeComponent();
        }

        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
        }

        private async void Button_Suprim_Partie_Click(object sender, RoutedEventArgs e)
        {
            if (ViewModel.PartieSelect is null) { return; }

            ContentDialog dialogue = new ContentDialog
            {
                Title = "Supprimer la partie",
                Content = $"Voulez-vous vraiment supprimer {ViewModel.PartieSelect.PartieNom} ?",
                PrimaryButtonText = "Supprimer",
                CloseButtonText = "Annuler",
                DefaultButton = ContentDialogButton.Close,
                XamlRoot = this.XamlRoot
            };

            ContentDialogResult resultat = await dialogue.ShowAsync();

            if (resultat == ContentDialogResult.Primary)
            {
                ViewModel.SupprimerPartie();
            }
        }
    }
}
