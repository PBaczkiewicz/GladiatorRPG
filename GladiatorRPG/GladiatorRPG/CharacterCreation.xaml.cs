using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace GladiatorRPG
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class CharacterCreation : ContentPage
    {
        Player player;
        int str = 0, per = 0, dex = 0, agi = 0, vit = 0, end = 0, cha = 0, intel = 0;
        Dictionary<string, string> localizedStrings;
        MainTabPage mp;
        string imageString;

        List<string> pickerOptions;
        public CharacterCreation(Dictionary<string, string> _localizedStrings, Player _player, MainTabPage _mp)
        {
            InitializeComponent();

            NavigationPage.SetHasNavigationBar(this, false);
            mp = _mp;
            player = _player;
            localizedStrings = _localizedStrings;
            pickerOptions = new List<string>();
            player.source = "player_male_1";
            imageString = "player_male_1";
            BackgroundsList();
            startGame.IsEnabled = false;
        }
        protected override bool OnBackButtonPressed()
        {
            return true;
        }

        void BackgroundsList()
        {
            pickerOptions.Add("Farmer");
            pickerOptions.Add("Blacksmith");
            pickerOptions.Add("Deserter");
            pickerOptions.Add("Builder");
            pickerOptions.Add("Slaver");
            pickerOptions.Add("Thief");


            pickerOptions.Sort();
            backgroundPicker.ItemsSource = pickerOptions;
        }
        void backgroundPicker_SelectedIndexChanged(object sender, EventArgs e)
        {

            string option = backgroundPicker.SelectedItem.ToString();
            string description = "";
            //characterName.Text = option;
            switch (option)
            {
                case "Farmer":
                    description = localizedStrings["backgroundFarmer"];
                    str = 7; per = 3; dex = 4; agi = 3; vit = 5; end = 7; cha = 3; intel = 3;
                    break;
                case "Blacksmith":
                    description = localizedStrings["backgroundBlacksmith"];
                    str = 8; per = 5; dex = 3; agi = 1; vit = 7; end = 4; cha = 4; intel = 3;
                    break;
                case "Deserter":
                    description = localizedStrings["backgroundDeserter"];
                    str = 5; per = 6; dex = 7; agi = 5; vit = 5; end = 4; cha = 1; intel = 2;
                    break;
                case "Builder":
                    description = localizedStrings["backgroundBuilder"];
                    str = 7; per = 3; dex = 2; agi = 3; vit = 8; end = 8; cha = 1; intel = 3;
                    break;
                case "Slaver":
                    description = localizedStrings["backgroundSlaver"];
                    str = 2; per = 5; dex = 3; agi = 2; vit = 5; end = 3; cha = 8; intel = 7;
                    break;
                case "Thief":
                    description = localizedStrings["backgroundThief"];
                    str = 2; per = 5; dex = 8; agi = 8; vit = 4; end = 2; cha = 4; intel = 2;
                    break;
            }
            description += "\n\n" + localizedStrings["startingStatsText"] + "\n" +
                      localizedStrings["strText"] + " : " + str + "\n" +
                      localizedStrings["perText"] + " : " + per + "\n" +
                      localizedStrings["dexText"] + " : " + dex + "\n" +
                      localizedStrings["agiText"] + " : " + agi + "\n" +
                      localizedStrings["vitText"] + " : " + vit + "\n" +
                      localizedStrings["endText"] + " : " + end + "\n" +
                      localizedStrings["chaText"] + " : " + cha + "\n" +
                      localizedStrings["intText"] + " : " + intel + "\n";
            backgroundDescription.Text = description;
            startGame.IsEnabled = true;

        }
        void startGame_Clicked(object sender, EventArgs e)
        {
            CreateNewCharacter();
            mp.MainModules();
            mp.LoadExpeditions();
            mp.UpdateTrainingCosts();
        }

        async void CreateNewCharacter()
        {
            //player = new Player(characterName.Text, 1, str, per, dex, agi, vit, end, cha, intel);
            mp.player.name = characterName.Text;
            mp.player.source = imageString;
            mp.player.level = 1;
            mp.player.baseStrength = str;
            mp.player.basePerception = per;
            mp.player.baseDexterity = dex;
            mp.player.baseAgility = agi;
            mp.player.baseVitality = vit;
            mp.player.baseEndurance = end;
            mp.player.baseCharisma = cha;
            mp.player.baseIntelligence = intel;
            mp.player.items.Clear();
            mp.player.itemsToRecieve.Clear();
            mp.player.head = null;
            mp.player.torso = null;
            mp.player.weapon = null;
            mp.player.shield = null;
            mp.player.gloves = null;
            mp.player.boots = null;
            mp.player.necklace = null;
            mp.player.belt = null;
            mp.player.ring = null;
            mp.player.Exp = 0;
            mp.player.CurrentHealth = player.maxHealth;
            mp.player.expNeededToLvl = 10;
            mp.player.exp = 0;
            mp.player.gold = 0;
            mp.player.fame = 0;
            mp.player.regenerationHP = 2;
            mp.player.regenerationStamina = 1;
            mp.player.staminaMultiplier = 2.75f;
            mp.player.maxStamina = 0;
            mp.player.currentStamina = 0;
            mp.player.expeditionName = "";
            mp.player.trainingCostReduction = 1;
            mp.player.lastRecordedTime = DateTime.Now;
            mp.player.expeditionEnd = DateTime.Now;
            mp.player.arenaCooldown = DateTime.Now;
            mp.player.dungeonCooldown = DateTime.Now;
            mp.player.expeditionNotification = true;
            mp.player.workNotification = true;
            mp.player.dungeonNotification = true;
            mp.player.arenaNotification = false;
            mp.player.shopNotification = false;
            mp.player.Gold += 100;
            mp.player.winStreak = 0;
            mp.player.dungeonBossProgress = 1;
            mp.EverythingStats();
            mp.player.CurrentHealth = player.maxHealth;
            mp.player.CurrentStamina = player.maxStamina;
            mp.player.tutorial = 1;
            mp.player.level = 1;
            mp.OnAppResume();
            mp.MainModules();
            mp.LoadExpeditions();
            mp.UpdateTrainingCosts();
            mp.CheckTimers();

            await Navigation.PopAsync();


        }
        void NextImage_Clicked(object sender, EventArgs e)
        {
            switch (player.source)
            {
                case ("player_male_1"):
                    player.source = "player_male_2";
                    break;
                case ("player_male_2"):
                    player.source = "player_male_3";
                    break;
                case ("player_male_3"):
                    player.source = "player_male_4";
                    break;
                case ("player_male_4"):
                    player.source = "player_female_1";
                    break;
                case ("player_female_1"):
                    player.source = "player_female_2";
                    break;
                case ("player_female_2"):
                    player.source = "player_female_3";
                    break;
                case ("player_female_3"):
                    player.source = "player_female_4";
                    break;
                case ("player_female_4"):
                    player.source = "player_male_1";
                    break;
                default:
                    player.source = "player_male_1";
                    break;
            }
            imageString = player.source;
            playerImage.Source = player.source;
        }
        void PreviousImage_Clicked(object sender, EventArgs e)
        {
            switch (player.source)
            {
                case ("player_male_1"):
                    player.source = "player_female_4";
                    break;
                case ("player_male_2"):
                    player.source = "player_male_1";
                    break;
                case ("player_male_3"):
                    player.source = "player_male_2";
                    break;
                case ("player_male_4"):
                    player.source = "player_male_3";
                    break;
                case ("player_female_1"):
                    player.source = "player_male_4";
                    break;
                case ("player_female_2"):
                    player.source = "player_female_1";
                    break;
                case ("player_female_3"):
                    player.source = "player_female_2";
                    break;
                case ("player_female_4"):
                    player.source = "player_female_3";
                    break;
                default:
                    player.source = "player_male_1";
                    break;
            }
            imageString = player.source;
            playerImage.Source = player.source;
        }
        protected override void OnDisappearing()
        {
            if (player.level != 1) mp.CharacterCreationPage();
            else
            {
                // Call your method or execute code when the page is disappearing
                mp.TUTORIAL1();

                base.OnDisappearing();
            }
        }
    }
}