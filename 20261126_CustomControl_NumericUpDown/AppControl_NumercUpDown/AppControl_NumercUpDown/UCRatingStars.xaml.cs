using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace AppControl_NumercUpDown
{
    /// <summary>
    /// Lógica de interacción para UCRatingStars.xaml
    /// </summary>
    public partial class UCRatingStars : UserControl
    {
        public UCRatingStars()
        {
            InitializeComponent();
            //txtRating.Text = "&#xF0CA; &#xE7C6; &#xF0CC; &#xE735;";
        }

        public float Rating
        {
            get { return (float)GetValue(RatingProperty); }
            set { SetValue(RatingProperty, value); }
        }

        // Using a DependencyProperty as the backing store for Rating.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty RatingProperty =
            DependencyProperty.Register(nameof(Rating), typeof(float), typeof(UCRatingStars), new PropertyMetadata(0.0f, onRatingChangedStatic));

        private static void onRatingChangedStatic(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            UCRatingStars uc = (UCRatingStars)d;
            uc.onRatingChanged(d, e);
        }
        private const char QUART_ESTRELLA = '\xF0CA';
        private const char MITJA_ESTRELLA = '\xE7C6';
        private const char TRES_QUARTS_ESTRELLA = '\xF0CC';
        private const char FULL_ESTRELLA = '\xE735';

        private void onRatingChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            // Mètode que es crida automàticament quan Rating canvia de valor
            float val = Math.Clamp((float)e.NewValue, 0, 5);

            int estrellesSencers = (int)val;
            String estrelles = "";
            for (int i = 0; i < estrellesSencers; i++) estrelles += FULL_ESTRELLA;

            float partDecimal = val - estrellesSencers;
            //< 0.25  no hi ha més estrelles            
            //>=0.25 <0.5 un quart d'estrella 
            if (partDecimal >= 0.25 && partDecimal < 0.5)
            {
                estrelles += QUART_ESTRELLA;
            }
            // 0.5>= <0.75 dos quarts
            else if (partDecimal >= 0.5 && partDecimal < 0.75)
            {
                estrelles += MITJA_ESTRELLA;
            }
            else if (partDecimal >= 0.75)
            {
                estrelles += TRES_QUARTS_ESTRELLA;
            }
            // Mostrem les estrelles al textblock
            txtRating.Text = estrelles;
        }




        //=========================================================
        // Propietat per controlar la mida de les estrelles
        // La utilitzarem per fer binding amb el FontSize dels TextBocks


        public int Size
        {
            get { return (int)GetValue(SizeProperty); }
            set { SetValue(SizeProperty, value); }
        }

        // Using a DependencyProperty as the backing store for Size.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty SizeProperty =
            DependencyProperty.Register(nameof(Size), typeof(int), typeof(UCRatingStars), new PropertyMetadata(40));


    }
}