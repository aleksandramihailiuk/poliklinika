using System.Windows;
using System.Windows.Controls;
using System.Data.SqlClient;
using System.Data;

namespace Polyclinic.PageAdmin
{
    public partial class PageQueries : Page
    {
        private string connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=Polyclinic;Integrated Security=True";

        public PageQueries()
        {
            InitializeComponent();
        }

        private void BtnQuery1_Click(object sender, RoutedEventArgs e)
        {
            string query = @"
                SELECT p.LastName + ' ' + p.FirstName + ' ' + p.MiddleName as Пациент,
                       d.LastName + ' ' + d.FirstName + ' ' + d.MiddleName as Врач,
                       di.DiseaseName as Диагноз,
                       di.TreatmentStartDate as [Дата начала]
                FROM Diagnosis di
                JOIN Patient p ON di.IDPatient = p.ID
                JOIN Doctor d ON di.IDDoctor = d.ID
                JOIN Specialization s ON d.IDSpecialization = s.ID
                WHERE di.DiseaseName = 'Язва желудка' AND s.Name = 'Невропатолог'";

            ExecuteQuery(query, "Язва желудка у невропатолога");
        }

        private void BtnQuery2_Click(object sender, RoutedEventArgs e)
        {
            string query = @"
                SELECT d.LastName + ' ' + d.FirstName + ' ' + d.MiddleName as Врач,
                       s.Name as Специализация,
                       COUNT(di.ID) as [Количество пациентов]
                FROM Doctor d
                JOIN Specialization s ON d.IDSpecialization = s.ID
                JOIN Diagnosis di ON d.ID = di.IDDoctor
                JOIN Patient p ON di.IDPatient = p.ID
                JOIN SocialStatus ss ON p.IDSocialStatus = ss.ID
                WHERE ss.Name = 'Пенсионер'
                GROUP BY d.ID, d.LastName, d.FirstName, d.MiddleName, s.Name
                HAVING COUNT(di.ID) > 0";

            ExecuteQuery(query, "Врачи работающие с пенсионерами");
        }

        private void BtnQuery3_Click(object sender, RoutedEventArgs e)
        {
            string query = @"
                SELECT 
                    COUNT(*) as [Всего случаев кариеса],
                    SUM(CASE WHEN ps.Name = 'Умер' THEN 1 ELSE 0 END) as [Умерло от кариеса],
                    CAST(SUM(CASE WHEN ps.Name = 'Умер' THEN 1 ELSE 0 END) * 100.0 / COUNT(*) as decimal(5,2)) as [Процент смертности]
                FROM Diagnosis di
                JOIN Patient p ON di.IDPatient = p.ID
                JOIN PatientStatus ps ON p.IDPatientStatus = ps.ID
                WHERE di.DiseaseName = 'Кариес'";

            ExecuteQuery(query, "Смертность от кариеса");
        }

        private void BtnQuery4_Click(object sender, RoutedEventArgs e)
        {
            string query = @"
                SELECT p.LastName + ' ' + p.FirstName + ' ' + p.MiddleName as Пациент,
                       COUNT(DISTINCT di.DiseaseName) as [Количество болезней],
                       STRING_AGG(di.DiseaseName, ', ') as [Список болезней]
                FROM Patient p
                JOIN Diagnosis di ON p.ID = di.IDPatient
                GROUP BY p.ID, p.LastName, p.FirstName, p.MiddleName
                HAVING COUNT(DISTINCT di.DiseaseName) = (SELECT COUNT(DISTINCT DiseaseName) FROM Diagnosis)";

            ExecuteQuery(query, "Пациенты со всеми болезнями");
        }

        private void ExecuteQuery(string query, string title)
        {
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    var adapter = new SqlDataAdapter(query, connection);
                    var table = new DataTable();
                    adapter.Fill(table);

                    DgResults.ItemsSource = table.DefaultView;
                    TbResult.Text = $"{title}. Найдено записей: {table.Rows.Count}";
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка");
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.frameMain.Navigate(new PageMenuAdmin());
        }
    }
}