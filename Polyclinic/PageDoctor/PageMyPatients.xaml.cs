using System.Windows;
using System.Windows.Controls;
using System.Data.SqlClient;
using System.Data;
using System;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Polyclinic;

namespace Polyclinic.PageDoctor
{
    public partial class PageMyPatients : Page
    {
        private string connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=Polyclinic;Integrated Security=True";
        private int currentDoctorId = 2;

        public PageMyPatients()
        {
            InitializeComponent();
            LoadMyPatients();
        }

        private void LoadMyPatients()
        {
            try
            {
                string query = @"
                    SELECT 
                        p.LastName + ' ' + p.FirstName + ' ' + p.MiddleName as Пациент,
                        di.DiseaseName as Диагноз,
                        di.TreatmentStartDate as ДатаНачала,
                        di.IsAmbulatoryTreatment as Амбулаторно,
                        di.DisabilityPeriod as Срок,
                        di.IsDispensaryObservation as Диспансер
                    FROM Diagnosis di
                    JOIN Patient p ON di.IDPatient = p.ID
                    WHERE di.IDDoctor = @doctorId";

                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    var adapter = new SqlDataAdapter(query, connection);
                    adapter.SelectCommand.Parameters.AddWithValue("@doctorId", currentDoctorId);
                    var table = new DataTable();
                    adapter.Fill(table);

                    DgPatients.ItemsSource = table.DefaultView;
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка");
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.frameMain.Navigate(new PageAccountDoctor());
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            

        }
    }
}