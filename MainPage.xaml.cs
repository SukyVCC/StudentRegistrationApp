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

// The Blank Page item template is documented at https://go.microsoft.com/fwlink/?LinkId=402352&clcid=0x409

namespace StudentRegistrationApp
{
    public sealed partial class MainPage
    {
            public MainPage()
            {
               this.InitializeComponent();
            CourseViewModel courseViewModel = new CourseViewModel();
            courseViewModel.LoadCoursesFromDatabase();

            DataContext =
                    courseViewModel;
        }

        public static Visibility NotNullToVisibility(object obj)
        {
            return obj != null ? Visibility.Visible : Visibility.Collapsed;
        }

    }

}
