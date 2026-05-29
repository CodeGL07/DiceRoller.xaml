using System;
using System.Collections.Generic;
using System.Text;

namespace MauiApp1.Models
{
    public class Carro
    {
        private string modelo;
        private DateTime ano;
        private string cor;
        private double precoFIPE;
        private double precoFinal;
        private string tipoMotor;
        private string combustivel;
        private string kilometragem;

        public void CriaCarro()
        {
            modelo = "Kwid";
            ano = DateTime.Now;
            cor = "preto";
            precoFIPE = 80000;
            precoFinal = 87000;
            tipoMotor = "1.0";
            combustivel = "flex";
            kilometragem = "0";
        }
    }
}
