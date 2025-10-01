using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;

namespace Polyclinic.PageDoctor
{
    public partial class PageAddDiagnosis : Page


    {
        private string connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=Polyclinic;Integrated Security=True";
        private int currentDoctorId = 2; // ID врача

        public PageAddDiagnosis()
        {
            InitializeComponent();
            LoadPatients();
            DpTreatmentDate.SelectedDate = System.DateTime.Today;
        }

        private void LoadPatients()
        {
            try
            {
                string query = "SELECT ID, LastName + ' ' + FirstName + ' ' + MiddleName as FullName FROM Patient";

                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    var adapter = new SqlDataAdapter(query, connection);
                    var table = new DataTable();
                    adapter.Fill(table);

                    CbPatients.ItemsSource = table.DefaultView;
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки пациентов: {ex.Message}", "Ошибка");
            }
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (CbPatients.SelectedItem == null || string.IsNullOrWhiteSpace(TbDiagnosis.Text))
            {
                MessageBox.Show("Заполните все обязательные поля!", "Ошибка");
                return;
            }

            try
            {
                DataRowView selectedPatient = (DataRowView)CbPatients.SelectedItem;
                int patientId = (int)selectedPatient["ID"];

                string query = @"
                    INSERT INTO Diagnosis (IDPatient, IDDoctor, DiseaseName, IsAmbulatoryTreatment, DisabilityPeriod, IsDispensaryObservation, TreatmentStartDate)
                    VALUES (@patientId, @doctorId, @disease, @ambulatory, @disability, @dispensary, @startDate)";

                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    var command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@patientId", patientId);
                    command.Parameters.AddWithValue("@doctorId", currentDoctorId);
                    command.Parameters.AddWithValue("@disease", TbDiagnosis.Text);
                    command.Parameters.AddWithValue("@ambulatory", CbAmbulatory.IsChecked ?? false);
                    command.Parameters.AddWithValue("@disability",
                        string.IsNullOrEmpty(TbDisabilityPeriod.Text) ? (object)DBNull.Value : int.Parse(TbDisabilityPeriod.Text));
                    command.Parameters.AddWithValue("@dispensary", CbDispensary.IsChecked ?? false);
                    command.Parameters.AddWithValue("@startDate", DpTreatmentDate.SelectedDate ?? System.DateTime.Today);

                    command.ExecuteNonQuery();

                    MessageBox.Show("Диагноз успешно добавлен!", "Успех");
                    ClearForm();
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка");
            }
        }

        private void ClearForm()
        {
            TbDiagnosis.Text = "";
            CbAmbulatory.IsChecked = false;
            TbDisabilityPeriod.Text = "";
            CbDispensary.IsChecked = false;
            DpTreatmentDate.SelectedDate = System.DateTime.Today;
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.frameMain.Navigate(new PageAccountDoctor());
        }

        private void CbPatients_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            
        }
    }
}