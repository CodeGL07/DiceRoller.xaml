using CommunityToolkit.Mvvm.ComponentModel;
using MauiApp1.Models;
using System.Windows.Input;

namespace MauiApp1.ViewModels
{
    public partial class DadoViewModel : ObservableObject
    {
        [ObservableProperty]
        private int qtdLados;
        [ObservableProperty]
        private int ladoSorteado;

        public DadoViewModel()
        {
            LadoSorteado = 0;
        }

        public ICommand RolarUmDadoCommand => new Command(
        () => RolarUmDado()
        );


        public void RolarUmDado()
        {
            Dado dado = new Dado();
            dado.SorteiaNumero();
            LadoSorteado = dado.NumeroSorteado;
        }       
    }
}
