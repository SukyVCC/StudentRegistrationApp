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
using StudentRegistrationApp.ViewModels;


// The Blank Page item template is documented at https://go.microsoft.com/fwlink/?LinkId=234238

namespace StudentRegistrationApp.Pages
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class StudentView : Page
    {
        public StudentView()
        {
            this.InitializeComponent();
            StudentViewModel studentViewModel = new StudentViewModel();
            studentViewModel.LoadStudentsFromDatabase();

            DataContext =
                    studentViewModel;
        }

        public void BackToMainMenuButton_Click(object sender, RoutedEventArgs e)
        {
            // Navigate back to the main menu page
            Frame.Navigate(typeof(MainPage));
        }

    }
}
