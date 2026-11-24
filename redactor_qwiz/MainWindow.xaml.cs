using Microsoft.Win32;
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

namespace redactor_qwiz
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog dialog = new SaveFileDialog
            {
                Filter = "JSON файлы (*.json)|*.json",
                FileName = "enemies.json"
            };

            if (dialog.ShowDialog() == true)
            {
                enemyList.SaveToJson(dialog.FileName);
                MessageBox.Show("Противники сохранены");
            }
             private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (currentEnemy == null)
            {
                MessageBox.Show("Сначала добавьте или выберите противника для удаления.");
                return;
            }
            EnemiesListBox.Items.Remove(currentEnemy.Name);
            enemyList.DeleteEnemyByName(currentEnemy.Name);
            currentEnemy = null;

            MessageBox.Show("Противник удалён.");
        }
        private void Add_Click(object sender, RoutedEventArgs e)
        {
            string name = Name_enemy.Text;
            string iconName = selectedIconName;

            if (!int.TryParse(questions.Text, out int baseLife) ||
                !TryParseDoubleFlexible(Health_mod_enemy.Text, out double lifeModifier) ||
                !int.TryParse(Gold_enemy.Text, out int baseGold) ||
                !TryParseDoubleFlexible(Gold_mod_enemy.Text, out double goldModifier) ||
                !TryParseDoubleFlexible(Spawn_enemy.Text, out double spawnChance))
            {
                MessageBox.Show("Некорректные данные. Проверьте введённые значения.");
                return;
            }

            enemyList.AddEnemy(name, iconName, baseLife, lifeModifier, baseGold, goldModifier, spawnChance);

            currentEnemy = enemyList.GetEnemyByName(name);
            EnemiesListBox.Items.Add(name);

            MessageBox.Show($"Противник \"{name}\" добавлен.");
        }
    }
    }
}