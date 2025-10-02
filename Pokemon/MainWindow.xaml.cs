using System.Windows;

namespace Pokemon
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private PokemonCardModel _pikachu;
        private PokemonCardModel _charmander;
        private PokemonCardModel _squirtle;
        public MainWindow()
        {
            InitializeComponent();

            _pikachu = new PokemonCardModel
            {
                Name = "Pikachu",
                Hp = "80",
                SubInfo = "Pikachu is a cool guy very heavy and short",
                ElementType = ElementType.Electric,
                Attacks =
                {
                    new PokemonAttack
                    {
                        Name="Lightning bolt",
                        Damage="79",
                        Description="bzzz bzzzz",
                    ElementType= ElementType.Electric
                    },

                    new PokemonAttack
                    {
                        Name="Quick attack",
                        Damage = "20",
                        Description = "Quick af"
                    }
                },
                Weakness = "Rock",
                Resistance = "Water",
                Retreat = "Go home",
                SetNumber = "19/151",
                Rarity = "DOT",
                FooterText = "Always brimming with power, it passes time playing games."

            };
            _squirtle = new PokemonCardModel
            {
                Name = "squirtle",
                Hp = "80",
                SubInfo = "Squirtle squirts trololol",
                ElementType = ElementType.Water,
                Attacks =
                {
                    new PokemonAttack
                    {
                        Name = "Water Bolt",
                        Damage = "80",
                        Description = "blub blub",
                        ElementType = ElementType.Water
                    },
                    new PokemonAttack
                    {
                        Name = "Dance move",
                        Damage = "0",
                        Description = "Nice moves",
                        ElementType = ElementType.Water
                    },

                },
                Weakness = "Electric",
                Resistance = "Fire",
                Retreat = "Go home",
                SetNumber = "6/151",
                Rarity = "DOT",
                FooterText = "Super powerful water cannon. it passes time dancing."

            };
            _charmander = new PokemonCardModel
            {
                Name = "Charmander",
                Hp = "80",
                SubInfo = "Charmander is cool",
                ElementType = ElementType.Fire,
                Attacks =
                {
                new PokemonAttack
                {
                    Name="Fireblast",
                    Damage="100",
                    Description="Big blast of fire",
                    ElementType=ElementType.Fire
                },
                new PokemonAttack
                {
                    Name ="Tackle",
                    Damage="50",
                    Description="Basic tackle",
                    ElementType=ElementType.Fire,
                },


                },
                Weakness="Water",
                Resistance="Electric",
                Retreat="Go home dawg",
                SetNumber="7",
                Rarity="DOT",
                FooterText="Coolest Charmander in the world."
                
            };


            SetUpWindow(_pikachu);
        }

        public void OpenSelectionWindowClick(Object sender, RoutedEventArgs e)
        {
            var picker = new SelectionWindow(_pikachu, _charmander, _squirtle) { Owner = this };
            if(picker.ShowDialog() == true)
            {
                SetUpWindow(picker.SelectedPokemon);
            }
        }
        public void SetUpWindow(PokemonCardModel pokemon)
        {
            NameTextBlock.Text = pokemon.Name;
            HPTextBlock.Text = pokemon.Hp;
            SubInfoName.Text = pokemon.SubInfo;
            Attack1IconTextBlock.Text = pokemon.Attacks[0].ElementType.ToString();
            Attack1NameTextBlock.Text = pokemon.Attacks[0].Name;
            Attack1DMGTextBlock.Text = pokemon.Attacks[0].Damage;
            Attack1DescriptionTextBlock.Text = pokemon.Attacks[0].Description;

            Attack2Icon.Text = pokemon.Attacks[1].ElementType.ToString();
            Attack2NameTextBlock.Text = pokemon.Attacks[1].Name;
            Attack2DMGTextBlock.Text = pokemon.Attacks[1].Damage;
            Attack2DescriptionTextBlock.Text = pokemon.Attacks[1].Description;

            WeaknessTextBlock.Text = pokemon.Weakness;
            ResistanceTextBlock.Text = pokemon.Resistance;
            RetreatTextBlock.Text = pokemon.Retreat;

            SetNumberTextBlock.Text = pokemon.SetNumber;
            CopyrightTextBlock.Text = pokemon.Rarity;
            FooterTextTextBlock.Text = pokemon.FooterText;



        }
    }
}