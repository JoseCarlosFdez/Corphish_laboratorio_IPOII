using Prueba;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;

// La plantilla de elemento Página en blanco está documentada en https://go.microsoft.com/fwlink/?LinkId=402352&clcid=0xc0a

namespace ProyectoUWPenBlanco
{
    /// <summary>
    /// Página vacía que se puede usar de forma independiente o a la que se puede navegar dentro de un objeto Frame.
    /// </summary>
    public sealed partial class MainPage : Page
    {
        public MainPage()
        {
            this.InitializeComponent();
            this.Loaded += Corphish_JFV_Loaded; // Se ejecuta al cargar la página
        }

        private void Corphish_JFV_Loaded(object sender, RoutedEventArgs e)
        {
            // Inicializar valores del Pokémon
            
            miPokemon.Nombre = "Corphish";
            miPokemon.Vida = 0;
            miPokemon.Energia = 0;
           

            // Activar animación inicial
            miPokemon.activarAniIdle(true);
        }

        private void cambiarVida(object sender, RangeBaseValueChangedEventArgs e)
        {
            miPokemon.Vida = (int)e.NewValue; // Convertir a entero si es necesario

            if (miPokemon.Vida <= 0)
            {
                miPokemon.Vida = 0;
                miPokemon.animacionDerrota();
            }
            
        }

        private void cambiarEnergía(object sender, RangeBaseValueChangedEventArgs e)
        {
            miPokemon.Energia = e.NewValue; // Cambia la energía según el slider
        }


        private void EjecutarAtaqueFuerte(object sender, RoutedEventArgs e)
        {
            miPokemon.animacionAtaqueFuerte();
        }

        private void EjecutarAtaqueFlojo(object sender, RoutedEventArgs e)
        {
            miPokemon.animacionAtaqueFlojo();
        }

        private void EjecutarDefensa(object sender, RoutedEventArgs e)
        {
            miPokemon.animacionDefensa();
        }

        private void EjecutarDescansar(object sender, RoutedEventArgs e)
        {
            miPokemon.animacionDescasar();
        }

        private void activarIddle(object sender, RoutedEventArgs e)
        {
            miPokemon.activarAniIdle(true);
        }

        private void desactivarIddle(object sender, RoutedEventArgs e)
        {
            miPokemon.activarAniIdle(false);
        }

        private void activarCansado(object sender, RoutedEventArgs e)
        {
            miPokemon.animacionCansado();
        }

        private void desactivarCansado(object sender, RoutedEventArgs e)
        {
            miPokemon.animacionNoCansado();
        }

        private void activarHerido(object sender, RoutedEventArgs e)
        {
            miPokemon.animacionHerido();
            
        }

        private void desactivarHerido(object sender, RoutedEventArgs e)
        {
            miPokemon.animacionNoHerido();
        }

        private void activarEscudo(object sender, RoutedEventArgs e)
        {
            miPokemon.verEscudo(true);
        }

        private void desactivarEscudo(object sender, RoutedEventArgs e)
        {
            miPokemon.verEscudo(false);
        }

        private void verFondo(object sender, RoutedEventArgs e)
        {
            miPokemon.verFondo(true);
        }

        private void noVerFondo(object sender, RoutedEventArgs e)
        {
            miPokemon.verFondo(false);
        }

        private void verFilaVida(object sender, RoutedEventArgs e)
        {
            miPokemon.verFilaVida(true);
        }

        private void noVerFilaVida(object sender, RoutedEventArgs e)
        {
            miPokemon.verFilaVida(false);
        }

        private void verFilaEnergia(object sender, RoutedEventArgs e)
        {
            miPokemon.verFilaEnergia(true);
        }

        private void noVerFilaEnergía(object sender, RoutedEventArgs e)
        {
            miPokemon.verFilaEnergia(false);
        }

        private void verPocimaVida(object sender, RoutedEventArgs e)
        {
            miPokemon.verPocionVida(true);
        }

        private void noVerPocimaVida(object sender, RoutedEventArgs e)
        {
            miPokemon.verPocionVida(false);   
        }

        private void verPocimaEnergia(object sender, RoutedEventArgs e)
        {
            miPokemon.verPocionEnergia(true);
        }

        private void noVerPocimaEnergia(object sender, RoutedEventArgs e)
        {
            miPokemon.verPocionEnergia(false);
        }

        private void verNombrePokemon(object sender, RoutedEventArgs e)
        {
            miPokemon.verNombre(true);
        }

        private void noVerNombrePokemon(object sender, RoutedEventArgs e)
        {
            miPokemon.verNombre(false);
        }
    }
}
