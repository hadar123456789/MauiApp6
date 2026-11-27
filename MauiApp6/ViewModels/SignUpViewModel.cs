using System;
using System.Collections.Generic;
using System.Text;

namespace MauiApp6.ViewModels
{
    public partial class SignUpViewModel: ObservableObject //ViewModelBase
    {
        [ObservableProperty]
        private string? _firstName;
        public string? FirstName;
            public SignUpViewModel()

        {
            FirstName = "John";

          
       

               


           
        }
    }
}
